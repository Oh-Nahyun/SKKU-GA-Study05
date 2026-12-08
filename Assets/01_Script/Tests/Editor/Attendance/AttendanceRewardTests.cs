using System;
using NUnit.Framework;
using UnityEngine;

// 출석 보상 기획 값이 재화로 바뀌고, 잘못된 금액과 재화 종류를 막는지 확인하는 테스트.
public class AttendanceRewardTests
{
    [Test]
    public void 젬_10인_보상이면_젬_10인_재화를_돌려준다()
    {
        // 준비: 젬 10인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 10);

        // 실행: 보상의 재화를 읽는다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 10이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 골드_1000인_보상이면_골드_1000인_재화를_돌려준다()
    {
        // 준비: 골드 1000인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 1000);

        // 실행: 보상의 재화를 읽는다.
        Currency currency = reward.ToCurrency();

        // 확인: 골드 1000이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 1000)));
    }

    [Test]
    public void 금액이_1인_보상이면_금액_1인_재화를_돌려준다()
    {
        // 준비: 금액이 1인 젬 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 1);

        // 실행: 보상의 재화를 읽는다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 1이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 1)));
    }

    [Test]
    public void 금액이_0점5인_보상이면_금액_0점5인_재화를_돌려준다()
    {
        // 준비: 금액이 0.5인 젬 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 0.5);

        // 실행: 보상의 재화를 읽는다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 0.5여야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 0.5)));
    }

    [Test]
    public void 금액이_0인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 0인 보상으로 재화를 읽는 일을 정한다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 0);
        TestDelegate read = () => reward.ToCurrency();

        // 실행과 확인: 금액 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 금액이_음수_10인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 -10인 보상으로 재화를 읽는 일을 정한다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, -10);
        TestDelegate read = () => reward.ToCurrency();

        // 실행과 확인: 금액 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 재화_종류가_Count인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 재화 종류가 Count인 보상으로 재화를 읽는 일을 정한다.
        AttendanceReward reward = CreateReward(CurrencyType.Count, 10);
        TestDelegate read = () => reward.ToCurrency();

        // 실행과 확인: 재화 종류 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 금액이_무한대인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 무한대인 보상으로 재화를 읽는 일을 정한다.
        AttendanceReward reward = CreateRewardWithAmount(CurrencyType.Gem, double.PositiveInfinity);
        TestDelegate read = () => reward.ToCurrency();

        // 실행과 확인: 금액 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 금액이_NaN인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 NaN인 보상으로 재화를 읽는 일을 정한다.
        AttendanceReward reward = CreateRewardWithAmount(CurrencyType.Gem, double.NaN);
        TestDelegate read = () => reward.ToCurrency();

        // 실행과 확인: 금액 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    private static AttendanceReward CreateRewardWithAmount(CurrencyType type, double amount)
    {
        // JSON으로 쓸 수 없는 금액(NaN, 무한대)은 직렬화 필드에 리플렉션으로 직접 넣는다.
        AttendanceReward reward = CreateReward(type, 1);
        typeof(AttendanceReward)
            .GetField("_amount", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(reward, amount);
        return reward;
    }

    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        // AttendanceReward는 Inspector용 private 필드만 있으므로 직렬화 필드 이름으로 값을 채워 만든다.
        string json = FormattableString.Invariant($"{{\"_currencyType\":{(int)type},\"_amount\":{amount}}}");
        return JsonUtility.FromJson<AttendanceReward>(json);
    }
}
