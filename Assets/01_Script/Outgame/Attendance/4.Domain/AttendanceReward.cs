// 출석 보상 한 줄. 몇 일차 칸에 어떤 재화를 얼마나 주는지 담는, 만든 뒤에는 바뀌지 않는 값이다.
public class AttendanceReward
{
    public int Day { get; }

    public CurrencyType Type { get; }

    public double Amount { get; }

    public AttendanceReward(int day, CurrencyType type, double amount)
    {
        // 서버가 준 값을 그대로 담는다. 틀린 값은 표의 Validate가 모아서 알린다.
        Day = day;
        Type = type;
        Amount = amount;
    }
}
