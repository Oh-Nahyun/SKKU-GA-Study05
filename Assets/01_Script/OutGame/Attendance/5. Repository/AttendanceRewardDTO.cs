using System;
using System.Collections.Generic;

// 서버가 주는 출석 보상 한 줄 (JsonUtility가 서버 JSON 키와 맞추도록 소문자 public 필드를 쓴다)
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public double amount;

    // 보상 재화 종류. 알 수 없는 이름이면 Count를 돌려준다
    public CurrencyType CurrencyType
    {
        get
        {
            // 서버가 준 이름이 정의된 재화 종류일 때만 쓴다
            if (Enum.TryParse(type, out CurrencyType parsed) && Enum.IsDefined(typeof(CurrencyType), parsed))
            {
                return parsed;
            }

            // 알 수 없는 이름은 Count로 돌려준다
            return CurrencyType.Count;
        }
    }

    // 보상 금액
    public double Amount => amount;
}

// 서버가 주는 출석 보상표 JSON ({"rewards":[...]}) 전체
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
