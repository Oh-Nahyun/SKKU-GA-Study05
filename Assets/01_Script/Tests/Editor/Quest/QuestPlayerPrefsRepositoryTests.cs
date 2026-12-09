using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 퀘스트 저장소가 계정별 PlayerPrefs 키로 진행 상태를 저장하고, 없거나 깨진 값은 기본 상태로 불러오는지 확인하는 테스트.
public class QuestPlayerPrefsRepositoryTests
{
    private const string EmailA = "quest-test-a@example.com";
    private const string EmailB = "quest-test-b@example.com";

    private static readonly DateTime Dec8 = new DateTime(2026, 12, 8);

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

    [SetUp]
    public void SetUp()
    {
        // 두 테스트 이메일의 퀘스트 키를 지워 깨끗하게 시작한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [TearDown]
    public void TearDown()
    {
        // 두 테스트 이메일의 퀘스트 키를 지워 테스트가 쓴 PlayerPrefs 키를 정리한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    private static void DeleteKeys(string email)
    {
        // 날짜 키와 퀘스트마다 진행도·받음 키를 지운다.
        PlayerPrefs.DeleteKey(email + "_Quest_Date");
        foreach (QuestSpec spec in SpecTable())
        {
            PlayerPrefs.DeleteKey($"{email}_Quest_{spec.Id}_Progress");
            PlayerPrefs.DeleteKey($"{email}_Quest_{spec.Id}_Claimed");
        }
    }

    private static DailyQuests Dec8WithProgress()
    {
        // 기준 날짜 2026-12-08, tap_100 진행도 37.5, gold_1000은 받은 상태로 만든다.
        var dailyQuests = DailyQuests.CreateNew(SpecTable(), Dec8);
        dailyQuests.Report(QuestGoalType.CapybaraTap, 37.5);
        dailyQuests.Report(QuestGoalType.GoldEarned, 1000);
        dailyQuests.TryClaim("gold_1000");
        return dailyQuests;
    }

    private static void AssertDefault(DailyQuests loaded)
    {
        // 날짜 없음, 모든 퀘스트가 진행도 0·받지 않음이어야 한다.
        Assert.That(loaded.Date, Is.EqualTo(DateTime.MinValue));
        Assert.That(loaded.Quests.All(q => q.Progress == 0 && !q.IsClaimed), Is.True);
    }

    [Test]
    public void 계정_A로_저장한_뒤_계정_A로_불러오면_날짜와_진행도_받음이_모두_같다()
    {
        // 준비: 계정 A로 (2026-12-08, tap_100 37.5, gold_1000 받음)을 저장한다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());

        // 실행: 계정 A로 새로 만든 저장소에서 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: 저장한 값과 같아야 한다.
        Assert.That(loaded.Date, Is.EqualTo(Dec8));
        Assert.That(loaded.Get("tap_100").Progress, Is.EqualTo(37.5));
        Assert.That(loaded.Get("gold_1000").Progress, Is.EqualTo(1000));
        Assert.That(loaded.Get("gold_1000").IsClaimed, Is.True);
        Assert.That(loaded.Get("gold_50000").Progress, Is.EqualTo(1000));
        Assert.That(loaded.Get("upgrade_5").Progress, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A로_저장하면_PlayerPrefs에_계정_A의_날짜_진행도_받음_키가_생긴다()
    {
        // 준비·실행: 계정 A로 저장한다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());

        // 확인: 키 이름과 값이 정한 형식이어야 한다.
        Assert.That(PlayerPrefs.GetString(EmailA + "_Quest_Date", null), Is.EqualTo("2026-12-08"));
        Assert.That(PlayerPrefs.GetString(EmailA + "_Quest_tap_100_Progress", null), Is.EqualTo("37.5"));
        Assert.That(PlayerPrefs.GetInt(EmailA + "_Quest_gold_1000_Claimed", -1), Is.EqualTo(1));
        Assert.That(PlayerPrefs.GetInt(EmailA + "_Quest_tap_100_Claimed", -1), Is.EqualTo(0));
    }

    [Test]
    public void 계정_A로_저장한_뒤_계정_B로_불러오면_기본_상태다()
    {
        // 준비: 계정 A로 저장한다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());

        // 실행: 계정 B로 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailB).Load(SpecTable());

        // 확인: 기본 상태여야 한다.
        AssertDefault(loaded);
    }

    [Test]
    public void 저장한_적_없으면_기본_상태다()
    {
        // 실행: 저장한 적 없는 계정 A로 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: 기본 상태여야 한다.
        AssertDefault(loaded);
    }

    [Test]
    public void 날짜_키가_abc면_기본_상태다()
    {
        // 준비: 계정 A로 저장한 뒤 날짜 키를 abc로 망가뜨린다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());
        PlayerPrefs.SetString(EmailA + "_Quest_Date", "abc");

        // 실행: 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: 기본 상태여야 한다.
        AssertDefault(loaded);
    }

    [TestCase("-3")]
    [TestCase("abc")]
    [TestCase("NaN")]
    public void tap_100의_진행도_키만_깨지면_tap_100만_0이고_나머지는_저장한_값이다(string brokenProgress)
    {
        // 준비: 계정 A로 저장한 뒤 tap_100의 진행도 키만 망가뜨린다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());
        PlayerPrefs.SetString(EmailA + "_Quest_tap_100_Progress", brokenProgress);

        // 실행: 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: tap_100만 0·받지 않음이고, gold_1000은 받은 상태 그대로여야 한다.
        Assert.That(loaded.Date, Is.EqualTo(Dec8));
        Assert.That(loaded.Get("tap_100").Progress, Is.EqualTo(0));
        Assert.That(loaded.Get("tap_100").IsClaimed, Is.False);
        Assert.That(loaded.Get("gold_1000").IsClaimed, Is.True);
    }

    [Test]
    public void tap_100이_받음_1인데_진행도_50이면_tap_100은_0_받음_false다()
    {
        // 준비: 계정 A로 저장한 뒤 tap_100을 (진행도 50, 받음 1)로 맞지 않게 바꾼다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());
        PlayerPrefs.SetString(EmailA + "_Quest_tap_100_Progress", "50");
        PlayerPrefs.SetInt(EmailA + "_Quest_tap_100_Claimed", 1);

        // 실행: 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: tap_100은 0·받지 않음이어야 한다.
        Assert.That(loaded.Get("tap_100").Progress, Is.EqualTo(0));
        Assert.That(loaded.Get("tap_100").IsClaimed, Is.False);
    }

    [Test]
    public void 저장된_진행도가_목표보다_크면_목표로_맞춘다()
    {
        // 준비: 계정 A로 저장한 뒤 tap_100의 진행도를 150으로 바꾼다(기획에서 목표를 줄인 경우).
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());
        PlayerPrefs.SetString(EmailA + "_Quest_tap_100_Progress", "150");

        // 실행: 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: tap_100은 100, 받기 가능이어야 한다.
        Assert.That(loaded.Get("tap_100").Progress, Is.EqualTo(100));
        Assert.That(loaded.Get("tap_100").State, Is.EqualTo(QuestState.Claimable));
    }

    [Test]
    public void 받음_키가_0이나_1이_아니면_그_퀘스트는_0_받음_false다()
    {
        // 준비: 계정 A로 저장한 뒤 gold_1000의 받음 키를 7로 바꾼다.
        new QuestPlayerPrefsRepository(EmailA).Save(Dec8WithProgress());
        PlayerPrefs.SetInt(EmailA + "_Quest_gold_1000_Claimed", 7);

        // 실행: 불러온다.
        DailyQuests loaded = new QuestPlayerPrefsRepository(EmailA).Load(SpecTable());

        // 확인: gold_1000은 0·받지 않음이어야 한다.
        Assert.That(loaded.Get("gold_1000").Progress, Is.EqualTo(0));
        Assert.That(loaded.Get("gold_1000").IsClaimed, Is.False);
    }

    [Test]
    public void 빈_이메일로_저장소를_만들면_예외가_난다()
    {
        // 실행·확인: 빈 이메일로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new QuestPlayerPrefsRepository(""));
    }
}
