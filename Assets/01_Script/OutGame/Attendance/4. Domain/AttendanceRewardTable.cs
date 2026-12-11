using System;
using System.Collections.Generic;

// 출석 7칸의 보상 기획 값 목록. 만들 때 줄 수와 줄마다의 보상을 검증한다.
public class AttendanceRewardTable
{
    public const int DaysPerCycle = 7;

    private readonly List<AttendanceReward> _rewards;

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public AttendanceRewardTable(IReadOnlyList<AttendanceReward> rewards)
    {
        // 목록이 없으면 보상을 알 수 없다
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards));
        }

        // 줄 수가 한 바퀴의 칸 수와 다르면 문제로 모은다
        var problems = new List<string>();
        if (rewards.Count != DaysPerCycle)
        {
            problems.Add($"줄 수가 {DaysPerCycle}줄이 아닙니다(지금 {rewards.Count}줄)");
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
            throw new ArgumentException($"출석 보상 테이블이 잘못됐습니다. {string.Join(" / ", problems)}", nameof(rewards));
        }

        // 바깥에서 목록을 바꿔도 영향이 없도록 복사해 둔다
        _rewards = new List<AttendanceReward>(rewards);
    }

    public Currency GetReward(int day)
    {
        // 일차는 1부터 한 바퀴의 칸 수까지다
        if (day < 1 || day > DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {DaysPerCycle}까지여야 합니다.");
        }

        // 그 일차 줄의 보상을 재화로 돌려준다
        return _rewards[day - 1].ToCurrency();
    }
}
