using System.Collections.Generic;

// 서버와 주고받을 플레이어(유저) 데이터.
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
}
