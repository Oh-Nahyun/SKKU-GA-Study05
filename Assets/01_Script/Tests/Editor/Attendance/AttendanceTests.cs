using System;
using NUnit.Framework;

// 출석 엔티티가 받은 칸 수와 마지막으로 받은 날로 수령 가능 여부와 칸 상태를 판정하는지 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Dec7 = new DateTime(2026, 12, 7);
    private static readonly DateTime Dec8 = new DateTime(2026, 12, 8);
    private static readonly DateTime Dec9 = new DateTime(2026, 12, 9);
    private static readonly DateTime Dec10 = new DateTime(2026, 12, 10);
    private static readonly DateTime Dec11 = new DateTime(2026, 12, 11);

    [Test]
    public void 받은_칸_수_3_마지막으로_받은_날_2026_12_08이면_ClaimedCount_3_LastClaimDate_2026_12_08인_출석을_만든다()
    {
        // 준비와 실행: 받은 칸 수 3, 마지막으로 받은 날 2026-12-08인 출석을 만든다.
        Attendance attendance = new Attendance(3, Dec8);

        // 확인: 받은 칸 수 3, 마지막으로 받은 날 2026-12-08이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec8));
    }

    [Test]
    public void 한_번도_받지_않은_출석_0칸_날짜_없음이면_2026_12_10으로_물을_때_true를_돌려준다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2026-12-10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec10);

        // 확인: true여야 한다.
        Assert.That(canClaim, Is.EqualTo(true));
    }

    [Test]
    public void 한_번도_받지_않은_출석이면_2026_12_10에_받을_때_true를_돌려주고_ClaimedCount_1_LastClaimDate_2026_12_10이_된다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 2026-12-10에 받는다.
        bool claimed = attendance.TryClaim(Dec10);

        // 확인: true를 돌려주고 받은 칸 수 1, 마지막으로 받은 날 2026-12-10이어야 한다.
        Assert.That(claimed, Is.EqualTo(true));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void TryClaim_2026_12_09에_1칸을_받은_출석이면_2026_12_10에_받을_때_ClaimedCount가_2가_된다()
    {
        // 준비: 2026-12-09에 1칸을 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Dec9);

        // 실행: 2026-12-10에 받는다.
        attendance.TryClaim(Dec10);

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void TryClaim_2026_12_07에_3칸째를_받은_출석이면_2026_12_10에_받을_때_ClaimedCount가_4가_된다()
    {
        // 준비: 2026-12-07에 3칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(3, Dec7);

        // 실행: 2026-12-10에 받는다.
        attendance.TryClaim(Dec10);

        // 확인: 받은 칸 수가 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 받은_칸_수_2_마지막_2026_12_09인_출석이면_2026_12_10에_1일차와_2일차가_true다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(2, Dec9);

        // 실행: 2026-12-10에 1일차와 2일차가 받은 칸인지 묻는다.
        bool day1 = attendance.IsClaimed(1, Dec10);
        bool day2 = attendance.IsClaimed(2, Dec10);

        // 확인: 둘 다 true여야 한다.
        Assert.That(day1, Is.EqualTo(true));
        Assert.That(day2, Is.EqualTo(true));
    }

    [Test]
    public void 받은_칸_수_2_마지막_2026_12_09인_출석이면_2026_12_10에_3일차가_true다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(2, Dec9);

        // 실행: 2026-12-10에 3일차가 오늘 받을 칸인지 묻는다.
        bool isToday = attendance.IsToday(3, Dec10);

        // 확인: true여야 한다.
        Assert.That(isToday, Is.EqualTo(true));
    }

    [Test]
    public void 인자_없이_만들면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비와 실행: 인자 없이 출석을 만든다.
        Attendance attendance = new Attendance();

        // 확인: 받은 칸 수 0, 마지막으로 받은 날 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_칸_수_7이면_ClaimedCount_7인_출석을_만든다()
    {
        // 준비와 실행: 받은 칸 수 7인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void CanClaim_2026_12_10_23시_59분에_받은_출석이면_2026_12_11_0시_0분으로_물을_때_true다()
    {
        // 준비: 2026-12-10 23:59에 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 10, 23, 59, 0));

        // 실행: 2026-12-11 00:00에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 11, 0, 0, 0));

        // 확인: true여야 한다.
        Assert.That(canClaim, Is.EqualTo(true));
    }

    [Test]
    public void CanClaim_2026_12_10_0시_0분에_받은_출석이면_2026_12_10_23시_59분으로_물을_때_false다()
    {
        // 준비: 2026-12-10 00:00에 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 10, 0, 0, 0));

        // 실행: 2026-12-10 23:59에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 10, 23, 59, 0));

        // 확인: false여야 한다.
        Assert.That(canClaim, Is.EqualTo(false));
    }

    [Test]
    public void TryClaim_2026_12_09에_6칸째를_받은_출석이면_2026_12_10에_받을_때_ClaimedCount가_7이_된다()
    {
        // 준비: 2026-12-09에 6칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(6, Dec9);

        // 실행: 2026-12-10에 받는다.
        attendance.TryClaim(Dec10);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 받은_칸_수_2_마지막_2026_12_09인_출석이면_2026_12_10에_3일차가_false다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(2, Dec9);

        // 실행: 2026-12-10에 3일차가 받은 칸인지 묻는다.
        bool isClaimed = attendance.IsClaimed(3, Dec10);

        // 확인: false여야 한다.
        Assert.That(isClaimed, Is.EqualTo(false));
    }

    [Test]
    public void 한_번도_받지_않은_출석이면_2026_12_10에_1일차가_false다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 2026-12-10에 1일차가 받은 칸인지 묻는다.
        bool isClaimed = attendance.IsClaimed(1, Dec10);

        // 확인: false여야 한다.
        Assert.That(isClaimed, Is.EqualTo(false));
    }

    [Test]
    public void 한_번도_받지_않은_출석이면_2026_12_10에_1일차가_true다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 2026-12-10에 1일차가 오늘 받을 칸인지 묻는다.
        bool isToday = attendance.IsToday(1, Dec10);

        // 확인: true여야 한다.
        Assert.That(isToday, Is.EqualTo(true));
    }

    [Test]
    public void 받은_칸_수_2_마지막_2026_12_09인_출석이면_2026_12_10에_2일차와_4일차가_false다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(2, Dec9);

        // 실행: 2026-12-10에 2일차와 4일차가 오늘 받을 칸인지 묻는다.
        bool day2 = attendance.IsToday(2, Dec10);
        bool day4 = attendance.IsToday(4, Dec10);

        // 확인: 둘 다 false여야 한다.
        Assert.That(day2, Is.EqualTo(false));
        Assert.That(day4, Is.EqualTo(false));
    }

    [Test]
    public void 받은_칸_수_2_마지막_2026_12_10인_출석이면_같은_날_2026_12_10에_3일차가_false다()
    {
        // 준비: 받은 칸 수 2, 마지막으로 받은 날 2026-12-10인 출석을 만든다.
        Attendance attendance = new Attendance(2, Dec10);

        // 실행: 같은 날 2026-12-10에 3일차가 오늘 받을 칸인지 묻는다.
        bool isToday = attendance.IsToday(3, Dec10);

        // 확인: false여야 한다.
        Assert.That(isToday, Is.EqualTo(false));
    }

    [Test]
    public void 받은_칸_수_음수_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 받은 칸 수 -1로 출석을 만드는 일을 정한다.
        TestDelegate create = () => new Attendance(-1, null);

        // 실행과 확인: 칸 수 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 받은_칸_수_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 받은 칸 수 8로 출석을 만드는 일을 정한다.
        TestDelegate create = () => new Attendance(8, Dec9);

        // 실행과 확인: 칸 수 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void CanClaim_2026_12_10에_1칸을_받은_출석이면_같은_날_2026_12_10으로_물을_때_false다()
    {
        // 준비: 2026-12-10에 1칸을 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Dec10);

        // 실행: 같은 날 2026-12-10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec10);

        // 확인: false여야 한다.
        Assert.That(canClaim, Is.EqualTo(false));
    }

    [Test]
    public void TryClaim_2026_12_10에_1칸을_받은_출석이면_같은_날_다시_받을_때_false를_돌려주고_ClaimedCount_1_LastClaimDate_2026_12_10_그대로다()
    {
        // 준비: 2026-12-10에 1칸을 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Dec10);

        // 실행: 같은 날 2026-12-10에 다시 받는다.
        bool claimed = attendance.TryClaim(Dec10);

        // 확인: false를 돌려주고 받은 칸 수 1, 마지막으로 받은 날 2026-12-10 그대로여야 한다.
        Assert.That(claimed, Is.EqualTo(false));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void IsClaimed_일차_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 출석을 만들고 0일차가 받은 칸인지 묻는 일을 정한다.
        Attendance attendance = new Attendance();
        TestDelegate ask = () => attendance.IsClaimed(0, Dec10);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(ask);
    }

    [Test]
    public void IsClaimed_일차_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 출석을 만들고 8일차가 받은 칸인지 묻는 일을 정한다.
        Attendance attendance = new Attendance();
        TestDelegate ask = () => attendance.IsClaimed(8, Dec10);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(ask);
    }

    [Test]
    public void IsToday_일차_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 출석을 만들고 0일차가 오늘 받을 칸인지 묻는 일을 정한다.
        Attendance attendance = new Attendance();
        TestDelegate ask = () => attendance.IsToday(0, Dec10);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(ask);
    }

    [Test]
    public void IsToday_일차_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 출석을 만들고 8일차가 오늘 받을 칸인지 묻는 일을 정한다.
        Attendance attendance = new Attendance();
        TestDelegate ask = () => attendance.IsToday(8, Dec10);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(ask);
    }

    [Test]
    public void TryClaim_2026_12_09에_7칸째를_받은_출석이면_2026_12_10에_받을_때_true를_돌려주고_ClaimedCount_1_LastClaimDate_2026_12_10이_된다()
    {
        // 준비: 2026-12-09에 7칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 실행: 2026-12-10에 받는다.
        bool claimed = attendance.TryClaim(Dec10);

        // 확인: true를 돌려주고 받은 칸 수 1, 마지막으로 받은 날 2026-12-10이어야 한다.
        Assert.That(claimed, Is.EqualTo(true));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_10인_출석이면_같은_날_2026_12_10에_1_7일차가_모두_true다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-10인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec10);

        // 실행: 같은 날 2026-12-10에 1~7일차가 받은 칸인지 묻는다.
        bool[] states =
        {
            attendance.IsClaimed(1, Dec10),
            attendance.IsClaimed(2, Dec10),
            attendance.IsClaimed(3, Dec10),
            attendance.IsClaimed(4, Dec10),
            attendance.IsClaimed(5, Dec10),
            attendance.IsClaimed(6, Dec10),
            attendance.IsClaimed(7, Dec10),
        };

        // 확인: 모두 true여야 한다.
        Assert.That(states, Is.All.EqualTo(true));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_09인_출석이면_2026_12_10에_1_7일차가_모두_false다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 실행: 2026-12-10에 1~7일차가 받은 칸인지 묻는다.
        bool[] states =
        {
            attendance.IsClaimed(1, Dec10),
            attendance.IsClaimed(2, Dec10),
            attendance.IsClaimed(3, Dec10),
            attendance.IsClaimed(4, Dec10),
            attendance.IsClaimed(5, Dec10),
            attendance.IsClaimed(6, Dec10),
            attendance.IsClaimed(7, Dec10),
        };

        // 확인: 모두 false여야 한다.
        Assert.That(states, Is.All.EqualTo(false));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_09인_출석이면_2026_12_10에_1일차가_true다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 실행: 2026-12-10에 1일차가 오늘 받을 칸인지 묻는다.
        bool isToday = attendance.IsToday(1, Dec10);

        // 확인: true여야 한다.
        Assert.That(isToday, Is.EqualTo(true));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_09인_출석이면_2026_12_10으로_물을_때_true다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 실행: 2026-12-10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec10);

        // 확인: true여야 한다.
        Assert.That(canClaim, Is.EqualTo(true));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_09인_출석이면_2026_12_10에_2_7일차가_모두_false다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-09인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec9);

        // 실행: 2026-12-10에 2~7일차가 오늘 받을 칸인지 묻는다.
        bool[] states =
        {
            attendance.IsToday(2, Dec10),
            attendance.IsToday(3, Dec10),
            attendance.IsToday(4, Dec10),
            attendance.IsToday(5, Dec10),
            attendance.IsToday(6, Dec10),
            attendance.IsToday(7, Dec10),
        };

        // 확인: 모두 false여야 한다.
        Assert.That(states, Is.All.EqualTo(false));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_10인_출석이면_같은_날_2026_12_10에_1_7일차가_모두_false다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-10인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec10);

        // 실행: 같은 날 2026-12-10에 1~7일차가 오늘 받을 칸인지 묻는다.
        bool[] states =
        {
            attendance.IsToday(1, Dec10),
            attendance.IsToday(2, Dec10),
            attendance.IsToday(3, Dec10),
            attendance.IsToday(4, Dec10),
            attendance.IsToday(5, Dec10),
            attendance.IsToday(6, Dec10),
            attendance.IsToday(7, Dec10),
        };

        // 확인: 모두 false여야 한다.
        Assert.That(states, Is.All.EqualTo(false));
    }

    [Test]
    public void TryClaim_2026_12_09에_7칸째를_받은_출석이_2026_12_10에_받은_뒤_2026_12_11에_다시_받으면_ClaimedCount가_2가_된다()
    {
        // 준비: 2026-12-09에 7칸째를 받은 출석을 만들고 2026-12-10에 받는다.
        Attendance attendance = new Attendance(7, Dec9);
        attendance.TryClaim(Dec10);

        // 실행: 2026-12-11에 다시 받는다.
        attendance.TryClaim(Dec11);

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void TryClaim_2026_12_10에_7칸째를_받은_출석이면_같은_날_다시_받을_때_false를_돌려주고_ClaimedCount_7_그대로다()
    {
        // 준비: 2026-12-10에 7칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec10);

        // 실행: 같은 날 2026-12-10에 다시 받는다.
        bool claimed = attendance.TryClaim(Dec10);

        // 확인: false를 돌려주고 받은 칸 수 7 그대로여야 한다.
        Assert.That(claimed, Is.EqualTo(false));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void CanClaim_2026_12_10_0시_0분에_받은_출석이면_2026_12_09_23시_59분으로_물을_때_false다()
    {
        // 준비: 2026-12-10 00:00에 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 10, 0, 0, 0));

        // 실행: 2026-12-09 23:59에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 9, 23, 59, 0));

        // 확인: false여야 한다.
        Assert.That(canClaim, Is.EqualTo(false));
    }

    [Test]
    public void 받은_칸_수_7_마지막_2026_12_10인_출석이면_과거_2026_12_09에_1_7일차가_모두_true다()
    {
        // 준비: 받은 칸 수 7, 마지막으로 받은 날 2026-12-10인 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec10);

        // 실행: 과거 2026-12-09에 1~7일차가 받은 칸인지 묻는다.
        bool[] states =
        {
            attendance.IsClaimed(1, Dec9),
            attendance.IsClaimed(2, Dec9),
            attendance.IsClaimed(3, Dec9),
            attendance.IsClaimed(4, Dec9),
            attendance.IsClaimed(5, Dec9),
            attendance.IsClaimed(6, Dec9),
            attendance.IsClaimed(7, Dec9),
        };

        // 확인: 모두 true여야 한다.
        Assert.That(states, Is.All.EqualTo(true));
    }

    [Test]
    public void CanClaim_2026_12_10에_받은_출석이면_2026_12_09로_물을_때_false다()
    {
        // 준비: 2026-12-10에 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Dec10);

        // 실행: 2026-12-09에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec9);

        // 확인: false여야 한다.
        Assert.That(canClaim, Is.EqualTo(false));
    }

    [Test]
    public void TryClaim_2026_12_10에_3칸째를_받은_출석이면_2026_12_09로_받을_때_false를_돌려주고_ClaimedCount_3_LastClaimDate_2026_12_10_그대로다()
    {
        // 준비: 2026-12-10에 3칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(3, Dec10);

        // 실행: 2026-12-09로 받는다.
        bool claimed = attendance.TryClaim(Dec9);

        // 확인: false를 돌려주고 받은 칸 수 3, 마지막으로 받은 날 2026-12-10 그대로여야 한다.
        Assert.That(claimed, Is.EqualTo(false));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void 받은_칸_수_3_마지막_2026_12_10인_출석이면_2026_12_09에_4일차가_false다()
    {
        // 준비: 받은 칸 수 3, 마지막으로 받은 날 2026-12-10인 출석을 만든다.
        Attendance attendance = new Attendance(3, Dec10);

        // 실행: 2026-12-09에 4일차가 오늘 받을 칸인지 묻는다.
        bool isToday = attendance.IsToday(4, Dec9);

        // 확인: false여야 한다.
        Assert.That(isToday, Is.EqualTo(false));
    }

    [Test]
    public void TryClaim_2026_12_10에_7칸째를_받은_출석이면_2026_12_09로_받을_때_false를_돌려주고_ClaimedCount_7_LastClaimDate_2026_12_10_그대로다()
    {
        // 준비: 2026-12-10에 7칸째를 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, Dec10);

        // 실행: 2026-12-09로 받는다.
        bool claimed = attendance.TryClaim(Dec9);

        // 확인: false를 돌려주고 받은 칸 수 7, 마지막으로 받은 날 2026-12-10 그대로여야 한다.
        Assert.That(claimed, Is.EqualTo(false));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec10));
    }
}
