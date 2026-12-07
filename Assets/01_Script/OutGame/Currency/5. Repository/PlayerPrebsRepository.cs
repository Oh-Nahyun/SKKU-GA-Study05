using System;
using System.Globalization;
using UnityEngine;

// 재화 잔액을 계정의 이메일을 붙인 키로 PlayerPrefs에 저장하고 불러오는 저장소.
public class PlayerPrebsRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    // 키 앞에 붙여 계정마다 따로 저장하게 하는 이메일.
    private readonly string _email;

    public PlayerPrebsRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 재화인지 알 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않는 문자열로 바꿔 저장한다
        string value = balance.Amount.ToString("R", CultureInfo.InvariantCulture);
        PlayerPrefs.SetString(GetKey(balance.Type), value);
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0을 돌려준다
        string value = PlayerPrefs.GetString(GetKey(type), string.Empty);
        if (string.IsNullOrEmpty(value))
        {
            return new Currency(type, 0);
        }

        // 문자열을 double로 되돌리고, 재화로 쓸 수 없는 값이면 0을 돌려준다
        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && !double.IsNaN(amount) && !double.IsInfinity(amount) && amount >= 0)
        {
            return new Currency(type, amount);
        }

        return new Currency(type, 0);
    }

    private string GetKey(CurrencyType type)
    {
        // 이메일과 재화 종류로 계정·종류마다 다른 키를 만든다. 예: a@b.com_Currency_Gold
        return $"{_email}_{KeyPrefix}{type}";
    }
}
