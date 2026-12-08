using System;
using UnityEngine;

// 출석 보상 테이블을 들고 일차별 보상을 알려 주는 출석 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake()
    {
        throw new NotImplementedException();
    }

    public Currency GetReward(int day)
    {
        throw new NotImplementedException();
    }

    private void ValidateRewardTable()
    {
        throw new NotImplementedException();
    }
}
