using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    private static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1,000 미만은 소수를 버리고 그대로 적는다.
        if (Math.Abs(value) < 1000)
        {
            return Math.Truncate(value).ToString("0", CultureInfo.InvariantCulture);
        }

        // 1,000 미만이 될 때까지 나누며 붙일 단위를 정한다.
        double scaled = Math.Abs(value);
        int unitIndex = -1;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 크기에 맞는 소수 자릿수로 반올림한다.
        double rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다.
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            rounded /= 1000;
            unitIndex++;
        }

        // 반올림한 값의 자릿수로 마침표 소수점을 써서 적고 단위를 붙인다.
        string sign = value < 0 ? "-" : string.Empty;
        string number = rounded.ToString("F" + GetDecimals(rounded), CultureInfo.InvariantCulture);
        return sign + number + Units[unitIndex];
    }

    private static int GetDecimals(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리다.
        if (scaled >= 100)
        {
            return 0;
        }

        return scaled >= 10 ? 1 : 2;
    }
}
