using System;
using NUnit.Framework;

// 피버 엔티티가 수동 클릭 충전으로 게이지를 채우고 피버를 시작하며 게이지 비율과 %, 대미지 배율을 계산하는지 확인하는 테스트.
public class FeverTests
{
    private const int ClicksToFill = 50;
    private const float DurationSeconds = 10f;
    private const double DamageMultiplier = 2;
    private const double Tolerance = 1e-9;

    [Test]
    public void 기획_값_50_10_2로_새로_만들면_쌓인_클릭_수_0_남은_시간_0_피버_아님_게이지_비율_0_게이지_퍼센트_0이다()
    {
        // 준비: 기획 값 50·10·2로 피버를 새로 만든다.
        Fever fever = new Fever(ClicksToFill, DurationSeconds, DamageMultiplier);

        // 실행: 쌓인 클릭 수, 남은 시간, 피버 여부, 게이지 비율, 게이지 %를 읽는다.
        var state = (fever.ChargedClicks, fever.RemainingSeconds, fever.IsActive, fever.GaugeRatio, fever.GaugePercent);

        // 확인: 모두 0이고 피버가 아니어야 한다.
        Assert.That(state, Is.EqualTo((0, 0f, false, 0f, 0)));
    }

    [Test]
    public void 새_피버_50_10_2에서_한_번_충전하면_true를_돌려주고_쌓인_클릭_수가_1이다()
    {
        // 준비: 기획 값 50·10·2로 피버를 새로 만든다.
        Fever fever = new Fever(ClicksToFill, DurationSeconds, DamageMultiplier);

        // 실행: 한 번 충전한다.
        bool result = fever.TryCharge();

        // 확인: true를 돌려주고 쌓인 클릭 수가 1이어야 한다.
        Assert.That((result, fever.ChargedClicks), Is.EqualTo((true, 1)));
    }

    [Test]
    public void 쌓인_클릭_수가_25인_피버_50_10_2이면_게이지_비율_0_5_게이지_퍼센트_50이다()
    {
        // 준비: 쌓인 클릭 수가 25인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 25);

        // 실행: 게이지 비율과 게이지 %를 읽는다.
        var gauge = (fever.GaugeRatio, fever.GaugePercent);

        // 확인: 게이지 비율 0.5, 게이지 % 50이어야 한다.
        Assert.That(gauge, Is.EqualTo((0.5f, 50)));
    }

    [Test]
    public void 새_피버_50_10_2에서_49번_충전하면_피버가_아니고_쌓인_클릭_수가_49다()
    {
        // 준비: 기획 값 50·10·2로 피버를 새로 만든다.
        Fever fever = new Fever(ClicksToFill, DurationSeconds, DamageMultiplier);

        // 실행: 49번 충전한다.
        for (int i = 0; i < 49; i++)
        {
            fever.TryCharge();
        }

        // 확인: 피버가 아니고 쌓인 클릭 수가 49여야 한다.
        Assert.That((fever.IsActive, fever.ChargedClicks), Is.EqualTo((false, 49)));
    }

    [Test]
    public void 쌓인_클릭_수가_49인_피버_50_10_2에서_한_번_더_충전하면_true를_돌려주고_피버가_시작되며_남은_시간_10_쌓인_클릭_수_0_게이지_비율_1이다()
    {
        // 준비: 쌓인 클릭 수가 49인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 49);

        // 실행: 한 번 더 충전한다.
        bool result = fever.TryCharge();

        // 확인: true, 피버 시작, 남은 시간 10, 쌓인 클릭 수 0, 게이지 비율 1이어야 한다.
        var state = (result, fever.IsActive, fever.RemainingSeconds, fever.ChargedClicks, fever.GaugeRatio);
        Assert.That(state, Is.EqualTo((true, true, 10f, 0, 1f)));
    }

    [Test]
    public void 쌓인_클릭_수가_49인_피버_50_10_2에서_한_번_더_충전해_피버가_막_시작되면_게이지_퍼센트가_100이다()
    {
        // 준비: 쌓인 클릭 수가 49인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 49);

        // 실행: 한 번 더 충전해 피버를 시작한다.
        fever.TryCharge();

        // 확인: 게이지 %가 100이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void 쌓인_클릭_수가_1인_피버_50_10_2이면_게이지_퍼센트가_2다()
    {
        // 준비: 쌓인 클릭 수가 1인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 1);

        // 실행: 게이지 %를 읽는다.
        int percent = fever.GaugePercent;

        // 확인: 2여야 한다.
        Assert.That(percent, Is.EqualTo(2));
    }

    [Test]
    public void 가득_차는_클릭_수_3인_피버에서_쌓인_클릭_수가_1이면_게이지_퍼센트가_33이다_버림()
    {
        // 준비: 가득 차는 클릭 수가 3이고 쌓인 클릭 수가 1인 피버를 만든다.
        Fever fever = CreateChargedFever(3, 1);

        // 실행: 게이지 %를 읽는다.
        int percent = fever.GaugePercent;

        // 확인: 버림해 33이어야 한다.
        Assert.That(percent, Is.EqualTo(33));
    }

    [Test]
    public void 쌓인_클릭_수가_29인_피버_50_10_2이면_게이지_퍼센트가_58이다_부동소수_오차로_57이_되지_않는다()
    {
        // 준비: 쌓인 클릭 수가 29인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 29);

        // 실행: 게이지 %를 읽는다.
        int percent = fever.GaugePercent;

        // 확인: 58이어야 한다.
        Assert.That(percent, Is.EqualTo(58));
    }

    [Test]
    public void 가득_차는_클릭_수_1인_피버에서_한_번_충전하면_true를_돌려주고_피버가_시작된다()
    {
        // 준비: 가득 차는 클릭 수가 1인 피버를 만든다.
        Fever fever = new Fever(1, DurationSeconds, DamageMultiplier);

        // 실행: 한 번 충전한다.
        bool result = fever.TryCharge();

        // 확인: true를 돌려주고 피버가 시작되어야 한다.
        Assert.That((result, fever.IsActive), Is.EqualTo((true, true)));
    }

    [Test]
    public void 배율이_정확히_1이면_예외_없이_만들어지고_피버가_아니다()
    {
        // 준비: 배율 1로 피버를 만든다.
        Fever fever = new Fever(ClicksToFill, DurationSeconds, 1);

        // 실행: 피버 여부를 읽는다.
        bool isActive = fever.IsActive;

        // 확인: 피버가 아니어야 한다.
        Assert.That(isActive, Is.False);
    }

    [Test]
    public void 피버_중인_피버_50_10_2에서_충전하면_false를_돌려주고_쌓인_클릭_수_0_남은_시간_10이_그대로다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, ClicksToFill);

        // 실행: 피버 중에 충전한다.
        bool result = fever.TryCharge();

        // 확인: false를 돌려주고 쌓인 클릭 수 0, 남은 시간 10이 그대로여야 한다.
        Assert.That((result, fever.ChargedClicks, fever.RemainingSeconds), Is.EqualTo((false, 0, 10f)));
    }

    [Test]
    public void 클릭_수가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 클릭 수 0으로 피버를 만드는 일을 정한다.
        TestDelegate create = () => new Fever(0, DurationSeconds, DamageMultiplier);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 클릭_수가_음수_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 클릭 수 -1로 피버를 만드는 일을 정한다.
        TestDelegate create = () => new Fever(-1, DurationSeconds, DamageMultiplier);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 지속_시간이_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 지속 시간 0으로 피버를 만드는 일을 정한다.
        TestDelegate create = () => new Fever(ClicksToFill, 0f, DamageMultiplier);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 지속_시간이_음수_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 지속 시간 -1로 피버를 만드는 일을 정한다.
        TestDelegate create = () => new Fever(ClicksToFill, -1f, DamageMultiplier);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 배율이_0_99이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 배율 0.99로 피버를 만드는 일을 정한다.
        TestDelegate create = () => new Fever(ClicksToFill, DurationSeconds, 0.99);

        // 실행과 확인: 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 기획_값_50_10_2로_새로_만든_피버이면_1이다()
    {
        // 준비: 기획 값 50·10·2로 피버를 새로 만든다.
        Fever fever = new Fever(ClicksToFill, DurationSeconds, DamageMultiplier);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1).Within(Tolerance));
    }

    [Test]
    public void 배율_2로_만든_피버_50_10_2를_50번_충전해_피버_중이면_2다()
    {
        // 준비: 배율 2로 만든 피버를 50번 충전해 피버 중으로 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 2, ClicksToFill);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 2여야 한다.
        Assert.That(multiplier, Is.EqualTo(2).Within(Tolerance));
    }

    [Test]
    public void 배율_3으로_만든_피버_50_10_3을_50번_충전해_피버_중이면_3이다()
    {
        // 준비: 배율 3으로 만든 피버를 50번 충전해 피버 중으로 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 3, ClicksToFill);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 3이어야 한다.
        Assert.That(multiplier, Is.EqualTo(3).Within(Tolerance));
    }

    [Test]
    public void 쌓인_클릭_수가_49인_피버_50_10_2이면_1이다_50번째_클릭은_일반_대미지()
    {
        // 준비: 쌓인 클릭 수가 49인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 49);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1).Within(Tolerance));
    }

    [Test]
    public void 배율이_정확히_1인_피버_50_10_1을_50번_충전해_피버_중이면_1이다()
    {
        // 준비: 배율 1로 만든 피버를 50번 충전해 피버 중으로 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 1, ClicksToFill);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1).Within(Tolerance));
    }

    [Test]
    public void 배율_1_5로_만든_피버_50_10_1_5를_50번_충전해_피버_중이면_1_5다()
    {
        // 준비: 배율 1.5로 만든 피버를 50번 충전해 피버 중으로 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, 1.5, ClicksToFill);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1.5여야 한다.
        Assert.That(multiplier, Is.EqualTo(1.5).Within(Tolerance));
    }

    [Test]
    public void 가득_차는_클릭_수_1인_피버_1_10_2를_한_번_충전하면_2다()
    {
        // 준비: 가득 차는 클릭 수가 1인 피버를 한 번 충전한다.
        Fever fever = CreateChargedFever(1, 1);

        // 실행: 대미지 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 2여야 한다.
        Assert.That(multiplier, Is.EqualTo(2).Within(Tolerance));
    }

    [Test]
    public void 피버_중인_피버_50_10_2에서_충전해_TryCharge가_false이면_배율이_2_그대로다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = CreateChargedFever(ClicksToFill, ClicksToFill);

        // 실행: 피버 중에 충전하고 대미지 배율을 읽는다.
        bool result = fever.TryCharge();
        double multiplier = fever.DamageMultiplier;

        // 확인: false를 돌려주고 배율이 2 그대로여야 한다.
        Assert.That((result, multiplier), Is.EqualTo((false, 2.0)));
    }

    // 배율이 damageMultiplier이고 가득 차는 클릭 수가 clicksToFill인 새 피버를 chargeCount번 충전해 돌려준다.
    private static Fever CreateChargedFever(int clicksToFill, double damageMultiplier, int chargeCount)
    {
        // 기획 값으로 피버를 새로 만든다
        Fever fever = new Fever(clicksToFill, DurationSeconds, damageMultiplier);

        // 정한 횟수만큼 충전한다
        for (int i = 0; i < chargeCount; i++)
        {
            fever.TryCharge();
        }

        return fever;
    }

    // 가득 차는 클릭 수가 clicksToFill인 새 피버를 chargeCount번 충전해 돌려준다.
    private static Fever CreateChargedFever(int clicksToFill, int chargeCount)
    {
        // 기획 값으로 피버를 새로 만든다
        Fever fever = new Fever(clicksToFill, DurationSeconds, DamageMultiplier);

        // 정한 횟수만큼 충전한다
        for (int i = 0; i < chargeCount; i++)
        {
            fever.TryCharge();
        }

        return fever;
    }
}
