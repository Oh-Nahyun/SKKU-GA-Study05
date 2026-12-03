using System;
using UnityEngine;

// 클릭 파워, 자동 파워, 골드와 젬을 보관하는 게임 매니저.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public double Gold => _gold;
    public double Gem => _gem;

    // 골드나 젬이 바뀌면 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
    public event Action OnCurrencyChanged;

    // 골드를 더한다.
    public void AddGold(double amount)
    {
        // 음수는 받지 않는다
        if (amount < 0)
        {
            return;
        }

        // 골드를 늘린다
        _gold += amount;

        Debug.Log($"Gold : {_gold}");

        // 골드가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 골드가 충분하면 쓰고 true를 돌려준다.
    public bool TrySpendGold(double amount)
    {
        // 음수거나 골드가 모자라면 실패한다
        if (amount < 0 || _gold < amount)
        {
            return false;
        }

        // 골드를 줄인다
        _gold -= amount;

        // 골드가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }

    // 젬을 더한다.
    public void AddGem(double amount)
    {
        // 음수는 받지 않는다
        if (amount < 0)
        {
            return;
        }

        // 젬을 늘린다
        _gem += amount;

        // 젬이 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 젬이 충분하면 쓰고 true를 돌려준다.
    public bool TrySpendGem(double amount)
    {
        // 음수거나 젬이 모자라면 실패한다
        if (amount < 0 || _gem < amount)
        {
            return false;
        }

        // 젬을 줄인다
        _gem -= amount;

        // 젬이 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
