using System;
using NUnit.Framework;

// Currency 값 객체가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 준비: 음수 금액을 정한다.
        double amount = -1;

        // 실행·확인: 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, amount));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 20);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 합쳐지고 종류는 그대로여야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 50)));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 20);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 줄어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 10)));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 뺄 금액이 더 큰 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 10);
        Currency right = new Currency(CurrencyType.Gold, 30);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 0이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(0));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 종류가 다른 재화 둘을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 10);
        Currency gem = new Currency(CurrencyType.Gem, 10);

        // 실행·확인: 더하면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => { Currency _ = gold + gem; });
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화 둘을 만든다.
        Currency first = new Currency(CurrencyType.Gem, 5);
        Currency second = new Currency(CurrencyType.Gem, 5);

        // 확인: 같은 값이어야 한다.
        Assert.That(first, Is.EqualTo(second));
    }

    [Test]
    public void 금액이_다르면_다른_값이다()
    {
        // 준비: 종류는 같고 금액이 다른 재화 둘을 만든다.
        Currency first = new Currency(CurrencyType.Gold, 5);
        Currency second = new Currency(CurrencyType.Gold, 6);

        // 확인: 다른 값이어야 한다.
        Assert.That(first, Is.Not.EqualTo(second));
    }

    [Test]
    public void 금액이_같아도_종류가_다르면_다른_값이다()
    {
        // 준비: 금액은 같고 종류가 다른 재화 둘을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 5);
        Currency gem = new Currency(CurrencyType.Gem, 5);

        // 확인: 다른 값이어야 한다.
        Assert.That(gold, Is.Not.EqualTo(gem));
    }
}
