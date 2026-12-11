using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;

// 서버가 주는 day,type,amount 형식의 출석 보상 CSV를 CsvHelper로 읽어 출석 보상 테이블로 바꾼다.
public static class AttendanceRewardCsvParser
{
    private const string DayHeader = "day";
    private const string TypeHeader = "type";
    private const string AmountHeader = "amount";

    public static AttendanceRewardTable Parse(string csv)
    {
        // 1. 내용이 비어 있으면 읽을 것이 없다
        if (string.IsNullOrWhiteSpace(csv))
        {
            throw new FormatException("출석 보상 CSV가 비어 있습니다.");
        }

        // 2. 숫자는 문화권과 상관없이 읽고, 머리글은 앞뒤 공백·BOM·대소문자를 무시하고 맞춘다
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            PrepareHeaderForMatch = args => args.Header.Trim('﻿', ' ', '\t').ToLowerInvariant(),
        };

        using var reader = new StringReader(csv);
        using var csvReader = new CsvReader(reader, config);

        // 3. 첫 줄을 머리글로 읽는다
        if (!csvReader.Read() || !csvReader.ReadHeader())
        {
            throw new FormatException("출석 보상 CSV에 머리글 줄이 없습니다.");
        }

        // 4. 줄마다 일차, 재화 종류, 금액을 읽어 일차별로 모은다
        var rewardsByDay = new SortedDictionary<int, AttendanceReward>();
        while (csvReader.Read())
        {
            int row = csvReader.Parser.Row;
            try
            {
                int day = csvReader.GetField<int>(DayHeader);
                CurrencyType type = ParseCurrencyType(csvReader.GetField(TypeHeader), row);
                double amount = csvReader.GetField<double>(AmountHeader);

                // 같은 일차가 두 번 나오면 어느 쪽이 맞는지 알 수 없다
                if (rewardsByDay.ContainsKey(day))
                {
                    throw new FormatException($"{row}번째 줄: {day}일차가 두 번 나옵니다.");
                }

                rewardsByDay.Add(day, new AttendanceReward(type, amount));
            }
            catch (CsvHelperException exception)
            {
                // CsvHelper가 값을 읽지 못하면 몇 번째 줄인지 붙여 알린다
                throw new FormatException($"{row}번째 줄을 읽지 못했습니다: {exception.Message}", exception);
            }
        }

        // 5. 일차가 1부터 빠짐없이 이어지는지 확인하고 일차 순서대로 줄을 세운다
        var rewards = new List<AttendanceReward>();
        int expectedDay = 1;
        foreach (KeyValuePair<int, AttendanceReward> pair in rewardsByDay)
        {
            if (pair.Key != expectedDay)
            {
                throw new FormatException($"출석 보상 CSV에 {expectedDay}일차가 없습니다.");
            }

            rewards.Add(pair.Value);
            expectedDay++;
        }

        // 6. 줄 수와 보상 값 검증은 테이블에 맡긴다
        return new AttendanceRewardTable(rewards);
    }

    private static CurrencyType ParseCurrencyType(string text, int row)
    {
        // 숫자가 아닌 이름(Gold, Gem 등)만 재화 종류로 받는다
        string trimmed = text?.Trim();
        bool isName = !string.IsNullOrEmpty(trimmed) && !char.IsDigit(trimmed[0]) && trimmed[0] != '-';
        if (!isName || !Enum.TryParse(trimmed, true, out CurrencyType type))
        {
            throw new FormatException($"{row}번째 줄: '{text}'는 알 수 없는 재화 종류입니다.");
        }

        return type;
    }
}
