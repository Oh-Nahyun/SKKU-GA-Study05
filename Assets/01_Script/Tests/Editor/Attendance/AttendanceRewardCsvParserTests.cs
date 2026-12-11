using System;
using System.Linq;
using NUnit.Framework;

// 서버가 주는 출석 보상 CSV를 출석 보상 테이블로 읽고, 잘못된 CSV를 막는지 확인하는 테스트.
public class AttendanceRewardCsvParserTests
{
    private const string ServerCsv =
        "day,type,amount\r\n" +
        "1,Gem,999\r\n" +
        "2,Gem,999\r\n" +
        "3,Gold,3000\r\n" +
        "4,Gem,4000\r\n" +
        "5,Gem,5000\r\n" +
        "6,Gem,5000\r\n" +
        "7,Gem,70000\r\n";

    [Test]
    public void 서버_CSV를_읽으면_일차_순서대로_7줄을_돌려준다()
    {
        // 준비: 서버가 주는 형식의 CSV를 쓴다.

        // 실행: CSV를 읽어 보상을 종류와 금액으로 뽑는다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(ServerCsv);
        var rewards = table.Rewards.Select(reward => (reward.CurrencyType, reward.Amount)).ToArray();

        // 확인: CSV 순서대로 7줄이어야 한다.
        var expected = new[]
        {
            (CurrencyType.Gem, 999.0),
            (CurrencyType.Gem, 999.0),
            (CurrencyType.Gold, 3000.0),
            (CurrencyType.Gem, 4000.0),
            (CurrencyType.Gem, 5000.0),
            (CurrencyType.Gem, 5000.0),
            (CurrencyType.Gem, 70000.0),
        };
        Assert.That(rewards, Is.EqualTo(expected));
    }

    [Test]
    public void 줄_순서가_섞여_있어도_일차_순서대로_세운다()
    {
        // 준비: 7일차 줄을 맨 앞에 둔 CSV를 만든다.
        string csv = "day,type,amount\n7,Gem,70\n1,Gem,10\n2,Gem,20\n3,Gold,30\n4,Gem,40\n5,Gem,50\n6,Gem,60\n";

        // 실행: CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 1일차는 젬 10, 7일차는 젬 70이어야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 70)));
    }

    [Test]
    public void 머리글_대소문자와_BOM과_재화_이름_대소문자는_무시한다()
    {
        // 준비: BOM이 붙은 대문자 머리글과 소문자 재화 이름을 쓴 CSV를 만든다.
        string csv = "﻿Day,Type,Amount\n1,gem,10\n2,GEM,20\n3,gold,30\n4,Gem,40\n5,Gem,50\n6,Gem,60\n7,Gem,70\n";

        // 실행: CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 3일차는 골드 30이어야 한다.
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gold, 30)));
    }

    [Test]
    public void 빈_문자열이면_FormatException을_던진다()
    {
        // 실행과 확인: 빈 CSV를 읽으면 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(string.Empty));
    }

    [Test]
    public void 알_수_없는_재화_종류면_FormatException을_던진다()
    {
        // 준비: 3일차 재화 종류가 Diamond인 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gold,3000", "3,Diamond,3000");

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 재화_종류가_숫자면_FormatException을_던진다()
    {
        // 준비: 3일차 재화 종류를 숫자 0으로 쓴 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gold,3000", "3,0,3000");

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 금액이_숫자가_아니면_FormatException을_던진다()
    {
        // 준비: 3일차 금액이 abc인 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gold,3000", "3,Gold,abc");

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 같은_일차가_두_번_나오면_FormatException을_던진다()
    {
        // 준비: 3일차 줄을 2일차로 바꿔 2일차가 두 번 나오는 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gold,3000", "2,Gold,3000");

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 중간_일차가_빠지면_FormatException을_던진다()
    {
        // 준비: 3일차 줄을 8일차로 바꿔 3일차가 빠진 CSV를 만든다.
        string csv = ServerCsv.Replace("3,Gold,3000", "8,Gold,3000");

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 머리글에_amount가_없으면_FormatException을_던진다()
    {
        // 준비: amount 열이 없는 CSV를 만든다.
        string csv = "day,type\n1,Gem\n";

        // 실행과 확인: 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 줄이_6개뿐이면_ArgumentException을_던진다()
    {
        // 준비: 7일차 줄을 지운 CSV를 만든다.
        string csv = ServerCsv.Replace("7,Gem,70000\r\n", string.Empty);

        // 실행과 확인: 테이블 줄 수 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => AttendanceRewardCsvParser.Parse(csv));
    }
}
