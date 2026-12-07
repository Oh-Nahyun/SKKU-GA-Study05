using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙대로 만들어지고 계산되는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 금액이_음수이면_만들_수_없다()
    {
        // 준비: 음수 금액으로 재화를 만드는 일을 정한다.
        TestDelegate create = () => new Currency(CurrencyType.Gold, -1);

        // 실행과 확인: 금액 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_더해진다()
    {
        // 준비: 골드 100과 골드 50을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 50);

        // 실행: 둘을 더한다.
        Currency result = left + right;

        // 확인: 골드 150이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 150)));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_빠진다()
    {
        // 준비: 골드 100과 골드 30을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 30);

        // 실행: 앞에서 뒤를 뺀다.
        Currency result = left - right;

        // 확인: 골드 70이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 70)));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 골드 50과 그보다 많은 골드 100을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 50);
        Currency right = new Currency(CurrencyType.Gold, 100);

        // 실행: 적은 쪽에서 많은 쪽을 뺀다.
        Currency result = left - right;

        // 확인: 음수가 아니라 골드 0이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 골드와 젬을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 100);
        Currency gem = new Currency(CurrencyType.Gem, 100);

        // 실행과 확인: 둘을 더하면 계산할 수 없다는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => _ = gold + gem);
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 따로 만든 골드 100 두 개를 만든다.
        Currency first = new Currency(CurrencyType.Gold, 100);
        Currency second = new Currency(CurrencyType.Gold, 100);

        // 실행: == 로 비교한다.
        bool result = first == second;

        // 확인: 같은 값이어야 한다.
        Assert.That(result, Is.True);
    }
}
