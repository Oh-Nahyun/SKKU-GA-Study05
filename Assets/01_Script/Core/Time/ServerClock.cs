using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerClock
{
    // 서버로부터 읽어온 시간
    private static DateTime _serverTime;
    public static DateTime Now => _serverTime.AddSeconds(Time.realtimeSinceStartupAsDouble - _receivedAt);

    // 서버로부터 언제 시간을 읽어왔는지...
    private static double _receivedAt;

    public static async UniTask SyncAsync()
    {
        ServerResponse res = await ServerApi.GetAsync("/time");
        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(res.Body);

        _receivedAt = Time.realtimeSinceStartupAsDouble; // 게임을 실행하고 나서 몇 초가 지났는지를 반환
        _serverTime = DateTime.Parse(serverTime.now);
    }
}
