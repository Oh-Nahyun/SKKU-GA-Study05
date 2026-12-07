using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드 엔티티가 기획자 규칙대로 비용·효과를 계산하고 레벨을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    private const double BaseCost = 100;
    private const double CostGrowthRate = 1.15;
    private const double EffectPerLevel = 2.5;
    private const int MaxLevel = 10;

    // 소수 곱셈의 반올림 오차를 허용하는 범위.
    private const double Tolerance = 1e-9;

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0인 업그레이드를 만들고 레벨을 하나 올린다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);
        upgrade.TryLevelUp();

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용 × 비용 증가율이어야 한다.
        Assert.That(cost, Is.EqualTo(BaseCost * CostGrowthRate).Within(Tolerance));
    }

    [Test]
    public void 효과는_레벨당_효과에_레벨을_곱한_값이다()
    {
        // 준비: 레벨 4인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 4);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 4여야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 4).Within(Tolerance));
    }

    [Test]
    public void 최대_레벨에서_레벨을_올리면_실패한다()
    {
        // 준비: 최대 레벨인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        bool result = upgrade.TryLevelUp();

        // 확인: 올리지 못했다고 답해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 최대_레벨에서_레벨을_올려도_레벨은_그대로다()
    {
        // 준비: 최대 레벨인 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 최대 레벨에 머물러야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비: 레벨 -1로 업그레이드를 만드는 일을 정한다.
        UpgradeSpec spec = CreateSpec();
        TestDelegate create = () => new Upgrade(spec, -1);

        // 실행과 확인: 레벨 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비: 최대 레벨 + 1로 업그레이드를 만드는 일을 정한다.
        UpgradeSpec spec = CreateSpec();
        TestDelegate create = () => new Upgrade(spec, MaxLevel + 1);

        // 실행과 확인: 레벨 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    private static UpgradeSpec CreateSpec()
    {
        // UpgradeSpec은 Inspector용 private 필드만 있으므로 직렬화 필드 이름으로 값을 채워 만든다.
        string json = FormattableString.Invariant(
            $"{{\"_type\":{(int)UpgradeType.ClickFlat},\"_name\":\"테스트\",\"_descriptionFormat\":\"+{{0}}\",\"_costCurrencyType\":{(int)CurrencyType.Gold},\"_baseCost\":{BaseCost},\"_costGrowthRate\":{CostGrowthRate},\"_effectPerLevel\":{EffectPerLevel},\"_maxLevel\":{MaxLevel}}}");
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }
}
