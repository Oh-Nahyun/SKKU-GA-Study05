using System;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스
public static class ServerApi
{
    // 서버의 주소
    private const string BaseUrl = "https://skku-ga-study06.onrender.com"; //"http://127.0.0.1:8000"

    // 유니태스크란 기존 C# 태스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 X
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    public async static UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. GET 요청을 보낸다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 3. 요청을 보낸다. (비동기 함수이기 때문에 기다려야 한다.)
            // (ToUniTask는 해도 되고 안해도 됨 (return 3 vs return(float 3))
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다. : {path}, {e.Message}");
            }
            // if (request.result != UnityWebRequest.Result.Success)
            // {
            //     Debug.LogError($"서버 요청에 실패했습니다. : {path}, {request.error}");
            // }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. POST 요청을 보낸다.
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 3. 요청을 보낸다. (비동기 함수이기 때문에 기다려야 한다.)
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다. : {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
