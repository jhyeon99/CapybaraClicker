using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 계정 이메일별 키 하나에 PlayerData를 JSON으로 저장하고 읽는 저장소.
public class PlayerPrefsPlayerDataStore : IPlayerDataStore
{
    private const string KeyPrefix = "PlayerData_";
    private static readonly int UpgradeCount = Enum.GetValues(typeof(UpgradeType)).Length;

    // JsonUtility는 Dictionary를 못 쓰므로 enum 순서대로 배열에 담는다.
    [Serializable]
    private class SaveData
    {
        public double[] currencies = new double[0];
        public int[] upgrades = new int[0];
    }

    public UniTask<PlayerData> LoadAsync(string email)
    {
        PlayerData data = new PlayerData();

        // 저장된 것이 없으면 빈 데이터다.
        string json = PlayerPrefs.GetString(KeyPrefix + email, string.Empty);
        if (json.Length == 0)
        {
            return UniTask.FromResult(data);
        }

        // 깨진 JSON이면 여기서 예외가 난다.
        SaveData save = JsonUtility.FromJson<SaveData>(json);

        for (int i = 0; i < (int)CurrencyType.Count && i < save.currencies.Length; i++)
        {
            // Currency로 만들 수 없는 값이면 데이터가 깨진 것이다.
            double amount = save.currencies[i];
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
            {
                throw new FormatException($"저장된 재화 값이 잘못되었습니다: {(CurrencyType)i} = {amount}");
            }

            data.currencies[(CurrencyType)i] = amount;
        }

        for (int i = 0; i < UpgradeCount && i < save.upgrades.Length; i++)
        {
            data.upgrades[(UpgradeType)i] = save.upgrades[i];
        }

        return UniTask.FromResult(data);
    }

    public void Save(string email, PlayerData data)
    {
        SaveData save = new SaveData
        {
            currencies = new double[(int)CurrencyType.Count],
            upgrades = new int[UpgradeCount],
        };

        foreach (var pair in data.currencies)
        {
            save.currencies[(int)pair.Key] = pair.Value;
        }

        foreach (var pair in data.upgrades)
        {
            save.upgrades[(int)pair.Key] = pair.Value;
        }

        PlayerPrefs.SetString(KeyPrefix + email, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }
}
