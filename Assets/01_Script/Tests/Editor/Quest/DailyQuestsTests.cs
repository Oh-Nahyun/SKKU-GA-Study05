using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// 하루치 퀘스트가 자정 초기화, 목표 종류별 진행, 받기·표시 순서·테이블 검증을 규칙대로 하는지 확인하는 테스트.
public class DailyQuestsTests
{
    private static readonly DateTime Dec7 = new DateTime(2026, 12, 7);
    private static readonly DateTime Dec8 = new DateTime(2026, 12, 8);
    private static readonly DateTime Dec9 = new DateTime(2026, 12, 9);
    private static readonly DateTime Dec12 = new DateTime(2026, 12, 12);

    private static List<QuestSpec> SpecTable()
    {
        // 확정 스펙 표의 6줄
        return new List<QuestSpec>
        {
            QuestSpecFactory.Create("tap_100", "카피바라 100번 누르기", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 200),
            QuestSpecFactory.Create("tap_1000", "카피바라 1,000번 누르기", QuestGoalType.CapybaraTap, 1000, CurrencyType.Gem, 30),
            QuestSpecFactory.Create("gold_1000", "골드 1,000 모으기", QuestGoalType.GoldEarned, 1000, CurrencyType.Gem, 10),
            QuestSpecFactory.Create("gold_50000", "골드 50,000 모으기", QuestGoalType.GoldEarned, 50000, CurrencyType.Gem, 30),
            QuestSpecFactory.Create("upgrade_5", "업그레이드 5번 하기", QuestGoalType.UpgradeLevelUp, 5, CurrencyType.Gem, 10),
            QuestSpecFactory.Create("upgrade_20", "업그레이드 20번 하기", QuestGoalType.UpgradeLevelUp, 20, CurrencyType.Gem, 30)
        };
    }

    [Test]
    public void 스펙_표_6줄로_만들면_줄_순서대로_진행도_0인_퀘스트_6개가_생긴다()
    {
        // 실행: 스펙 표 6줄로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);

        // 확인: 줄 순서대로 6개, 모두 진행 중 0이어야 한다.
        Assert.That(dailyQuests.Quests.Select(q => q.Id), Is.EqualTo(new[] { "tap_100", "tap_1000", "gold_1000", "gold_50000", "upgrade_5", "upgrade_20" }));
        Assert.That(dailyQuests.Quests.All(q => q.Progress == 0 && q.State == QuestState.InProgress), Is.True);
    }

    [Test]
    public void 업그레이드_1을_보고하면_upgrade_5와_upgrade_20만_1이_되고_나머지는_0이다()
    {
        // 준비: 스펙 표 6줄로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);

        // 실행: 업그레이드 1번을 보고한다.
        bool changed = dailyQuests.Report(QuestGoalType.UpgradeLevelUp, 1);

        // 확인: 바뀌었고, 업그레이드 퀘스트 2개만 1이어야 한다.
        Assert.That(changed, Is.True);
        Assert.That(dailyQuests.Get("upgrade_5").Progress, Is.EqualTo(1));
        Assert.That(dailyQuests.Get("upgrade_20").Progress, Is.EqualTo(1));
        Assert.That(dailyQuests.Quests.Where(q => q.Spec.GoalType != QuestGoalType.UpgradeLevelUp).All(q => q.Progress == 0), Is.True);
    }

    [Test]
    public void 번_골드_12345를_보고하면_gold_1000은_1000에서_멈추고_gold_50000은_12345다()
    {
        // 준비: 스펙 표 6줄로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);

        // 실행: 번 골드 12,345를 보고한다.
        dailyQuests.Report(QuestGoalType.GoldEarned, 12345);

        // 확인: gold_1000은 받기 가능 1,000, gold_50000은 12,345여야 한다.
        Assert.That(dailyQuests.Get("gold_1000").Progress, Is.EqualTo(1000));
        Assert.That(dailyQuests.Get("gold_1000").State, Is.EqualTo(QuestState.Claimable));
        Assert.That(dailyQuests.Get("gold_50000").Progress, Is.EqualTo(12345));
    }

    [Test]
    public void 그_종류의_퀘스트가_모두_진행_중이_아니면_보고해도_false다()
    {
        // 준비: 업그레이드 퀘스트 2개를 모두 목표까지 채운다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.UpgradeLevelUp, 20);

        // 실행: 업그레이드 1번을 더 보고한다.
        bool changed = dailyQuests.Report(QuestGoalType.UpgradeLevelUp, 1);

        // 확인: 바뀐 것이 없어야 한다.
        Assert.That(changed, Is.False);
    }

    [Test]
    public void tap_100을_100까지_보고하면_HasClaimable이_false에서_true로_바뀐다()
    {
        // 준비: 모두 진행 중인 하루치 퀘스트를 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        bool before = dailyQuests.HasClaimable;

        // 실행: 누르기 100번을 보고한다.
        dailyQuests.Report(QuestGoalType.CapybaraTap, 100);

        // 확인: 처음에는 false, 지금은 true여야 한다.
        Assert.That(before, Is.False);
        Assert.That(dailyQuests.HasClaimable, Is.True);
        Assert.That(dailyQuests.GetClaimableIds(), Is.EqualTo(new[] { "tap_100" }));
    }

    [Test]
    public void 받기_가능한_퀘스트_하나만_받으면_HasClaimable은_false다()
    {
        // 준비: tap_100만 받기 가능하게 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.CapybaraTap, 100);

        // 실행: tap_100을 받는다.
        bool claimed = dailyQuests.TryClaim("tap_100");

        // 확인: 받았고, 받을 것이 남지 않아야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(dailyQuests.HasClaimable, Is.False);
        Assert.That(dailyQuests.Get("tap_100").State, Is.EqualTo(QuestState.Completed));
    }

    [Test]
    public void 같은_퀘스트를_두_번_받으면_두_번째는_false다()
    {
        // 준비: tap_100을 받는다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.CapybaraTap, 100);
        dailyQuests.TryClaim("tap_100");

        // 실행: 한 번 더 받는다.
        bool claimedAgain = dailyQuests.TryClaim("tap_100");

        // 확인: 실패해야 한다.
        Assert.That(claimedAgain, Is.False);
    }

    [Test]
    public void tap_100_완료_gold_1000_받기_가능_나머지_진행_중이면_표시_순서는_받기_가능_진행_중_완료다()
    {
        // 준비: tap_100은 받아서 완료, gold_1000은 받기 가능, 나머지는 진행 중으로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.CapybaraTap, 100);
        dailyQuests.TryClaim("tap_100");
        dailyQuests.Report(QuestGoalType.GoldEarned, 1000);

        // 실행: 표시 순서를 묻는다.
        IReadOnlyList<Quest> order = dailyQuests.GetDisplayOrder();

        // 확인: gold_1000, tap_1000, gold_50000, upgrade_5, upgrade_20, tap_100 순이어야 한다.
        Assert.That(order.Select(q => q.Id), Is.EqualTo(new[] { "gold_1000", "tap_1000", "gold_50000", "upgrade_5", "upgrade_20", "tap_100" }));
    }

    [Test]
    public void 없는_Id로_찾으면_예외가_난다()
    {
        // 준비: 스펙 표 6줄로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);

        // 실행·확인: 없는 Id로 찾으면 예외가 나야 한다.
        Assert.Throws<KeyNotFoundException>(() => dailyQuests.Get("nope"));
    }

    [Test]
    public void Id_형식_위반_Id_중복_목표_0인_줄이_있으면_세_문제를_모두_적은_예외가_난다()
    {
        // 준비: Id가 Tap-100인 줄, 같은 Id 두 줄, 목표 0인 줄을 넣는다.
        var specs = new List<QuestSpec>
        {
            QuestSpecFactory.Create("Tap-100", "대문자 하이픈", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 200),
            QuestSpecFactory.Create("gold_1000", "골드 1", QuestGoalType.GoldEarned, 1000, CurrencyType.Gem, 10),
            QuestSpecFactory.Create("gold_1000", "골드 2", QuestGoalType.GoldEarned, 1000, CurrencyType.Gem, 10),
            QuestSpecFactory.Create("upgrade_0", "목표 0", QuestGoalType.UpgradeLevelUp, 0, CurrencyType.Gem, 10)
        };

        // 실행: 하루치 퀘스트를 만든다.
        var exception = Assert.Throws<ArgumentException>(() => DailyQuests.CreateNew(specs, Dec8));

        // 확인: 메시지에 세 문제가 모두 있어야 한다.
        Assert.That(exception.Message, Does.Contain("Tap-100"));
        Assert.That(exception.Message, Does.Contain("겹칩니다"));
        Assert.That(exception.Message, Does.Contain("목표 수치(0)"));
    }

    [Test]
    public void Id나_이름이_비었거나_보상_금액이_1_미만이면_예외가_난다()
    {
        // 준비: Id 빈 줄, 이름 빈 줄, 보상 0인 줄을 넣는다.
        var specs = new List<QuestSpec>
        {
            QuestSpecFactory.Create("", "Id 없음", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 200),
            QuestSpecFactory.Create("no_name", " ", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 200),
            QuestSpecFactory.Create("zero_reward", "보상 0", QuestGoalType.CapybaraTap, 100, CurrencyType.Gold, 0)
        };

        // 실행: 하루치 퀘스트를 만든다.
        var exception = Assert.Throws<ArgumentException>(() => DailyQuests.CreateNew(specs, Dec8));

        // 확인: 세 문제가 모두 있어야 한다.
        Assert.That(exception.Message, Does.Contain("Id가 비어"));
        Assert.That(exception.Message, Does.Contain("이름이 비어"));
        Assert.That(exception.Message, Does.Contain("보상 금액(0)"));
    }

    [Test]
    public void 빈_테이블이면_예외가_난다()
    {
        // 실행·확인: 줄이 없는 테이블로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => DailyQuests.CreateNew(new List<QuestSpec>(), Dec8));
    }

    private static DailyQuests Dec8WithProgress()
    {
        // 기준 날짜 2026-12-08, tap_100 진행도 50, gold_1000은 받은 상태로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.CapybaraTap, 50);
        dailyQuests.Report(QuestGoalType.GoldEarned, 1000);
        dailyQuests.TryClaim("gold_1000");
        return dailyQuests;
    }

    [Test]
    public void 기준_날짜와_같은_날_23시_59분이면_초기화하지_않는다()
    {
        // 준비: 2026-12-08 기준, tap_100 50, gold_1000 받음.
        DailyQuests dailyQuests = Dec8WithProgress();

        // 실행: 2026-12-08 23:59로 확인한다.
        bool reset = dailyQuests.TryResetIfNewDay(new DateTime(2026, 12, 8, 23, 59, 0));

        // 확인: 바뀐 것이 없어야 한다.
        Assert.That(reset, Is.False);
        Assert.That(dailyQuests.Date, Is.EqualTo(Dec8));
        Assert.That(dailyQuests.Get("tap_100").Progress, Is.EqualTo(50));
        Assert.That(dailyQuests.Get("gold_1000").IsClaimed, Is.True);
    }

    [Test]
    public void 다음_날_0시가_되면_모두_진행도_0_받음_false로_돌아가고_기준_날짜가_바뀐다()
    {
        // 준비: 2026-12-08 기준, tap_100 50, gold_1000 받음.
        DailyQuests dailyQuests = Dec8WithProgress();

        // 실행: 2026-12-09 00:00으로 확인한다.
        bool reset = dailyQuests.TryResetIfNewDay(Dec9);

        // 확인: 초기화되고 기준 날짜는 2026-12-09여야 한다.
        Assert.That(reset, Is.True);
        Assert.That(dailyQuests.Date, Is.EqualTo(Dec9));
        Assert.That(dailyQuests.Quests.All(q => q.Progress == 0 && !q.IsClaimed && q.State == QuestState.InProgress), Is.True);
        Assert.That(dailyQuests.HasClaimable, Is.False);
    }

    [Test]
    public void 며칠_뒤에_확인해도_모두_초기화된다()
    {
        // 준비: 2026-12-08 기준, tap_100 50, gold_1000 받음.
        DailyQuests dailyQuests = Dec8WithProgress();

        // 실행: 2026-12-12로 확인한다.
        bool reset = dailyQuests.TryResetIfNewDay(Dec12);

        // 확인: 초기화되고 기준 날짜는 2026-12-12여야 한다.
        Assert.That(reset, Is.True);
        Assert.That(dailyQuests.Date, Is.EqualTo(Dec12));
        Assert.That(dailyQuests.Quests.All(q => q.Progress == 0 && !q.IsClaimed), Is.True);
    }

    [Test]
    public void 시계를_전날로_되돌리면_초기화하지_않는다()
    {
        // 준비: 2026-12-08 기준, tap_100 50, gold_1000 받음.
        DailyQuests dailyQuests = Dec8WithProgress();

        // 실행: 2026-12-07로 확인한다.
        bool reset = dailyQuests.TryResetIfNewDay(Dec7);

        // 확인: 바뀐 것이 없어야 한다.
        Assert.That(reset, Is.False);
        Assert.That(dailyQuests.Date, Is.EqualTo(Dec8));
        Assert.That(dailyQuests.Get("tap_100").Progress, Is.EqualTo(50));
        Assert.That(dailyQuests.Get("gold_1000").IsClaimed, Is.True);
    }

    [Test]
    public void 날짜_없는_상태는_처음_확인한_날로_초기화된다()
    {
        // 준비: 날짜 없음(저장된 적 없음) 상태로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), DateTime.MinValue);

        // 실행: 2026-12-08로 확인한다.
        bool reset = dailyQuests.TryResetIfNewDay(Dec8);

        // 확인: 기준 날짜가 2026-12-08이 되어야 한다.
        Assert.That(reset, Is.True);
        Assert.That(dailyQuests.Date, Is.EqualTo(Dec8));
    }

    [Test]
    public void 초기화한_뒤에도_같은_Id로_찾고_진행을_더할_수_있다()
    {
        // 준비: 2026-12-09로 초기화한다.
        DailyQuests dailyQuests = Dec8WithProgress();
        dailyQuests.TryResetIfNewDay(Dec9);

        // 실행: 누르기 1번을 보고한다.
        dailyQuests.Report(QuestGoalType.CapybaraTap, 1);

        // 확인: tap_100이 1이어야 한다.
        Assert.That(dailyQuests.Get("tap_100").Progress, Is.EqualTo(1));
    }
}
