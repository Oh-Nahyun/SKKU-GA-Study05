using System;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 서버에서 플레이어 데이터를 불러오고(실패하면 정해진 횟수만큼 다시 시도), 바뀐 데이터를 정해진 시점에 저장하는 매니저.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 처음 시도가 실패한 뒤 다시 시도하는 최대 횟수.
    public const int MaxRetryCount = 3;

    // n번째 재시도 전에 기다리는 시간(초). 횟수가 늘수록 길게 기다린다.
    private static readonly float[] RetryDelaySeconds = { 1f, 2f, 4f };

    // 일반 변경은 첫 변경부터 이 시간(초) 안에 한 번 저장한다.
    private const float SaveDelaySeconds = 3f;

    private readonly SaveScheduler _saveScheduler = new SaveScheduler(SaveDelaySeconds);

    private PlayerDataRepository _repository;

    // 서버에 저장하는 중이면 true다. 저장이 겹치지 않게 막는다.
    private bool _isSaving;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 재시도를 시작할 때 몇 번째 재시도인지(1부터) 알린다.
    public event Action<int> OnLoadRetry;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        // 저장 중이 아니고 저장할 때가 되었으면 저장한다.
        if (!_isSaving && _saveScheduler.IsDue(Time.unscaledTime))
        {
            SaveAsync().Forget();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 앱이 백그라운드로 가면 기다리지 않고 남은 변경을 바로 저장한다.
        if (isPaused && !_isSaving && _saveScheduler.HasPendingChange)
        {
            SaveAsync().Forget();
        }
    }

    private void OnDestroy()
    {
        // 저장소의 변경 알림 구독을 끊는다.
        SetRepository(null);
    }

    // 플레이어 데이터를 불러오고, 재시도까지 모두 실패하면 false를 돌려준다.
    public async UniTask<bool> LoadAsync()
    {
        // 로그인한 계정의 토큰으로 서버에 요청한다.
        string accessToken = AccountManager.Instance.AccessToken;

        // 매니저가 사라지면 기다리던 재시도를 멈춘다.
        CancellationToken token = this.GetCancellationTokenOnDestroy();

        for (int attempt = 0; attempt <= MaxRetryCount; attempt++)
        {
            // 두 번째 시도부터는 재시도를 알리고, 횟수에 맞는 시간만큼 기다린다.
            if (attempt > 0)
            {
                OnLoadRetry?.Invoke(attempt);
                await UniTask.Delay(TimeSpan.FromSeconds(RetryDelaySeconds[attempt - 1]), cancellationToken: token);
            }

            try
            {
                // 새 저장소로 불러오고, 성공했을 때만 저장소를 바꾼다.
                PlayerDataRepository repository = new PlayerDataRepository(accessToken);
                await repository.LoadAsync();
                SetRepository(repository);
                return true;
            }
            catch (Exception e) when (!(e is OperationCanceledException))
            {
                // 실패한 원인과 몇 번째 시도였는지 남기고 다음 시도로 넘어간다.
                Debug.LogWarning($"플레이어 데이터 불러오기 실패 ({attempt + 1}/{MaxRetryCount + 1}): {e.Message}");
            }
        }

        // 모든 시도가 실패했다.
        return false;
    }

    private void SetRepository(PlayerDataRepository repository)
    {
        // 이전 저장소의 변경 알림 구독을 끊는다.
        if (_repository != null)
        {
            _repository.OnChanged -= OnRepositoryChanged;
        }

        // 새 저장소로 바꾸고, 방금 불러온 데이터라 저장할 변경은 비운다.
        _repository = repository;
        _saveScheduler.Clear();

        // 새 저장소의 변경 알림을 구독한다.
        if (_repository != null)
        {
            _repository.OnChanged += OnRepositoryChanged;
        }
    }

    private void OnRepositoryChanged(bool isUrgent)
    {
        // 바뀐 시각과 급한지를 기록해 저장 시점을 정한다.
        _saveScheduler.MarkChanged(Time.unscaledTime, isUrgent);
    }

    private async UniTaskVoid SaveAsync()
    {
        // 저장을 시작하며 예약을 비운다. 저장 중에 바뀌면 다시 예약된다.
        _isSaving = true;
        _saveScheduler.Clear();

        // 서버에 보내고 결과를 받는다.
        bool isSaved = false;
        try
        {
            isSaved = await _repository.SaveAsync();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            _isSaving = false;
        }

        // 실패하면 변경을 다시 예약해 다음에 함께 보낸다.
        if (!isSaved)
        {
            _saveScheduler.MarkChanged(Time.unscaledTime, false);
        }
    }
}
