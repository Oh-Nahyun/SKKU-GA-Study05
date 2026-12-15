using UnityEngine;
using UnityEngine.Networking;

// 서버의 출석 보상표 JSON을 DTO로 받아 Console에 찍어 보는 테스트
public class RewardTableTest : MonoBehaviour
{
    /*
    [Header("출석 보상표 주소")]
    [SerializeField] private string _url = "http://localhost:8000/tables/attendance_reward";

    private async void Start()
    {
        // 1. 서버에 보상표를 요청하고 응답을 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        await request.SendWebRequest();

        // 2. 요청이 실패하면 이유를 남기고 멈춘다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"출석 보상표를 받지 못했습니다 : {request.responseCode}, {request.error}");
            return;
        }

        // 3. 받은 JSON 원문을 찍는다.
        string jsonText = request.downloadHandler.text;
        Debug.Log(jsonText);

        // 4. JSON을 DTO로 바꾸고, 보상 목록이 없으면 멈춘다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        if (table == null || table.rewards == null)
        {
            Debug.LogWarning("출석 보상표 응답에 rewards가 없습니다.");
            return;
        }

        // 5. 줄마다 일차, 재화 종류, 금액을 찍는다.
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("----------------------------");
            Debug.Log($"{reward.day}일차 {reward.CurrencyType}: {reward.Amount}");
        }
    }
    */

    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");
        if (response.IsSuccess)
        {
            Debug.Log("성공!");
        }
        else
        {
            Debug.Log("실패!");
        }

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);

        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("----------------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
