using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소.
public class UpgradePlayerPrefsRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 바뀌는 값인 레벨만 저장한다
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);
    }

    public int Load(UpgradeType type)
    {
        // 저장된 값이 없으면 레벨 0을 돌려준다
        return PlayerPrefs.GetInt(GetKey(type), 0);
    }

    private static string GetKey(UpgradeType type)
    {
        // 업그레이드 종류마다 다른 키를 만든다
        return KeyPrefix + type;
    }
}
