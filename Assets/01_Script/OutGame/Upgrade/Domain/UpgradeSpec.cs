using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [Tooltip("설명 문장 형식. 예: 클릭 파워 +{0}")]
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType;
    [Min(0)]
    [SerializeField] private double _baseCost;
    [Tooltip("레벨이 오를 때마다 비용에 곱하는 값. 예: 1.15")]
    [Min(0)]
    [SerializeField] private double _costGrowthRate;
    [Min(0)]
    [SerializeField] private double _effectPerLevel;
    [Min(1)]
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;
    public string Name => _name;
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;
}
