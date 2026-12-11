using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 두 숫자와 연산 종류를 서버에 보내 사칙연산 결과를 받아 오는 계산 요청 테스트
public class CalculateTest : MonoBehaviour
{
    [Header("계산 서버 주소")]
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

    public async Task<string> CalculateAsync(OperationType operation, int number1, int number2)
    {
        // 1. 0으로 나누면 서버가 오류를 내므로 요청하지 않고 막는다.
        if (operation == OperationType.Div && number2 == 0)
        {
            throw new DivideByZeroException("0으로 나눌 수 없습니다");
        }

        // 2. 연산 이름과 두 숫자를 쿼리 파라미터로 붙여 주소를 만든다.
        string finalUrl = $"{_url.TrimEnd('/')}/{operation.ToString().ToLowerInvariant()}?number1={number1}&number2={number2}";

        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 3. 요청을 보내고 응답을 비동기로 기다린다.
        await request.SendWebRequest();

        // 4. 요청이 실패하면 응답 코드를 담아 예외를 던진다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산 결과를 받지 못했습니다 : {request.responseCode}, {request.error}");
            throw new InvalidOperationException($"요청 실패 ({request.responseCode})");
        }

        // 5. {"result":8} 형태의 응답에서 괄호와 따옴표를 걷어 내고 콜론 뒤의 값만 돌려준다.
        string body = request.downloadHandler.text.Trim('{', '}', '[', ']', '"', ' ');
        int colonIndex = body.IndexOf(':');
        return colonIndex >= 0 ? body.Substring(colonIndex + 1).Trim() : body;
    }
}
