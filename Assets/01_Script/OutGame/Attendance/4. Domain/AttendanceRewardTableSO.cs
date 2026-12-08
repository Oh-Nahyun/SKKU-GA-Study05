using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 7칸의 보상 기획 값 목록을 담는 테이블 에셋.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DaysPerCycle = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();
}
