using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 출석 보상 테이블이 넣은 보상 줄을 그대로 돌려주는지 확인하는 테스트.
public class AttendanceRewardTableSOTests
{
    private AttendanceRewardTableSO _table;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 빈 테이블을 새로 만든다.
        _table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 테이블을 지운다.
        Object.DestroyImmediate(_table);
    }

    [Test]
    public void 보상_7줄을_넣으면_넣은_순서대로_7줄을_돌려준다()
    {
        // 준비: 젬 10, 젬 20, 골드 1000, 젬 50, 젬 100, 젬 500, 젬 1000 순서로 7줄을 넣는다.
        int gold = (int)CurrencyType.Gold;
        int gem = (int)CurrencyType.Gem;
        string json = "{\"_rewards\":["
            + $"{{\"_currencyType\":{gem},\"_amount\":10}},"
            + $"{{\"_currencyType\":{gem},\"_amount\":20}},"
            + $"{{\"_currencyType\":{gold},\"_amount\":1000}},"
            + $"{{\"_currencyType\":{gem},\"_amount\":50}},"
            + $"{{\"_currencyType\":{gem},\"_amount\":100}},"
            + $"{{\"_currencyType\":{gem},\"_amount\":500}},"
            + $"{{\"_currencyType\":{gem},\"_amount\":1000}}"
            + "]}";
        JsonUtility.FromJsonOverwrite(json, _table);

        // 실행: 보상 목록을 종류와 금액으로 읽는다.
        var rewards = _table.Rewards.Select(reward => (reward.CurrencyType, reward.Amount)).ToArray();

        // 확인: 넣은 순서대로 7줄이어야 한다.
        var expected = new[]
        {
            (CurrencyType.Gem, 10.0),
            (CurrencyType.Gem, 20.0),
            (CurrencyType.Gold, 1000.0),
            (CurrencyType.Gem, 50.0),
            (CurrencyType.Gem, 100.0),
            (CurrencyType.Gem, 500.0),
            (CurrencyType.Gem, 1000.0),
        };
        Assert.That(rewards, Is.EqualTo(expected));
    }

    [Test]
    public void 아무_줄도_넣지_않으면_빈_목록을_돌려준다()
    {
        // 준비: 아무 줄도 넣지 않은 테이블을 쓴다.

        // 실행: 보상 목록을 읽는다.
        var rewards = _table.Rewards;

        // 확인: 빈 목록이어야 한다.
        Assert.That(rewards, Is.Empty);
    }
}
