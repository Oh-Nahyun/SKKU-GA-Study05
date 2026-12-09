using System;
using UnityEngine;

// 퀘스트 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class QuestSpec
{
    [SerializeField] private string _id;
    [SerializeField] private string _name;
    [SerializeField] private QuestGoalType _goalType;
    [SerializeField] private double _target;
    [SerializeField] private CurrencyType _rewardType;
    [SerializeField] private double _rewardAmount;

    public string Id => _id;
    public string Name => _name;
    public QuestGoalType GoalType => _goalType;
    public double Target => _target;
    public CurrencyType RewardType => _rewardType;
    public double RewardAmount => _rewardAmount;

    // Unity가 Inspector 줄을 만들 때 쓰는 빈 생성자.
    public QuestSpec()
    {
    }

    // 코드와 테스트에서 한 줄을 만들 때 쓰는 생성자. 값 검증은 DailyQuests가 테이블 단위로 한다.
    public QuestSpec(string id, string name, QuestGoalType goalType, double target, CurrencyType rewardType, double rewardAmount)
    {
        // 넘겨받은 기획 값을 그대로 보관한다
        _id = id;
        _name = name;
        _goalType = goalType;
        _target = target;
        _rewardType = rewardType;
        _rewardAmount = rewardAmount;
    }

    public Currency ToReward()
    {
        // 보상 종류와 금액으로 재화를 만든다. 잘못된 값은 Currency 생성자가 막는다
        return new Currency(_rewardType, _rewardAmount);
    }
}
