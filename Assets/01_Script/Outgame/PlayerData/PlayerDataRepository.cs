using System.Collections.Generic;

// 재화와 업그레이드 레벨을 한 PlayerData에 모아 저장하고 불러오는 통합 저장소.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private readonly PlayerData _data = new PlayerData();

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        _data.currencies[currency.Type] = currency.Amount;
    }

    public int LoadLevel(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        _data.upgrades[type] = level;
    }
}
