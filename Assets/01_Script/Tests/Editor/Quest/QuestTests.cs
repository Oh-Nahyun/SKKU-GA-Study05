using System;
using NUnit.Framework;

// 퀘스트 하나가 진행을 목표까지만 더하고, 받기 가능일 때만 한 번 받는지 확인하는 테스트.
public class QuestTests
{
    private static QuestSpec Tap100()
    {
        // 목표 100인 카피바라 누르기 퀘스트(보상 골드 200)
        return QuestSpecFactory.Create("tap_100", "카피바라 100번 누르기", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 200);
    }

    private static QuestSpec Gold1000()
    {
        // 목표 1,000인 골드 모으기 퀘스트(보상 젬 10)
        return QuestSpecFactory.Create("gold_1000", "골드 1,000 모으기", QuestGoalType.GoldEarned, 1000, CurrencyType.Gem, 10);
    }

    [Test]
    public void 목표_100인_퀘스트에_1을_99번_보고하면_진행도_99_상태_진행_중이다()
    {
        // 준비: 진행도 0인 목표 100 퀘스트를 만든다.
        var quest = new Quest(Tap100());

        // 실행: 1을 99번 보고한다.
        for (int i = 0; i < 99; i++)
        {
            quest.TryAddProgress(1);
        }

        // 확인: 진행도 99, 진행 중이어야 한다.
        Assert.That(quest.Progress, Is.EqualTo(99));
        Assert.That(quest.State, Is.EqualTo(QuestState.InProgress));
    }

    [Test]
    public void 진행도_99에서_1을_보고하면_진행도_100_상태_받기_가능이다()
    {
        // 준비: 진행도 99인 목표 100 퀘스트를 만든다.
        var quest = new Quest(Tap100(), 99);

        // 실행: 1을 보고한다.
        bool added = quest.TryAddProgress(1);

        // 확인: 더해졌고, 진행도 100, 받기 가능이어야 한다.
        Assert.That(added, Is.True);
        Assert.That(quest.Progress, Is.EqualTo(100));
        Assert.That(quest.State, Is.EqualTo(QuestState.Claimable));
    }

    [Test]
    public void 목표_1000인_퀘스트의_진행도_900에서_350을_보고하면_진행도는_1000에서_멈춘다()
    {
        // 준비: 진행도 900인 목표 1,000 골드 모으기 퀘스트를 만든다.
        var quest = new Quest(Gold1000(), 900);

        // 실행: 350을 보고한다.
        quest.TryAddProgress(350);

        // 확인: 진행도는 1,000이어야 한다.
        Assert.That(quest.Progress, Is.EqualTo(1000));
    }

    [Test]
    public void 소수_진행을_보고하면_그대로_더한다()
    {
        // 준비: 진행도 0인 골드 모으기 퀘스트를 만든다.
        var quest = new Quest(Gold1000());

        // 실행: 피버 배율로 생긴 소수 2.5를 보고한다.
        quest.TryAddProgress(2.5);

        // 확인: 진행도는 2.5여야 한다.
        Assert.That(quest.Progress, Is.EqualTo(2.5));
    }

    [Test]
    public void 받기_가능인_퀘스트에_1을_더_보고하면_false이고_진행도는_그대로다()
    {
        // 준비: 진행도 100인 목표 100 퀘스트(받기 가능)를 만든다.
        var quest = new Quest(Tap100(), 100);

        // 실행: 1을 더 보고한다.
        bool added = quest.TryAddProgress(1);

        // 확인: 실패하고 진행도는 100이어야 한다.
        Assert.That(added, Is.False);
        Assert.That(quest.Progress, Is.EqualTo(100));
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void 진행_중인_퀘스트에_0_음수_NaN_무한대를_보고하면_false이고_진행도는_그대로다(double amount)
    {
        // 준비: 진행도 10인 목표 100 퀘스트를 만든다.
        var quest = new Quest(Tap100(), 10);

        // 실행: 잘못된 양을 보고한다.
        bool added = quest.TryAddProgress(amount);

        // 확인: 실패하고 진행도는 10이어야 한다.
        Assert.That(added, Is.False);
        Assert.That(quest.Progress, Is.EqualTo(10));
    }

    [Test]
    public void 진행_중인_퀘스트를_받으면_false이고_받음은_false다()
    {
        // 준비: 진행도 50인 목표 100 퀘스트를 만든다.
        var quest = new Quest(Tap100(), 50);

        // 실행: 받는다.
        bool claimed = quest.TryClaim();

        // 확인: 실패하고 받지 않은 상태여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(quest.IsClaimed, Is.False);
        Assert.That(quest.State, Is.EqualTo(QuestState.InProgress));
    }

    [Test]
    public void 받기_가능인_퀘스트를_받으면_true이고_상태는_완료다()
    {
        // 준비: 진행도 100인 목표 100 퀘스트(받기 가능)를 만든다.
        var quest = new Quest(Tap100(), 100);

        // 실행: 받는다.
        bool claimed = quest.TryClaim();

        // 확인: 성공하고 완료여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(quest.IsClaimed, Is.True);
        Assert.That(quest.State, Is.EqualTo(QuestState.Completed));
    }

    [Test]
    public void 완료된_퀘스트를_한_번_더_받으면_false다()
    {
        // 준비: 받은 퀘스트를 만든다.
        var quest = new Quest(Tap100(), 100);
        quest.TryClaim();

        // 실행: 한 번 더 받는다.
        bool claimedAgain = quest.TryClaim();

        // 확인: 두 번째는 실패해야 한다(중복 지급 방지).
        Assert.That(claimedAgain, Is.False);
        Assert.That(quest.State, Is.EqualTo(QuestState.Completed));
    }

    [Test]
    public void 완료된_퀘스트에_진행을_보고하면_false이고_진행도는_그대로다()
    {
        // 준비: 받은 퀘스트를 만든다.
        var quest = new Quest(Tap100(), 100, true);

        // 실행: 진행을 보고한다.
        bool added = quest.TryAddProgress(1);

        // 확인: 실패하고 진행도는 100이어야 한다.
        Assert.That(added, Is.False);
        Assert.That(quest.Progress, Is.EqualTo(100));
    }

    [Test]
    public void 목표를_넘는_진행도로_만들면_예외가_난다()
    {
        // 준비·실행·확인: 진행도 101로 목표 100 퀘스트를 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Quest(Tap100(), 101));
    }

    [Test]
    public void 목표를_채우지_않았는데_받은_상태로_만들면_예외가_난다()
    {
        // 준비·실행·확인: 진행도 50인데 받은 상태로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Quest(Tap100(), 50, true));
    }

    [Test]
    public void Id가_같으면_진행도가_달라도_같은_퀘스트다()
    {
        // 준비: 같은 Id로 진행도가 다른 퀘스트 둘을 만든다.
        var first = new Quest(Tap100(), 10);
        var second = new Quest(Tap100(), 50);

        // 확인: 같은 퀘스트이고 해시도 같아야 한다.
        Assert.That(first.Equals(second), Is.True);
        Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
    }

    [Test]
    public void Id가_다르면_다른_퀘스트다()
    {
        // 준비: Id가 다른 퀘스트 둘을 만든다.
        var tap = new Quest(Tap100());
        var gold = new Quest(Gold1000());

        // 확인: 다른 퀘스트여야 하고, null과도 같지 않아야 한다.
        Assert.That(tap.Equals(gold), Is.False);
        Assert.That(tap.Equals(null), Is.False);
    }
}
