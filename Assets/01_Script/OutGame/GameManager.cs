using UnityEngine;

// 클릭 파워, 자동 파워, 골드와 젬을 보관하는 게임 매니저.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
}
