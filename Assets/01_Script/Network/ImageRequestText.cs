using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageRequestText : MonoBehaviour
{
    [Header("특정 데이터가 있는 주소")]
    [SerializeField] private string _url = "https://www.google.com/";

    [SerializeField] private RawImage _rawImage;

    // 이미지를 맞춰 넣을 RawImage의 처음 크기
    private Vector2 _fitArea;

    private void Start()
    {
        // 받은 이미지 크기와 상관없이 처음 영역 안에 맞추도록 크기를 기억한다
        _fitArea = _rawImage.rectTransform.sizeDelta;

        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP(HyperTextTransferProtocol : 링크가 있는 문자열 전송 약속) 웹 서버는 요청(Request)를 보내면 응답(Response)를 주는 약속을 가지고 있다.

        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"이미지를 받지 못했습니다 : {request.result}, {request.error}");
            yield break;
        }

        // 3. 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.texture = texture;

        // 이미지가 오기 전 검정 바탕으로 두었던 색을 흰색으로 돌려 이미지 원래 색이 보이게 한다
        _rawImage.color = Color.white;

        // 4. 이미지 비율을 지키면서 처음 영역 안에 꽉 차도록 크기를 맞춘다
        float scale = Mathf.Min(_fitArea.x / texture.width, _fitArea.y / texture.height);
        _rawImage.rectTransform.sizeDelta = new Vector2(texture.width * scale, texture.height * scale);
    }
}
