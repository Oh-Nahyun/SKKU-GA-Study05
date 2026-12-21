using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// 수파베이스 notices 테이블 한 줄. 열 이름은 이 클래스만 안다.
[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("description")] public string Description { get; set; }

    // 공지 종류. 알 수 없는 이름이면 null을 돌려준다
    public NoticeType? NoticeType
    {
        get
        {
            // 테이블 값이 정의된 공지 종류 이름과 똑같을 때만 쓴다(숫자 문자열은 받지 않는다)
            if (Enum.TryParse(Type, false, out NoticeType parsed) && Enum.IsDefined(typeof(NoticeType), Type))
            {
                return parsed;
            }

            // 알 수 없는 이름은 null로 돌려준다
            return null;
        }
    }
}
