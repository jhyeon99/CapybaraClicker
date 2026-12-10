using System;
using NUnit.Framework;

// Fever가 정해 둔 충전·발동·종료 규칙대로 동작하는지 확인하는 테스트.
public class FeverTests
{
    private static Fever Create()
    {
        return new Fever(maxGauge: 100, duration: 10, clickMultiplier: 2);
    }

    [Test]
    public void 처음에는_발동하지_않고_배율은_1이다()
    {
        Fever fever = Create();

        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ClickMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 충전하면_게이지가_오르지만_가득_차기_전에는_발동하지_않는다()
    {
        Fever fever = Create();

        fever.AddCharge(40);

        Assert.That(fever.Gauge, Is.EqualTo(40));
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.DisplayRatio, Is.EqualTo(0.4).Within(1e-9));
    }

    [Test]
    public void 게이지가_가득_차면_발동하고_클릭_배율이_2배가_된다()
    {
        Fever fever = Create();

        fever.AddCharge(100);

        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.ClickMultiplier, Is.EqualTo(2));
        Assert.That(fever.RemainingTime, Is.EqualTo(10));
    }

    [Test]
    public void 발동_중에는_충전되지_않는다()
    {
        Fever fever = Create();
        fever.AddCharge(100);
        fever.Tick(4);

        fever.AddCharge(50);
        fever.Tick(6);

        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.Gauge, Is.EqualTo(0));
    }

    [Test]
    public void 지속_시간이_지나면_끝나고_게이지가_0으로_돌아간다()
    {
        Fever fever = Create();
        fever.AddCharge(100);

        fever.Tick(9.9);
        Assert.That(fever.IsActive, Is.True);
        fever.Tick(0.2);

        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ClickMultiplier, Is.EqualTo(1));
        Assert.That(fever.Gauge, Is.EqualTo(0));
    }

    [Test]
    public void 발동_중_표시_비율은_남은_시간_비율이다()
    {
        Fever fever = Create();
        fever.AddCharge(100);

        fever.Tick(5);

        Assert.That(fever.DisplayRatio, Is.EqualTo(0.5).Within(1e-9));
    }

    [Test]
    public void 끝난_뒤에는_다시_충전해_발동할_수_있다()
    {
        Fever fever = Create();
        fever.AddCharge(100);
        fever.Tick(10);

        fever.AddCharge(100);

        Assert.That(fever.IsActive, Is.True);
    }

    [TestCase(0, 10, 2)]
    [TestCase(100, 0, 2)]
    [TestCase(100, 10, 0)]
    public void 값이_0_이하이면_만들_수_없다(double max, double duration, double multiplier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(max, duration, multiplier));
    }
}
