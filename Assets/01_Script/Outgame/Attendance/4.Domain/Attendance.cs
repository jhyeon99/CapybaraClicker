using System;

// 출석 진행(받은 칸 수와 마지막 수령일)을 들고 받을 수 있는지 판정하는 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 받은 칸 수는 0~6만 허용한다.
        if (claimedCount < 0 || claimedCount >= AttendanceRewardTable.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, "받은 칸 수는 0~6이어야 합니다.");
        }

        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 받은 적이 없거나 오늘이 마지막 수령일보다 뒤일 때만 받을 수 있다. 날짜만 비교한다.
        return LastClaimDate == null || today.Date > LastClaimDate.Value;
    }

    public int? GetClaimableDay(DateTime today)
    {
        // 받을 수 있으면 다음 칸 번호를 돌려준다.
        return CanClaim(today) ? ClaimedCount + 1 : (int?)null;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 7일차를 오늘 받아 칸 수가 0으로 돌아간 날은 7칸 모두 받은 상태로 보여 준다.
        if (ClaimedCount == 0 && LastClaimDate == today.Date)
        {
            return AttendanceRewardTable.DayCount;
        }

        return ClaimedCount;
    }

    public bool Claim(DateTime today)
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 칸 수를 올리고 7칸을 다 돌았으면 0으로 돌아간다.
        ClaimedCount = (ClaimedCount + 1) % AttendanceRewardTable.DayCount;

        // 마지막 수령일을 오늘로 기록한다.
        LastClaimDate = today.Date;
        return true;
    }
}
