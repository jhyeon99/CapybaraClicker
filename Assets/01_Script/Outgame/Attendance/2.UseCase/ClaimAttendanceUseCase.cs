// 오늘의 출석 보상을 받는 일(기록 저장 + 재화 지급)을 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있을 때만 실행할 수 있다.
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다.
        if (!CanExecute())
        {
            return false;
        }

        // 지금 칸의 보상을 구한다.
        AttendanceManager manager = AttendanceManager.Instance;
        Currency reward = manager.GetReward(manager.ClaimableDay.Value);

        // 기록을 먼저 저장하고, 성공하면 재화를 지급한다.
        if (!manager.TryClaim())
        {
            return false;
        }

        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
