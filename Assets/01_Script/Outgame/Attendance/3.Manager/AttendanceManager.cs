using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 진행과 보상 표를 들고 수령 기록을 맡는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // Supabase에서 보상표를 받지 못했을 때(게임 씬을 바로 플레이) 대신 쓰는 보상 CSV.
    [SerializeField] private TextAsset _rewardCsv;

    private Attendance _attendance;
    private AttendanceRewardTable _rewardTable;
    private IAttendanceRepository _repository;
    private IClock _clock;

    // 진행이 바뀔 때 호출되는 이벤트.
    public event Action OnAttendanceChanged;

    public bool CanClaim => _attendance.CanClaim(_clock.Now);

    public int? ClaimableDay => _attendance.GetClaimableDay(_clock.Now);

    public int CheckedCount => _attendance.GetCheckedCount(_clock.Now);

    protected override void OnAwake()
    {
        // 보상 표를 읽고 틀린 점이 있으면 모두 적어 예외로 알린다.
        _rewardTable = LoadRewardTable();

        // 시계와 처음 상태를 준비한다.
        _clock = new SystemClock();
        _attendance = new Attendance();

        // 로그인한 계정이 없으면 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 계정의 저장소에서 진행을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(account.Email);
        _attendance = _repository.Load();
    }

    public Currency GetReward(int day)
    {
        // 해당 일차의 보상을 표에서 읽는다.
        return _rewardTable.GetReward(day);
    }

    public bool TryClaim()
    {
        // 받을 수 없으면 끝낸다.
        if (!_attendance.Claim(_clock.Now))
        {
            return false;
        }

        // 기록을 먼저 저장한다. 저장소가 없으면 건너뛴다.
        _repository?.Save(_attendance);

        // 바뀐 것을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke();
        return true;
    }

    private AttendanceRewardTable LoadRewardTable()
    {
        // 로그인할 때 Supabase에서 받은 표가 있으면 그것을 쓴다(받을 때 이미 검사했다).
        if (SupabaseGameTables.AttendanceRewards != null)
        {
            return SupabaseGameTables.AttendanceRewards;
        }

        // CSV가 연결되지 않았으면 표를 만들 수 없다.
        if (_rewardCsv == null)
        {
            throw new InvalidOperationException("출석 보상 CSV가 연결되지 않았습니다.");
        }

        // CSV를 읽고 틀린 점을 모아 한 번에 예외로 던진다.
        AttendanceRewardTable table = AttendanceRewardCsvParser.Parse(_rewardCsv.text);
        var errors = AttendanceRewardTable.Validate(table);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("출석 보상 표가 올바르지 않습니다: " + string.Join(" / ", errors));
        }

        return table;
    }
}
