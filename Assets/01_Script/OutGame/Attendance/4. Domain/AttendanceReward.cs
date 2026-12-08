using System;
using UnityEngine;

// 출석 칸 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [Min(0)]
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => throw new NotImplementedException();
    public double Amount => throw new NotImplementedException();

    public Currency ToCurrency()
    {
        throw new NotImplementedException();
    }
}
