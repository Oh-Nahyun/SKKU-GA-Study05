using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;

// 수파베이스 notices 테이블을 DTO로 읽어 번호가 작은 공지부터 Notice 목록으로 바꾸는 저장소.
public class NoticeSupabaseRepository : INoticeRepository
{
    public async UniTask<IReadOnlyList<Notice>> LoadAsync()
    {
        // 1. 테이블의 모든 줄을 읽는다. 연결이나 요청이 실패하면 예외가 그대로 올라간다
        List<NoticeDTO> rows = await SupabaseApi.GetAllAsync<NoticeDTO>();

        // 2. 줄마다 공지로 바꾼다
        var notices = new List<Notice>();
        foreach (NoticeDTO row in rows)
        {
            notices.Add(ToNotice(row));
        }

        // 3. 번호가 작은 공지가 위에 오도록 번호 순서로 늘어놓는다
        return notices.OrderBy(notice => notice.Id).ToList();
    }

    private static Notice ToNotice(NoticeDTO row)
    {
        // 1. 빈 줄은 쓸 수 없다
        if (row == null)
        {
            throw new FormatException("공지 테이블에 빈 줄이 있습니다.");
        }

        // 2. 종류가 Notice, Event, Update 가운데 하나인지 확인한다
        NoticeType? type = row.NoticeType;
        if (type == null)
        {
            throw new FormatException($"[{row.Id}] 알 수 없는 공지 종류입니다: {row.Type}");
        }

        // 3. 제목과 내용 검증은 공지 생성자에 맡긴다
        try
        {
            return new Notice(row.Id, type.Value, row.Title, row.Description);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"[{row.Id}] 공지 값이 잘못됐습니다: {exception.Message}", exception);
        }
    }
}
