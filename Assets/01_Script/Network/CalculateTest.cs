using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class CalculateTest : MonoBehaviour
{
    [Header("특정 데이터가 있는 주소")]
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate/";
    [SerializeField] private string _operation = "add"; // add, sub, mul, div
    [SerializeField] private int _number1 = 30;
    [SerializeField] private int _number2 = 50;

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        // HTTP(HyperTextTransferProtocol : 링크가 있는 문자열 전송 약속) 웹 서버는 요청(Request)를 보내면 응답(Response)를 주는 약속을 가지고 있다.

        // 매개변수 파라미터
        string finalUrl = $"{_url}/{_operation}?number1={_number1}&number2={_number2}";

        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(_url);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다 : {request.result}, {request.error}");
            yield break;
        }

        // 3. 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);

        // HTTP 요청에 대한 응답 코드 확인
        // 성공: 200번대
        // 나의 실패: 400번대
        // 너의 실패: 500번대
        Debug.Log(request.responseCode);
    }
}
