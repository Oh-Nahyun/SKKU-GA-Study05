using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 서버에서 받은 출석 보상 테이블과 출석 상태를 들고, 오늘 받을 수 있는지 알려 주고 받으면 알리는 출석 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LogInSceneName = "LogInScene";

    private AttendanceRewardTable _rewardTable;
    private IAttendanceRewardTableRepository _rewardTableRepository;
    private Attendance _attendance;
    private IAttendanceRepository _repository;

    public DateTime Today => DateTime.Now.Date;
    public bool IsRewardTableLoaded => _rewardTable != null;
    public bool CanClaimToday => IsRewardTableLoaded && _attendance.CanClaim(Today);
    public event Action OnRewardTableLoaded;
    public event Action OnAttendanceChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 준비하지 않는다
        if (Instance != this)
        {
            return;
        }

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

        // 보상 테이블은 서버 저장소에서 불러온다
        _rewardTableRepository = new AttendanceRewardServerRepository();
    }

    private async void Start()
    {
        // 준비하지 않은 인스턴스(중복이거나 로그인 씬으로 돌아가는 중)면 불러오지 않는다
        if (_rewardTableRepository == null)
        {
            return;
        }

        // 서버에서 보상 테이블을 불러온다. 실패하면 무엇이 문제인지 Console에 오류로 남긴다
        AttendanceRewardTable rewardTable;
        try
        {
            rewardTable = await _rewardTableRepository.LoadAsync();
        }
        catch (Exception exception)
        {
            Debug.LogError($"출석 보상 테이블을 불러오지 못했습니다. {exception.Message}");
            return;
        }

        // 기다리는 동안 매니저가 사라졌으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        // 테이블을 들고, 불러왔다는 것과 받을 수 있는 상태가 바뀌었다는 것을 알린다
        _rewardTable = rewardTable;
        OnRewardTableLoaded?.Invoke();
        OnAttendanceChanged?.Invoke();
    }

    public Currency GetReward(int day)
    {
        // 보상 테이블을 아직 받지 못했으면 보상을 알 수 없다
        if (!IsRewardTableLoaded)
        {
            throw new InvalidOperationException("출석 보상 테이블을 아직 불러오지 못했습니다.");
        }

        // 그 일차의 보상을 테이블에 묻는다
        return _rewardTable.GetReward(day);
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
}
