using System;
using UnityEngine;

// 출석 칸 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [Min(0)]
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;

    public Currency ToCurrency()
    {
        // 보상 금액은 0보다 커야 한다
        if (!(_amount > 0))
        {
            throw new ArgumentOutOfRangeException("amount", _amount, "출석 보상 금액은 0보다 커야 합니다.");
        }

        // 기획 값의 종류와 금액으로 재화를 만든다
        return new Currency(_currencyType, _amount);
    }
}
