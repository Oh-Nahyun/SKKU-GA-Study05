using System;

// 받은 칸 수와 마지막으로 받은 날을 들고, 오늘 받을 수 있는지와 칸 상태를 판정하는 출석 엔티티.
public class Attendance
{
    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 받은 칸 수가 0부터 한 바퀴 칸 수 사이인지 검사한다.
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {AttendanceRewardTableSO.DaysPerCycle}까지여야 합니다.");
        }

        // 받은 칸 수와 마지막으로 받은 날을 보관한다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate;
    }

    public bool CanClaim(DateTime today)
    {
        // 한 번도 받지 않았으면 받을 수 있다.
        if (LastClaimDate == null)
        {
            return true;
        }

        // 자정 기준으로 마지막으로 받은 날보다 뒤의 날이면 받을 수 있다.
        return today.Date > LastClaimDate.Value.Date;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 상태를 그대로 두고 실패한다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 한 바퀴를 마친 다음 날이면 받은 칸 수를 0으로 돌린다.
        if (IsNewCycleDay(today))
        {
            ClaimedCount = 0;
        }

        // 받은 칸 수를 하나 올리고 오늘 날짜를 마지막으로 받은 날로 남긴다.
        ClaimedCount++;
        LastClaimDate = today.Date;
        return true;
    }

    public bool IsClaimed(int day, DateTime today)
    {
        // 일차가 1부터 한 바퀴 칸 수 사이인지 검사한다.
        ValidateDay(day);

        // 한 바퀴를 마친 다음 날이면 모든 칸이 받지 않은 칸이다.
        if (IsNewCycleDay(today))
        {
            return false;
        }

        // 받은 칸 수 이하의 일차는 받은 칸이다.
        return day <= ClaimedCount;
    }

    public bool IsToday(int day, DateTime today)
    {
        // 일차가 1부터 한 바퀴 칸 수 사이인지 검사한다.
        ValidateDay(day);

        // 오늘 받을 수 없으면 오늘 받을 칸이 없다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 한 바퀴를 마친 다음 날이면 1일차가, 아니면 받은 칸 바로 다음 일차가 오늘 받을 칸이다.
        int nextDay = IsNewCycleDay(today) ? 1 : ClaimedCount + 1;
        return day == nextDay;
    }

    private bool IsNewCycleDay(DateTime today)
    {
        // 한 바퀴를 모두 받았고 오늘 받을 수 있으면 새 바퀴를 시작하는 날이다.
        return ClaimedCount == AttendanceRewardTableSO.DaysPerCycle && CanClaim(today);
    }

    private static void ValidateDay(int day)
    {
        // 범위를 벗어난 일차는 예외로 막는다.
        if (day < 1 || day > AttendanceRewardTableSO.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {AttendanceRewardTableSO.DaysPerCycle}까지여야 합니다.");
        }
    }
}
