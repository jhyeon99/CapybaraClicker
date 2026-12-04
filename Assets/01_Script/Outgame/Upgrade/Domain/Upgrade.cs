using System;

// UpgradeSpec 하나와 지금 레벨을 들고 있는 업그레이드 엔티티. 종류(Type)로 서로를 구별한다.
public class Upgrade : IReadOnlyUpgrade
{
    private readonly UpgradeSpec _spec;

    public UpgradeType Type => _spec.Type;

    public UpgradeSpec Spec => _spec;

    public int Level { get; private set; }

    public bool IsMaxLevel => Level >= _spec.MaxLevel;

    // 지금 레벨에서 다음 레벨로 올리는 데 드는 비용: 기본 비용 × 비용 증가율^레벨.
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, Level));

    // 지금 레벨의 효과: 레벨당 효과 × 레벨.
    public double Effect => _spec.EffectPerLevel * Level;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 비어 있으면 만들 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 기획 값이 비어 있습니다.");
        }

        // 기획 값과 레벨이 말이 되는지 확인한다.
        Validate(spec, level);

        // 기획 값과 레벨을 넣는다.
        _spec = spec;
        Level = level;
    }

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다.
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올린다.
        Level++;
        return true;
    }

    private static void Validate(UpgradeSpec spec, int level)
    {
        // 정의되지 않은 업그레이드 종류는 쓸 수 없다.
        if (!Enum.IsDefined(typeof(UpgradeType), spec.Type))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.Type, "정의되지 않은 업그레이드 종류입니다.");
        }

        // 정의되지 않은 비용 재화 종류는 쓸 수 없다.
        if (spec.CostCurrencyType < 0 || spec.CostCurrencyType >= CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostCurrencyType, $"{spec.Type}: 비용 재화 종류가 정의되지 않았습니다.");
        }

        // 기본 비용은 0보다 큰 유한한 수여야 한다.
        if (double.IsNaN(spec.BaseCost) || double.IsInfinity(spec.BaseCost) || spec.BaseCost <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.BaseCost, $"{spec.Type}: 기본 비용(BaseCost)은 0보다 큰 유한한 수여야 합니다.");
        }

        // 비용 증가율은 1보다 큰 유한한 수여야 한다.
        if (double.IsNaN(spec.CostGrowthRate) || double.IsInfinity(spec.CostGrowthRate) || spec.CostGrowthRate <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostGrowthRate, $"{spec.Type}: 비용 증가율(CostGrowthRate)은 1보다 큰 유한한 수여야 합니다.");
        }

        // 레벨당 효과는 0보다 큰 유한한 수여야 한다.
        if (double.IsNaN(spec.EffectPerLevel) || double.IsInfinity(spec.EffectPerLevel) || spec.EffectPerLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.EffectPerLevel, $"{spec.Type}: 레벨당 효과(EffectPerLevel)는 0보다 큰 유한한 수여야 합니다.");
        }

        // 최대 레벨은 0보다 커야 한다.
        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.MaxLevel, $"{spec.Type}: 최대 레벨(MaxLevel)은 0보다 커야 합니다.");
        }

        // 레벨은 0부터 최대 레벨까지여야 한다.
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{spec.Type}: 레벨은 0부터 최대 레벨({spec.MaxLevel})까지여야 합니다.");
        }
    }
}
