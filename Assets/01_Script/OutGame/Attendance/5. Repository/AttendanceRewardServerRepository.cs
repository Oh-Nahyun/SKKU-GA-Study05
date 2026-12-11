using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에서 출석 보상 CSV를 받아 출석 보상 테이블로 불러오는 저장소.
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

        // 3. 받은 CSV를 출석 보상 테이블로 바꾼다
        return AttendanceRewardCsvParser.Parse(request.downloadHandler.text);
    }
}
