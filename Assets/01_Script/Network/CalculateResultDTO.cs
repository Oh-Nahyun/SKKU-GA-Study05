using System;

// 계산 서버가 주는 결과 JSON ({"result":8}) (JsonUtility가 서버 JSON 키와 맞추도록 소문자 public 필드를 쓴다)
[Serializable]
public class CalculateResultDTO
{
    public double result;
}
