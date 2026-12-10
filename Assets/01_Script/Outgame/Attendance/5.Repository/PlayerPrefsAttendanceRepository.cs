using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 출석 진행을 PlayerPrefs에 저장하는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public Attendance Load()
    {
        // 받은 칸 수를 읽고 0~6으로 자른다. 읽을 수 없으면 0이다.
        string countText = PlayerPrefs.GetString(_email + "_Attendance_ClaimedCount", string.Empty);
        int.TryParse(countText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count);
        count = Math.Clamp(count, 0, AttendanceRewardTable.DayCount - 1);

        // 마지막 수령일을 읽는다. 읽을 수 없으면 받은 적 없음이다.
        string dateText = PlayerPrefs.GetString(_email + "_Attendance_LastClaimDate", string.Empty);
        DateTime? date = DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime parsed) ? parsed : (DateTime?)null;

        return new Attendance(count, date);
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 받은 칸 수와 마지막 수령일을 같이 적고 디스크에 바로 기록한다.
        PlayerPrefs.SetString(_email + "_Attendance_ClaimedCount",
            attendance.ClaimedCount.ToString(CultureInfo.InvariantCulture));
        string dateText = attendance.LastClaimDate.HasValue
            ? attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;
        PlayerPrefs.SetString(_email + "_Attendance_LastClaimDate", dateText);
        PlayerPrefs.Save();
    }
}
