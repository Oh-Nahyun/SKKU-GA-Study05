using System;
using System.Globalization;
using UnityEngine;

// 받은 칸 수와 마지막으로 받은 날을 계정의 이메일을 붙인 키로 PlayerPrefs에 저장하고 불러오는 저장소.
public class AttendancePlayerPrefsRepository : IAttendanceRepository
{
    private const string ClaimedCountKeySuffix = "_Attendance_ClaimedCount";
    private const string LastClaimDateKeySuffix = "_Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public AttendancePlayerPrefsRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 출석인지 알 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    private string ClaimedCountKey => _email + ClaimedCountKeySuffix;

    private string LastClaimDateKey => _email + LastClaimDateKeySuffix;

    public void Save(Attendance attendance)
    {
        // 저장할 출석이 없으면 무엇을 저장할지 알 수 없다
        if (attendance == null)
        {
            throw new ArgumentNullException(nameof(attendance), "저장할 출석이 없습니다.");
        }

        // 받은 칸 수를 정수로 저장한다
        PlayerPrefs.SetInt(ClaimedCountKey, attendance.ClaimedCount);

        // 마지막으로 받은 날이 없으면 날짜 키를 지워 「날짜 없음」을 키가 없는 것으로 남긴다
        if (attendance.LastClaimDate == null)
        {
            PlayerPrefs.DeleteKey(LastClaimDateKey);
            return;
        }

        // 마지막으로 받은 날은 시각을 버리고 날짜만 문자열로 저장한다
        string dateText = attendance.LastClaimDate.Value.Date.ToString(DateFormat, CultureInfo.InvariantCulture);
        PlayerPrefs.SetString(LastClaimDateKey, dateText);
    }

    public Attendance Load()
    {
        // 받은 칸 수를 읽고, 0부터 한 바퀴 칸 수 사이가 아니면 기본 출석을 돌려준다
        int claimedCount = PlayerPrefs.GetInt(ClaimedCountKey, 0);
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DaysPerCycle)
        {
            return new Attendance();
        }

        // 날짜 키가 있으면 날짜로 읽고, 읽히지 않으면 기본 출석을 돌려준다
        DateTime? lastClaimDate = null;
        if (PlayerPrefs.HasKey(LastClaimDateKey))
        {
            string dateText = PlayerPrefs.GetString(LastClaimDateKey, string.Empty);
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return new Attendance();
            }

            lastClaimDate = parsed;
        }

        // 받은 칸 수와 날짜가 서로 맞지 않으면(1칸 이상인데 날짜 없음, 0칸인데 날짜 있음) 기본 출석을 돌려준다
        if ((claimedCount > 0) != lastClaimDate.HasValue)
        {
            return new Attendance();
        }

        // 읽은 값으로 출석을 만든다
        return new Attendance(claimedCount, lastClaimDate);
    }
}
