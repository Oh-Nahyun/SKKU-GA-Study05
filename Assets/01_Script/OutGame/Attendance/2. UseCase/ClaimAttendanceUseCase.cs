// 오늘 받을 칸의 재화를 지급하고 출석 상태를 바꾸는 수령 시나리오.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있는지 출석 매니저에 묻는다
        return AttendanceManager.Instance.CanClaimToday;
    }

    public bool Execute()
    {
        // 실행 직전에 다시 받을 수 있는지 확인한다
        if (!CanExecute())
        {
            return false;
        }

        // 오늘 받을 칸의 일차를 찾는다
        int todayDay = FindTodayDay();
        if (todayDay == 0)
        {
            return false;
        }

        // 그 칸의 보상을 먼저 지급한다
        Currency reward = AttendanceManager.Instance.GetReward(todayDay);
        CurrencyManager.Instance.Add(reward);

        // 출석 상태를 바꾸고 저장한다
        return AttendanceManager.Instance.TryClaim();
    }

    private static int FindTodayDay()
    {
        // 1일차부터 차례로 오늘 받을 칸인지 묻는다
        for (int day = 1; day <= AttendanceRewardTableSO.DaysPerCycle; day++)
        {
            if (AttendanceManager.Instance.IsToday(day))
            {
                return day;
            }
        }

        // 오늘 받을 칸이 없으면 0을 돌려준다
        return 0;
    }
}
