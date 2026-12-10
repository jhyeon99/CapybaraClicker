using System;
using System.Collections.Generic;
using NUnit.Framework;

// 서버 CSV로 만든 출석 보상 표를 읽고 검사하는 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string ValidCsv =
        "Day,Type,Amount\n1,Gem,10\n2,Gem,20\n3,Gold,1000000\n4,Gem,50\n5,Gem,100\n6,Gem,500\n7,Gem,1000\n";

    [Test]
    public void CSV의_1_3_7일차_보상을_읽는다()
    {
        // 준비: 정상 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(ValidCsv);

        // 확인: 1·3·7일차가 CSV 값과 같아야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void 줄_순서가_섞여도_일차로_보상을_찾는다()
    {
        // 준비: 7일차가 맨 앞에 있는 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day,Type,Amount\n7,Gem,1000\n1,Gem,10\n2,Gem,20\n3,Gold,5\n4,Gem,50\n5,Gem,100\n6,Gem,500\n");

        // 확인: 일차 기준으로 읽혀야 한다.
        Assert.That(table.GetReward(7).Amount, Is.EqualTo(1000));
        Assert.That(table.GetReward(1).Amount, Is.EqualTo(10));
    }

    [Test]
    public void 칸_앞뒤_공백과_빈_줄은_무시한다()
    {
        // 준비: 공백이 섞이고 끝에 빈 줄이 있는 CSV를 읽는다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day, Type, Amount\r\n1, Gem , 10\r\n2,Gem,20\r\n3,Gold,30\r\n4,Gem,40\r\n5,Gem,50\r\n6,Gem,60\r\n7,Gem,70\r\n\r\n");

        // 확인: 값이 그대로 읽혀야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 정상_CSV는_검사에서_틀린_점이_없다()
    {
        // 준비와 실행: 정상 CSV로 만든 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(AttendanceRewardCsvParser.Parse(ValidCsv));

        // 확인: 틀린 점이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void 줄이_6개이면_줄_수가_7이어야_한다는_이유가_나온다()
    {
        // 준비: 6줄짜리 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day,Type,Amount\n1,Gem,10\n2,Gem,20\n3,Gold,30\n4,Gem,40\n5,Gem,50\n6,Gem,60\n");

        // 확인: 줄 수 이유가 들어 있어야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contain("7줄"));
    }

    [Test]
    public void 금액이_0이하이면_그_칸_번호가_든_이유가_나온다()
    {
        // 준비: 4일차 금액이 0인 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day,Type,Amount\n1,Gem,10\n2,Gem,20\n3,Gold,30\n4,Gem,0\n5,Gem,50\n6,Gem,60\n7,Gem,70\n");

        // 확인: 4일차 이유가 들어 있어야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contain("4일차"));
    }

    [Test]
    public void 재화_종류가_Count이면_그_칸_번호가_든_이유가_나온다()
    {
        // 준비: 2일차 종류가 Count인 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day,Type,Amount\n1,Gem,10\n2,Count,20\n3,Gold,30\n4,Gem,40\n5,Gem,50\n6,Gem,60\n7,Gem,70\n");

        // 확인: 2일차 이유가 들어 있어야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contain("2일차"));
    }

    [Test]
    public void 같은_일차가_두_번_나오면_이유가_나온다()
    {
        // 준비: 3일차가 두 번 적힌 7줄 CSV로 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(
            "Day,Type,Amount\n1,Gem,10\n2,Gem,20\n3,Gold,30\n3,Gem,40\n5,Gem,50\n6,Gem,60\n7,Gem,70\n");

        // 확인: 3일차 중복 이유가 들어 있어야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contain("3일차"));
    }

    [Test]
    public void 표가_없으면_없다는_이유_한_줄이_나온다()
    {
        // 실행: null 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(null);

        // 확인: 이유가 한 줄이어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 일차가_1에서_7_밖이면_보상을_읽을_수_없다(int day)
    {
        // 준비: 정상 표를 만든다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(ValidCsv);

        // 확인: 1~7 밖의 날은 예외여야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(day));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("Day,Type,Amount\n1,Silver,10\n")]
    [TestCase("Day,Type,Amount\n1,Gem,열\n")]
    [TestCase("Day,Type\n1,Gem\n")]
    public void 읽을_수_없는_CSV는_FormatException이다(string csv)
    {
        // 확인: 비었거나 형식이 틀린 CSV는 FormatException이어야 한다.
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }
}
