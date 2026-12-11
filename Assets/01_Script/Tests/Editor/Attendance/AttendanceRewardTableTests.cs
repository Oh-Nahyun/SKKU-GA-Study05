using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 보상 테이블이 7줄을 받아 일차별 보상을 돌려주고, 잘못된 줄을 막는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    [Test]
    public void 보상_7줄로_만들면_일차마다_그_줄의_재화를_돌려준다()
    {
        // 준비: 1일차 젬 10부터 7일차 젬 70까지 7줄로 테이블을 만든다.
        var table = new AttendanceRewardTable(CreateRewards(7));

        // 실행: 1일차와 7일차 보상을 읽는다.
        Currency first = table.GetReward(1);
        Currency last = table.GetReward(7);

        // 확인: 1일차는 젬 10, 7일차는 젬 70이어야 한다.
        Assert.That(first, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(last, Is.EqualTo(new Currency(CurrencyType.Gem, 70)));
    }

    [Test]
    public void 보상이_6줄이면_ArgumentException을_던진다()
    {
        // 준비: 6줄로 테이블을 만드는 일을 정한다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(6));

        // 실행과 확인: 줄 수 예외가 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 금액이_0인_줄이_있으면_ArgumentException을_던진다()
    {
        // 준비: 3일차 금액이 0인 7줄로 테이블을 만드는 일을 정한다.
        List<AttendanceReward> rewards = CreateRewards(7);
        rewards[2] = new AttendanceReward(CurrencyType.Gold, 0);
        TestDelegate create = () => new AttendanceRewardTable(rewards);

        // 실행과 확인: 보상 값 예외가 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 일차가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 7줄 테이블에서 0일차 보상을 읽는 일을 정한다.
        var table = new AttendanceRewardTable(CreateRewards(7));
        TestDelegate read = () => table.GetReward(0);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 일차가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 7줄 테이블에서 8일차 보상을 읽는 일을 정한다.
        var table = new AttendanceRewardTable(CreateRewards(7));
        TestDelegate read = () => table.GetReward(8);

        // 실행과 확인: 일차 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    private static List<AttendanceReward> CreateRewards(int count)
    {
        // n일차 줄은 젬 n×10으로 채운다.
        var rewards = new List<AttendanceReward>();
        for (int day = 1; day <= count; day++)
        {
            rewards.Add(new AttendanceReward(CurrencyType.Gem, day * 10));
        }

        return rewards;
    }
}
