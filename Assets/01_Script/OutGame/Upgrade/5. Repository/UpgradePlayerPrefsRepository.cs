using System;
using UnityEngine;

// 업그레이드 레벨을 계정의 이메일을 붙인 키로 PlayerPrefs에 저장하고 불러오는 저장소.
public class UpgradePlayerPrefsRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 키 앞에 붙여 계정마다 따로 저장하게 하는 이메일.
    private readonly string _email;

    public UpgradePlayerPrefsRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 레벨인지 알 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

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

    private string GetKey(UpgradeType type)
    {
        // 이메일과 업그레이드 종류로 계정·종류마다 다른 키를 만든다. 예: a@b.com_Upgrade_ClickFlat
        return $"{_email}_{KeyPrefix}{type}";
    }
}
