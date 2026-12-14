using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에서 출석 보상 JSON을 DTO로 받아 출석 보상 테이블로 불러오는 저장소.
public class AttendanceRewardServerRepository : IAttendanceRewardTableRepository
{
    private const string RewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    public async Task<AttendanceRewardTable> LoadAsync()
    {
        using UnityWebRequest request = UnityWebRequest.Get(RewardTableUrl);

        // 1. 요청을 보내고 응답을 기다린다
        await request.SendWebRequest();

        // 2. 요청이 실패하면 응답 코드와 이유를 담아 예외를 던진다
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"출석 보상 테이블을 받지 못했습니다: {request.responseCode}, {request.error} ({RewardTableUrl})");
        }

        // 3. 받은 JSON을 DTO로 바꾸고, 그 DTO를 출석 보상 테이블로 바꾼다
        AttendanceRewardTableDTO table = ParseJson(request.downloadHandler.text);
        return ToRewardTable(table);
    }

    private static AttendanceRewardTableDTO ParseJson(string json)
    {
        // 1. 내용이 비어 있으면 읽을 것이 없다
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new FormatException("출석 보상 JSON이 비어 있습니다.");
        }

        // 2. JSON을 DTO로 바꾼다. 형식이 틀리면 JsonUtility가 ArgumentException을 던진다
        AttendanceRewardTableDTO table;
        try
        {
            table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"출석 보상 JSON을 읽지 못했습니다: {exception.Message}", exception);
        }

        // 3. 보상 목록이 없는 응답은 쓸 수 없다
        if (table == null || table.rewards == null)
        {
            throw new FormatException("출석 보상 JSON에 rewards가 없습니다.");
        }

        return table;
    }

    private static AttendanceRewardTable ToRewardTable(AttendanceRewardTableDTO table)
    {
        // 1. 줄마다 일차별로 모은다. 빈 줄과 같은 일차가 두 번 나오는 줄은 막는다
        var rewardsByDay = new SortedDictionary<int, AttendanceRewardDTO>();
        for (int i = 0; i < table.rewards.Count; i++)
        {
            AttendanceRewardDTO dto = table.rewards[i];
            if (dto == null)
            {
                throw new FormatException($"rewards의 {i + 1}번째 줄이 비어 있습니다.");
            }

            if (rewardsByDay.ContainsKey(dto.day))
            {
                throw new FormatException($"{dto.day}일차가 두 번 나옵니다.");
            }

            rewardsByDay.Add(dto.day, dto);
        }

        // 2. 일차가 1부터 빠짐없이 이어지는지 확인하며 일차 순서대로 보상을 만든다
        var rewards = new List<AttendanceReward>();
        int expectedDay = 1;
        foreach (KeyValuePair<int, AttendanceRewardDTO> pair in rewardsByDay)
        {
            if (pair.Key != expectedDay)
            {
                throw new FormatException($"출석 보상 JSON에 {expectedDay}일차가 없습니다.");
            }

            // 알 수 없는 재화 이름은 DTO가 Count로 돌려주므로 테이블 검증에서 걸러진다
            rewards.Add(new AttendanceReward(pair.Value.CurrencyType, pair.Value.Amount));
            expectedDay++;
        }

        // 3. 줄 수와 보상 값 검증은 테이블에 맡긴다
        return new AttendanceRewardTable(rewards);
    }
}
