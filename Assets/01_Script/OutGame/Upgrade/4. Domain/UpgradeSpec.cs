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

    // Inspector와 JsonUtility가 빈 값으로 만들 때 쓴다.
    public UpgradeSpec()
    {
    }

    // 서버에서 받은 값처럼 코드에서 기획 값을 채워 만들 때 쓴다.
    public UpgradeSpec(UpgradeType type, string name, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        // 받은 값을 그대로 담는다. 값이 맞는지는 Upgrade를 만들 때 검사한다.
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    public UpgradeType Type => _type;
    public string Name => _name;
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;
}
