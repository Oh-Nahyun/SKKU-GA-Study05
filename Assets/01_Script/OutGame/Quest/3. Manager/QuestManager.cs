using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 하루치 퀘스트를 계정별로 불러와 들고, 진행을 보고받고, 자정이 지나면 초기화하며, 바뀔 때마다 저장하고 알리는 퀘스트 매니저.
public class QuestManager : SingletonBehaviour<QuestManager>
{
    private const string LogInSceneName = "LogInScene";

    [SerializeField] private QuestSpecTableSO _specTable;

    private DailyQuests _dailyQuests;
    private IQuestRepository _repository;
    private DateTime _lastCheckedDate;

    public IReadOnlyList<Quest> Quests => _dailyQuests.Quests;

    public bool HasClaimable => _dailyQuests.HasClaimable;

    // 다음 자정(기기 로컬 시간)까지 남은 시간.
    public TimeSpan TimeUntilReset
    {
        get
        {
            // 오늘 자정에 하루를 더한 시각에서 지금을 뺀다
            DateTime now = DateTime.Now;
            return now.Date.AddDays(1) - now;
        }
    }

    // 진행도나 받은 상태가 바뀌거나 자정에 초기화되면 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
    public event Action OnQuestChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블이 잘못됐으면 시작할 때 무엇이 문제인지 적어 멈춘다
        if (_specTable == null)
        {
            throw new InvalidOperationException("QuestSpecTableSO가 연결되지 않았습니다.");
        }

        DailyQuests.Validate(_specTable.Specs);

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 로그인 씬으로 돌아갑니다.");
            SceneManager.LoadScene(LogInSceneName);
            return;
        }

        // 그 이메일의 PlayerPrefs 저장소에서 진행 상태를 불러온다
        _repository = new QuestPlayerPrefsRepository(email);
        _dailyQuests = _repository.Load(_specTable.Specs);

        // 앱을 끈 사이 자정이 지났으면(또는 저장된 날짜가 없으면) 오늘 기준으로 초기화하고 저장한다
        DateTime now = DateTime.Now;
        if (_dailyQuests.TryResetIfNewDay(now))
        {
            _repository.Save(_dailyQuests);
        }

        _lastCheckedDate = now.Date;
    }

    private void Update()
    {
        // 불러오지 못했으면(로그인 씬으로 돌아가는 중) 아무것도 하지 않는다
        if (_dailyQuests == null)
        {
            return;
        }

        // 날짜가 바뀐 프레임에만 자정 초기화를 확인한다
        DateTime now = DateTime.Now;
        if (now.Date == _lastCheckedDate)
        {
            return;
        }

        _lastCheckedDate = now.Date;
        ResetIfNewDay(now);
    }

    public Quest Get(string id)
    {
        // Id로 퀘스트를 찾는다
        return _dailyQuests.Get(id);
    }

    public void Report(QuestGoalType goalType, double amount)
    {
        // 자정 직후의 행동이 어제 퀘스트에 더해지지 않도록 날짜부터 확인한다
        ResetIfNewDay(DateTime.Now);

        // 그 목표 종류의 퀘스트에 진행을 더하고, 바뀐 것이 없으면 저장하지 않는다
        if (!_dailyQuests.Report(goalType, amount))
        {
            return;
        }

        // 바뀐 진행을 저장하고 알린다
        SaveAndNotify();
    }

    public bool TryClaim(string id)
    {
        // 어제 받기 가능이던 퀘스트를 자정 뒤에 받지 않도록 날짜부터 확인한다
        ResetIfNewDay(DateTime.Now);

        // 받기 가능할 때만 받은 상태로 바꾼다
        if (!_dailyQuests.TryClaim(id))
        {
            return false;
        }

        // 받은 상태를 저장하고 알린다
        SaveAndNotify();
        return true;
    }

    public void RefreshDay()
    {
        // 지금 날짜로 하루가 바뀌었는지 확인하고, 바뀌었으면 초기화한다
        ResetIfNewDay(DateTime.Now);
    }

    public IReadOnlyList<string> GetClaimableIds()
    {
        // 받기 가능한 퀘스트의 Id를 줄 순서대로 돌려준다
        return _dailyQuests.GetClaimableIds();
    }

    public IReadOnlyList<Quest> GetDisplayOrder()
    {
        // 화면에 보일 순서(받기 가능 → 진행 중 → 완료)를 돌려준다
        return _dailyQuests.GetDisplayOrder();
    }

    private void ResetIfNewDay(DateTime now)
    {
        // 기준 날짜보다 뒤의 날이면 초기화하고, 저장한 뒤 알린다
        if (_dailyQuests.TryResetIfNewDay(now))
        {
            SaveAndNotify();
        }
    }

    private void SaveAndNotify()
    {
        // 지금 상태를 저장한다
        _repository.Save(_dailyQuests);

        // 퀘스트가 바뀌었다고 알린다
        OnQuestChanged?.Invoke();
    }
}
