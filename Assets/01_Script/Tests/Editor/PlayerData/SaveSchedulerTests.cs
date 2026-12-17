using System;
using NUnit.Framework;

// 저장 예약이 첫 변경부터 정해진 시간 안에 한 번 저장하고, 급한 변경은 바로 저장하도록 정하는지 확인하는 테스트.
public class SaveSchedulerTests
{
    private const float Delay = 3f;

    [Test]
    public void 처음에는_저장할_변경이_없다()
    {
        // 준비: 새 예약기를 만든다.
        SaveScheduler scheduler = new SaveScheduler(Delay);

        // 확인: 저장할 변경도, 저장할 때도 없어야 한다.
        Assert.That(scheduler.HasPendingChange, Is.False);
        Assert.That(scheduler.IsDue(100f), Is.False);
    }

    [Test]
    public void 일반_변경은_지연_시간_전에는_저장할_때가_아니다()
    {
        // 준비: 0초에 일반 변경을 기록한다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, false);

        // 확인: 2.9초에는 아직 저장할 때가 아니어야 한다.
        Assert.That(scheduler.HasPendingChange, Is.True);
        Assert.That(scheduler.IsDue(2.9f), Is.False);
    }

    [Test]
    public void 일반_변경은_지연_시간이_지나면_저장할_때다()
    {
        // 준비: 0초에 일반 변경을 기록한다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, false);

        // 확인: 3초가 되면 저장할 때여야 한다.
        Assert.That(scheduler.IsDue(3f), Is.True);
    }

    [Test]
    public void 계속_바뀌어도_첫_변경부터_지연_시간이_지나면_저장할_때다()
    {
        // 준비: 0초부터 3초 안에 쉬지 않고 바꾼다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, false);
        scheduler.MarkChanged(1f, false);
        scheduler.MarkChanged(2f, false);
        scheduler.MarkChanged(2.9f, false);

        // 확인: 마지막 변경과 상관없이 첫 변경부터 3초가 되면 저장할 때여야 한다.
        Assert.That(scheduler.IsDue(3f), Is.True);
    }

    [Test]
    public void 급한_변경은_바로_저장할_때다()
    {
        // 준비: 1초에 급한 변경을 기록한다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(1f, true);

        // 확인: 같은 1초에 바로 저장할 때여야 한다.
        Assert.That(scheduler.IsDue(1f), Is.True);
    }

    [Test]
    public void 일반_변경_뒤에_급한_변경이_오면_바로_저장할_때다()
    {
        // 준비: 0초에 일반 변경, 1초에 급한 변경을 기록한다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, false);
        scheduler.MarkChanged(1f, true);

        // 확인: 3초를 기다리지 않고 1초에 저장할 때여야 한다.
        Assert.That(scheduler.IsDue(1f), Is.True);
    }

    [Test]
    public void 비우면_저장할_변경이_없다()
    {
        // 준비: 변경을 기록한 뒤 비운다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, true);
        scheduler.Clear();

        // 확인: 저장할 변경도, 저장할 때도 없어야 한다.
        Assert.That(scheduler.HasPendingChange, Is.False);
        Assert.That(scheduler.IsDue(100f), Is.False);
    }

    [Test]
    public void 비운_뒤_다시_바뀌면_그때부터_지연_시간을_센다()
    {
        // 준비: 0초에 바꾸고 3초에 저장하며 비운 뒤, 4초에 다시 바꾼다.
        SaveScheduler scheduler = new SaveScheduler(Delay);
        scheduler.MarkChanged(0f, false);
        scheduler.Clear();
        scheduler.MarkChanged(4f, false);

        // 확인: 6.9초에는 아니고 7초에 저장할 때여야 한다.
        Assert.That(scheduler.IsDue(6.9f), Is.False);
        Assert.That(scheduler.IsDue(7f), Is.True);
    }

    [Test]
    public void 지연_시간이_음수이면_만들_수_없다()
    {
        // 준비: 음수 지연 시간으로 만드는 일을 정한다.
        TestDelegate create = () => new SaveScheduler(-1f);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }
}
