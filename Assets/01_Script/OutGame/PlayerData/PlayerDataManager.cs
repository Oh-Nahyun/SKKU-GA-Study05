using System;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 서버에서 플레이어 데이터를 불러오고(실패하면 정해진 횟수만큼 다시 시도), 재화·업그레이드 저장소를 내어 주는 매니저.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 처음 시도가 실패한 뒤 다시 시도하는 최대 횟수.
    public const int MaxRetryCount = 3;

    // n번째 재시도 전에 기다리는 시간(초). 횟수가 늘수록 길게 기다린다.
    private static readonly float[] RetryDelaySeconds = { 1f, 2f, 4f };

    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 재시도를 시작할 때 몇 번째 재시도인지(1부터) 알린다.
    public event Action<int> OnLoadRetry;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    // 플레이어 데이터를 불러오고, 재시도까지 모두 실패하면 false를 돌려준다.
    public async UniTask<bool> LoadAsync()
    {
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
                PlayerDataRepository repository = new PlayerDataRepository();
                await repository.LoadAsync();
                _repository = repository;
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
}
