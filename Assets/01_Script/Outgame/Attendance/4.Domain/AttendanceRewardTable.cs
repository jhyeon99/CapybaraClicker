using System;
using System.Collections.Generic;

// 서버가 내려 준 7칸 출석 보상 표. 코드는 읽기만 한다.
public class AttendanceRewardTable
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    private readonly IReadOnlyList<AttendanceReward> _rewards;

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public AttendanceRewardTable(IReadOnlyList<AttendanceReward> rewards)
    {
        // 줄 목록이 없으면 표를 만들 수 없다.
        _rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
    }

    public Currency GetReward(int day)
    {
        // 1~7 밖의 날은 읽을 수 없다.
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, "일차는 1~7이어야 합니다.");
        }

        // 그 날의 줄을 찾아 재화 값으로 바꿔 돌려준다.
        foreach (AttendanceReward reward in _rewards)
        {
            if (reward.Day == day)
            {
                return new Currency(reward.Type, reward.Amount);
            }
        }

        throw new InvalidOperationException($"{day}일차 보상이 표에 없습니다.");
    }

    // 표의 틀린 점을 모두 모아 돌려준다. 빈 목록이면 통과다.
    public static IReadOnlyList<string> Validate(AttendanceRewardTable table)
    {
        List<string> errors = new List<string>();

        // 표가 없으면 그 한 줄만 돌려준다.
        if (table == null)
        {
            errors.Add("출석 보상 표가 없습니다.");
            return errors;
        }

        // 줄 수가 7이어야 한다.
        if (table._rewards.Count != DayCount)
        {
            errors.Add($"출석 보상은 {DayCount}줄이어야 합니다. 지금은 {table._rewards.Count}줄입니다.");
        }

        // 줄마다 일차, 재화 종류, 금액을 검사한다.
        HashSet<int> days = new HashSet<int>();
        foreach (AttendanceReward reward in table._rewards)
        {
            if (reward.Day < 1 || reward.Day > DayCount)
            {
                errors.Add($"{reward.Day}일차는 1~{DayCount} 밖입니다.");
            }
            else if (!days.Add(reward.Day))
            {
                errors.Add($"{reward.Day}일차가 두 번 이상 적혀 있습니다.");
            }

            if (reward.Type < 0 || reward.Type >= CurrencyType.Count)
            {
                errors.Add($"{reward.Day}일차의 재화 종류가 Gold나 Gem이 아닙니다.");
            }

            if (double.IsNaN(reward.Amount) || double.IsInfinity(reward.Amount) || reward.Amount <= 0)
            {
                errors.Add($"{reward.Day}일차의 금액은 0보다 큰 유한한 수여야 합니다.");
            }
        }

        return errors;
    }
}
