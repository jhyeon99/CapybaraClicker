using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _displayName;
    [SerializeField] private string _descriptionFormat = "{0}";
    [SerializeField] private CurrencyType _costCurrencyType = CurrencyType.Gold;
    [SerializeField] private double _baseCost = 10;
    [SerializeField] private double _costGrowthRate = 1.15;
    [SerializeField] private double _effectPerLevel = 1;
    [SerializeField] private int _maxLevel = 100;

    // Inspector에서 만들 때 쓴다.
    public UpgradeSpec()
    {
    }

    // 서버에서 받은 값으로 만들 때 쓴다.
    public UpgradeSpec(UpgradeType type, string displayName, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        _type = type;
        _displayName = displayName;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    public UpgradeType Type => _type;

    public string DisplayName => _displayName;

    // 효과 수치를 {0}에 넣어 쓰는 설명 형식.
    public string DescriptionFormat => _descriptionFormat;

    public CurrencyType CostCurrencyType => _costCurrencyType;

    public double BaseCost => _baseCost;

    public double CostGrowthRate => _costGrowthRate;

    public double EffectPerLevel => _effectPerLevel;

    public int MaxLevel => _maxLevel;
}
