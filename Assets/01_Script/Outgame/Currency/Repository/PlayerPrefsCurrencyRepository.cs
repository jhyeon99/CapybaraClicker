using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 읽는 일반 클래스.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public double Load(CurrencyType type)
    {
        // 재화 종류의 키를 만든다.
        string key = GetKey(type);

        // 저장된 값이 없으면 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return 0;
        }

        // 문자열을 숫자로 읽고, 읽히지 않거나 유한한 수가 아니면 0을 돌려준다.
        string saved = PlayerPrefs.GetString(key, string.Empty);
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance)
            || double.IsNaN(balance)
            || double.IsInfinity(balance))
        {
            return 0;
        }

        return balance;
    }

    public void Save(CurrencyType type, double balance)
    {
        // 재화 종류의 키를 만든다.
        string key = GetKey(type);

        // double을 손실 없이 되읽을 수 있게 문화권과 무관한 문자열("R")로 바꿔 저장한다.
        PlayerPrefs.SetString(key, balance.ToString("R", CultureInfo.InvariantCulture));

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 재화 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(CurrencyType type)
    {
        return KeyPrefix + type;
    }
}
