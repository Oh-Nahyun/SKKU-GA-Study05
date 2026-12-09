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

    public Currency ToReward()
    {
        // 보상 종류와 금액으로 재화를 만든다. 잘못된 값은 Currency 생성자가 막는다
        return new Currency(_rewardType, _rewardAmount);
    }
}
