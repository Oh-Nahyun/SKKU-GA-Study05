using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 테이블과 출석 상태를 들고, 오늘 받을 수 있는지 알려 주고 받으면 알리는 출석 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LogInSceneName = "LogInScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;
    private Attendance _attendance;
    private IAttendanceRepository _repository;

    public DateTime Today => DateTime.Now.Date;
    public bool CanClaimToday => _attendance.CanClaim(Today);
    public event Action OnAttendanceChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 검사하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 보상 테이블이 잘못됐으면 시작할 때 Console에 무엇이 문제인지 오류로 남긴다
        ValidateRewardTable();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 로그인 씬으로 돌아갑니다.");
            SceneManager.LoadScene(LogInSceneName);
            return;
        }

        // 그 이메일의 PlayerPrefs 저장소를 쓰고, 저장된 출석을 불러온다
        _repository = new AttendancePlayerPrefsRepository(email);
        _attendance = _repository.Load();
    }

    public Currency GetReward(int day)
    {
        // 일차는 1부터 한 바퀴의 칸 수까지다
        if (day < 1 || day > AttendanceRewardTableSO.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {AttendanceRewardTableSO.DaysPerCycle}까지여야 합니다.");
        }

        // 그 일차 줄의 보상을 재화로 돌려준다
        return _rewardTable.Rewards[day - 1].ToCurrency();
    }

    public bool IsClaimed(int day)
    {
        // 오늘 기준으로 그 일차가 받은 칸인지 출석에 묻는다
        return _attendance.IsClaimed(day, Today);
    }

    public bool IsToday(int day)
    {
        // 오늘 기준으로 그 일차가 오늘 받을 칸인지 출석에 묻는다
        return _attendance.IsToday(day, Today);
    }

    public bool TryClaim()
    {
        // 오늘 받을 수 없으면 저장하지 않고 실패한다
        if (!_attendance.TryClaim(Today))
        {
            return false;
        }

        // 받은 상태를 저장한다
        _repository.Save(_attendance);

        // 출석이 바뀌었다고 알린다
        OnAttendanceChanged?.Invoke();
        return true;
    }

    private void ValidateRewardTable()
    {
        // 테이블이 연결되지 않았으면 보상을 알 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 줄 수가 한 바퀴의 칸 수와 다르면 문제로 모은다
        var problems = new List<string>();
        IReadOnlyList<AttendanceReward> rewards = _rewardTable.Rewards;
        if (rewards.Count != AttendanceRewardTableSO.DaysPerCycle)
        {
            problems.Add($"줄 수가 {AttendanceRewardTableSO.DaysPerCycle}줄이 아닙니다(지금 {rewards.Count}줄)");
        }

        // 줄마다 비어 있거나 재화로 바꿀 수 없으면 몇 일차인지 붙여 모은다
        for (int i = 0; i < rewards.Count; i++)
        {
            if (rewards[i] == null)
            {
                problems.Add($"{i + 1}일차 줄이 비어 있습니다");
                continue;
            }

            try
            {
                rewards[i].ToCurrency();
            }
            catch (ArgumentOutOfRangeException exception)
            {
                problems.Add($"{i + 1}일차: {exception.Message}");
            }
        }

        // 하나라도 있으면 무엇이 문제인지 적어 예외를 던진다
        if (problems.Count > 0)
        {
            throw new InvalidOperationException($"출석 보상 테이블이 잘못됐습니다. {string.Join(" / ", problems)}");
        }
    }
}
