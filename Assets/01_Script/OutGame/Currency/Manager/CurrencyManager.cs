using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    public double Get(CurrencyType type) => _balances[(int)type];

    // 재화가 바뀌면 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
    public event Action OnCurrencyChanged;

    // 재화를 더한다.
    public void Add(CurrencyType type, double amount)
    {
        // 음수는 받지 않는다
        if (amount < 0)
        {
            return;
        }

        // 재화를 늘린다
        _balances[(int)type] += amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 재화가 충분하면 쓰고 true를 돌려준다.
    public bool TrySpend(CurrencyType type, double amount)
    {
        // 음수거나 젬이 모자라면 실패한다
        if (amount < 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        // 재화를 줄인다
        _balances[(int)type] -= amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
