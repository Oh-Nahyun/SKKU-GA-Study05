using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상 테이블과 출석 상태를 들고, 오늘 받을 수 있는지 알려 주고 받으면 알리는 출석 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LogInSceneName = "LogInScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;
    private Attendance _attendance;
    private IAttendanceRepository _repository;

    public DateTime Today => throw new NotImplementedException();
    public bool CanClaimToday => throw new NotImplementedException();
    public event Action OnAttendanceChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 검사하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 보상 테이블이 잘못됐으면 시작할 때 Console에 무엇이 문제인지 오류로 남긴다
        ValidateRewardTable();
    }

    public Currency GetReward(int day)
    {
        // 일차는 1부터 한 바퀴의 칸 수까지다
        if (day < 1 || day > AttendanceRewardTableSO.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {AttendanceRewardTableSO.DaysPerCycle}까지여야 합니다.");
        }

        // 그 일차 줄의 보상을 재화로 돌려준다
        return _rewardTable.Rewards[day - 1].ToCurrency();
    }

    public bool IsClaimed(int day)
    {
        throw new NotImplementedException();
    }

    public bool IsToday(int day)
    {
        throw new NotImplementedException();
    }

    public bool TryClaim()
    {
        throw new NotImplementedException();
    }

    private void ValidateRewardTable()
    {
        // 테이블이 연결되지 않았으면 보상을 알 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 줄 수가 한 바퀴의 칸 수와 다르면 문제로 모은다
        var problems = new List<string>();
        IReadOnlyList<AttendanceReward> rewards = _rewardTable.Rewards;
        if (rewards.Count != AttendanceRewardTableSO.DaysPerCycle)
        {
            problems.Add($"줄 수가 {AttendanceRewardTableSO.DaysPerCycle}줄이 아닙니다(지금 {rewards.Count}줄)");
        }

        // 줄마다 비어 있거나 재화로 바꿀 수 없으면 몇 일차인지 붙여 모은다
        for (int i = 0; i < rewards.Count; i++)
        {
            if (rewards[i] == null)
            {
                problems.Add($"{i + 1}일차 줄이 비어 있습니다");
                continue;
            }

            try
            {
                rewards[i].ToCurrency();
            }
            catch (ArgumentOutOfRangeException exception)
            {
                problems.Add($"{i + 1}일차: {exception.Message}");
            }
        }

        // 하나라도 있으면 무엇이 문제인지 적어 예외를 던진다
        if (problems.Count > 0)
        {
            throw new InvalidOperationException($"출석 보상 테이블이 잘못됐습니다. {string.Join(" / ", problems)}");
        }
    }
}
