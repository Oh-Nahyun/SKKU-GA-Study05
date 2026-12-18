using System;
using System.Collections.Generic;

// 서버가 주는 업그레이드 스펙 한 줄 (JsonUtility가 서버 JSON 키와 맞추도록 소문자 public 필드를 쓴다)
[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;

    // 업그레이드 종류. 알 수 없는 이름이면 null을 돌려준다
    public UpgradeType? UpgradeType
    {
        get
        {
            // 서버가 준 이름이 정의된 업그레이드 종류일 때만 쓴다
            if (Enum.TryParse(type, out UpgradeType parsed) && Enum.IsDefined(typeof(UpgradeType), parsed))
            {
                return parsed;
            }

            // 알 수 없는 이름은 null로 돌려준다
            return null;
        }
    }

    // 비용 재화 종류. 알 수 없는 이름이면 Count를 돌려준다
    public CurrencyType CostCurrencyType
    {
        get
        {
            // 서버가 준 이름이 정의된 재화 종류일 때만 쓴다
            if (Enum.TryParse(cost_currency_type, out CurrencyType parsed) && Enum.IsDefined(typeof(CurrencyType), parsed))
            {
                return parsed;
            }

            // 알 수 없는 이름은 Count로 돌려준다
            return CurrencyType.Count;
        }
    }
}

// 서버가 주는 업그레이드 스펙표 JSON ({"specs":[...]}) 전체
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> specs;
}
