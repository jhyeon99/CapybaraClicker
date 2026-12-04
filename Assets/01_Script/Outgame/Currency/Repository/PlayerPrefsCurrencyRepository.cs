using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 읽는 일반 클래스.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public Currency Load(CurrencyType type)
    {
        // 재화 종류의 키를 만든다.
        string key = GetKey(type);

        // 저장된 값이 없으면 그 종류의 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return new Currency(type, 0);
        }

        // 문자열을 숫자로 읽고, 읽히지 않거나 Currency로 만들 수 없는 값(음수·NaN·무한대)이면 0을 돌려준다.
        string saved = PlayerPrefs.GetString(key, string.Empty);
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            || double.IsNaN(amount)
            || double.IsInfinity(amount)
            || amount < 0)
        {
            return new Currency(type, 0);
        }

        // 읽은 금액으로 재화를 만든다.
        return new Currency(type, amount);
    }

    public void Save(Currency currency)
    {
        // 재화 종류의 키를 만든다.
        string key = GetKey(currency.Type);

        // double을 손실 없이 되읽을 수 있게 문화권과 무관한 문자열("R")로 바꿔 저장한다.
        PlayerPrefs.SetString(key, currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 재화 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(CurrencyType type)
    {
        return KeyPrefix + type;
    }
}
