using System;
using NUnit.Framework;

// Attendance 엔티티가 정해 둔 출석 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 10, 14, 30, 0);

    [Test]
    public void 받은_적이_없으면_1일차를_받을_수_있다()
    {
        Attendance attendance = new Attendance();

        Assert.That(attendance.CanClaim(Today), Is.True);
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 오늘_이미_받았으면_받을_수_없고_받을_칸이_없다()
    {
        Attendance attendance = new Attendance(3, Today.Date);

        Assert.That(attendance.CanClaim(Today), Is.False);
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 어제_받았으면_다음_칸을_받을_수_있다()
    {
        Attendance attendance = new Attendance(3, Today.Date.AddDays(-1));

        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(4));
    }

    [Test]
    public void 며칠_쉬어도_누적해서_다음_칸을_받는다()
    {
        Attendance attendance = new Attendance(3, Today.Date.AddDays(-7));

        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(4));
    }

    [Test]
    public void 시간이_달라도_날짜만_비교한다()
    {
        Attendance attendance = new Attendance(1, Today.Date);

        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 마지막_수령일이_미래이면_받을_수_없다()
    {
        Attendance attendance = new Attendance(1, Today.Date.AddDays(2));

        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [TestCase(-1)]
    [TestCase(7)]
    public void 받은_칸_수가_범위_밖이면_만들_수_없다(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(count));
    }

    [Test]
    public void 받으면_칸_수가_오르고_오늘이_기록된다()
    {
        Attendance attendance = new Attendance();

        bool claimed = attendance.Claim(Today);

        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today.Date));
        Assert.That(attendance.Claim(Today), Is.False);
    }

    [Test]
    public void 마지막_칸을_받으면_0으로_돌아가고_그날은_모든_칸이_받음이다()
    {
        Attendance attendance = new Attendance(6, Today.Date.AddDays(-1));

        attendance.Claim(Today);

        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(7));
        Assert.That(attendance.GetClaimableDay(Today.AddDays(1)), Is.EqualTo(1));
        Assert.That(attendance.GetCheckedCount(Today.AddDays(1)), Is.EqualTo(0));
    }
}
