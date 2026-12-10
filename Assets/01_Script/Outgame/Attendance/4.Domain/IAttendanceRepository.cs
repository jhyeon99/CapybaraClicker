// 출석 진행을 불러오고 저장하는 약속. 어디에 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // 저장된 진행을 불러온다. 없거나 깨졌으면 처음 상태를 돌려준다.
    Attendance Load();

    // 진행을 통째로 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
