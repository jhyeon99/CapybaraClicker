using System;

// 출석 진행을 읽기만 하는 약속. 바꾸는 메서드는 없다.
public interface IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수(0~6)
    int ClaimedCount { get; }

    // 마지막으로 받은 날. 받은 적이 없으면 null
    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7). 받을 수 없으면 null
    int? GetClaimableDay(DateTime today);

    // 받음으로 보여 줄 칸 수(0~7)
    int GetCheckedCount(DateTime today);
}
