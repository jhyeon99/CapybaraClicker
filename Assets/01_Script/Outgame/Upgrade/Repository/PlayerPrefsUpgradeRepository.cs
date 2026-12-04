using System.Globalization;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 종류별 키로 저장하는 일반 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public int LoadLevel(UpgradeType type)
    {
        // 종류에 맞는 키로 저장된 글자를 읽는다.
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 정수로 읽히지 않거나 음수이면 기본값 0을 돌려준다.
        if (!int.TryParse(saved, NumberStyles.Integer, CultureInfo.InvariantCulture, out int level)
            || level < 0)
        {
            return 0;
        }

        // 읽은 레벨을 돌려준다.
        return level;
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 기기 언어와 상관없이 다시 같은 값으로 읽히는 글자로 바꾼다.
        string text = level.ToString(CultureInfo.InvariantCulture);

        // 종류에 맞는 키에 적고 디스크에 바로 기록한다.
        PlayerPrefs.SetString(GetKey(type), text);
        PlayerPrefs.Save();
    }

    // 업그레이드 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(UpgradeType type)
    {
        return KeyPrefix + type;
    }
}
