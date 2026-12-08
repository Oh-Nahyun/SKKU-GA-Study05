using System;
using UnityEngine;

// 피버 기획 값으로 피버를 만들어 들고, 수동 클릭 충전을 받아 피버 상태가 바뀌면 알리는 피버 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _feverSpec;
    private Fever _fever;

    public bool IsActive => throw new NotImplementedException();
    public float GaugeRatio => throw new NotImplementedException();
    public int GaugePercent => throw new NotImplementedException();
    public double DamageMultiplier => throw new NotImplementedException();
    public event Action OnFeverChanged;

    protected override void Awake()
    {
        throw new NotImplementedException();
    }

    public void Charge()
    {
        throw new NotImplementedException();
    }

    private void Update()
    {
        throw new NotImplementedException();
    }
}
