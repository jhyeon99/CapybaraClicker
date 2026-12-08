using System;
using NUnit.Framework;
using UnityEngine;

// Upgrade 엔티티가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class UpgradeTests
{
    private const double BaseCost = 10;
    private const double GrowthRate = 2;
    private const double EffectPerLevel = 3;
    private const int MaxLevel = 5;

    // 기획 값(UpgradeSpec)은 고치지 않고 JSON으로 직렬화 필드를 채워 만든다.
    private static UpgradeSpec CreateSpec()
    {
        string json = "{\"_type\":0,\"_costCurrencyType\":0,"
            + "\"_baseCost\":" + BaseCost + ",\"_costGrowthRate\":" + GrowthRate
            + ",\"_effectPerLevel\":" + EffectPerLevel + ",\"_maxLevel\":" + MaxLevel + "}";
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec());

        // 확인: 비용이 기본 비용이어야 한다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0의 업그레이드와 올리기 전 비용을 잡는다.
        Upgrade upgrade = new Upgrade(CreateSpec());
        double before = upgrade.Cost.Amount;

        // 실행: 레벨을 하나 올린다.
        upgrade.TryLevelUp();

        // 확인: 비용이 증가율만큼 곱해져야 한다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(before * GrowthRate));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배이다()
    {
        // 준비: 레벨 3의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 확인: 효과가 레벨당 효과 × 3이어야 한다.
        Assert.That(upgrade.Effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 최대_레벨이면_레벨업은_실패를_돌려준다()
    {
        // 준비: 최대 레벨의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        bool result = upgrade.TryLevelUp();

        // 확인: 실패(false)여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비: 음수 레벨을 정한다.
        UpgradeSpec spec = CreateSpec();

        // 실행·확인: 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비: 최대 레벨보다 큰 레벨을 정한다.
        UpgradeSpec spec = CreateSpec();

        // 실행·확인: 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, MaxLevel + 1));
    }
}
