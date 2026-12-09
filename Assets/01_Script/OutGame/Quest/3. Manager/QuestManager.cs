using System;
using System.Collections.Generic;
using UnityEngine;

// 하루치 퀘스트를 들고, 행동이 일어난 곳에서 진행을 보고받으며, 바뀌면 알리는 퀘스트 매니저.
public class QuestManager : SingletonBehaviour<QuestManager>
{
    [SerializeField] private QuestSpecTableSO _specTable;

    private DailyQuests _dailyQuests;

    public IReadOnlyList<Quest> Quests => _dailyQuests.Quests;

    public bool HasClaimable => _dailyQuests.HasClaimable;

    // 진행도나 받은 상태가 바뀌면 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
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

        // 테이블이 연결되지 않았으면 퀘스트를 만들 수 없다
        if (_specTable == null)
        {
            throw new InvalidOperationException("QuestSpecTableSO가 연결되지 않았습니다.");
        }

        // 테이블의 줄로 오늘의 퀘스트를 만든다. 줄이 잘못됐으면 무엇이 문제인지 적어 멈춘다
        _dailyQuests = new DailyQuests(_specTable.Specs);
    }

    public Quest Get(string id)
    {
        // Id로 퀘스트를 찾는다
        return _dailyQuests.Get(id);
    }

    public void Report(QuestGoalType goalType, double amount)
    {
        // 그 목표 종류의 퀘스트에 진행을 더하고, 바뀐 것이 없으면 알리지 않는다
        if (!_dailyQuests.Report(goalType, amount))
        {
            return;
        }

        // 진행이 바뀌었다고 알린다
        OnQuestChanged?.Invoke();
    }

    public bool TryClaim(string id)
    {
        // 받기 가능할 때만 받은 상태로 바꾼다
        if (!_dailyQuests.TryClaim(id))
        {
            return false;
        }

        // 받은 상태가 바뀌었다고 알린다
        OnQuestChanged?.Invoke();
        return true;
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
}
