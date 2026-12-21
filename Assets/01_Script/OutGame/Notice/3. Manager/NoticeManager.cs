using System;
using System.Collections.Generic;
using UnityEngine;

// 게임 시작 때 수파베이스에서 공지 목록을 한 번 불러와 들고, 불러오기가 끝나면(성공이든 실패든) 알리는 공지 매니저.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private static readonly IReadOnlyList<Notice> EmptyNotices = Array.Empty<Notice>();

    private INoticeRepository _repository;

    // 불러온 공지 목록. 아직 불러오지 않았거나 실패했으면 비어 있다.
    public IReadOnlyList<Notice> Notices { get; private set; } = EmptyNotices;

    // 불러오기가 끝났는지(성공이든 실패든)
    public bool IsLoaded { get; private set; }

    // 불러오기에 실패했는지
    public bool IsFailed { get; private set; }

    public event Action OnNoticesChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 준비하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 수파베이스 저장소를 쓴다
        _repository = new NoticeSupabaseRepository();
    }

    private async void Start()
    {
        // 준비하지 않은 인스턴스(중복)면 불러오지 않는다
        if (_repository == null)
        {
            return;
        }

        // 공지 목록을 불러온다. 실패하면 무엇이 문제인지 Console에 남기고 실패로 둔다
        IReadOnlyList<Notice> notices = EmptyNotices;
        bool isFailed = false;
        try
        {
            notices = await _repository.LoadAsync();
        }
        catch (Exception exception) when (!(exception is OperationCanceledException))
        {
            Debug.LogWarning($"공지를 불러오지 못했습니다. {exception.Message}");
            isFailed = true;
        }

        // 기다리는 동안 매니저가 사라졌으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        // 결과를 들고, 공지가 바뀌었다고 알린다
        Notices = notices;
        IsFailed = isFailed;
        IsLoaded = true;
        OnNoticesChanged?.Invoke();
    }
}
