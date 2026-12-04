using System;

// 재화 종류와 금액을 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 값 객체.
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    public CurrencyType Type { get; }

    public double Amount { get; }

    public bool IsZero => Amount == 0;

    public Currency(CurrencyType type, double amount)
    {
        // Count나 정의되지 않은 종류는 재화로 쓸 수 없다.
        if (type < 0 || type >= CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "정의되지 않은 재화 종류입니다.");
        }

        // NaN과 무한대는 금액으로 쓸 수 없다.
        if (double.IsNaN(amount) || double.IsInfinity(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 유한한 숫자여야 합니다.");
        }

        // 음수 금액은 만들 수 없다.
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 0 이상이어야 합니다.");
        }

        // -0을 0으로 맞춰 같은 값이 같은 해시를 갖게 한다.
        Type = type;
        Amount = amount == 0 ? 0 : amount;
    }

    public static Currency operator +(Currency left, Currency right)
    {
        // 같은 종류인지 확인하고 금액을 더한다.
        EnsureSameType(left, right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        // 같은 종류인지 확인한다.
        EnsureSameType(left, right);

        // 결과가 음수가 되면 0에서 멈춘다.
        return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        // 금액에 배율을 곱한다. 잘못된 결과는 생성자가 막는다.
        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    public static Currency operator *(double multiplier, Currency currency)
    {
        // 순서만 바꿔 같은 곱셈을 한다.
        return currency * multiplier;
    }

    public static bool operator ==(Currency left, Currency right)
    {
        // 종류와 금액이 모두 같은지 본다.
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        // 같지 않은지 본다.
        return !left.Equals(right);
    }

    public static bool operator <(Currency left, Currency right)
    {
        // 같은 종류끼리 금액을 비교한다.
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Currency left, Currency right)
    {
        // 같은 종류끼리 금액을 비교한다.
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        // 같은 종류끼리 금액을 비교한다.
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        // 같은 종류끼리 금액을 비교한다.
        return left.CompareTo(right) >= 0;
    }

    public int CompareTo(Currency other)
    {
        // 같은 종류인지 확인하고 금액을 비교한다.
        EnsureSameType(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public bool Equals(Currency other)
    {
        // 종류와 금액이 모두 같아야 같은 값이다.
        return Type == other.Type && Amount == other.Amount;
    }

    public override bool Equals(object obj)
    {
        // Currency일 때만 값으로 비교한다.
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        // 종류와 금액을 함께 섞는다.
        return HashCode.Combine(Type, Amount);
    }

    public string ToFormattedString()
    {
        // 큰 숫자 표기 규칙으로 금액을 적는다.
        return Amount.ToFormattedString();
    }

    public override string ToString()
    {
        // 글자 형식을 ToFormattedString 하나로 맞춘다.
        return ToFormattedString();
    }

    private static void EnsureSameType(Currency left, Currency right)
    {
        // 종류가 다르면 계산할 수 없다.
        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"다른 종류의 재화끼리는 계산할 수 없습니다: {left.Type}, {right.Type}");
        }
    }
}
