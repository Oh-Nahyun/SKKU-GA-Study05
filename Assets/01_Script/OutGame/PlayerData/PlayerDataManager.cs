using UnityEngine;
using Cysharp.Threading.Tasks;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        _repository = new PlayerDataRepository();
        await _repository.LoadAsync();
    }
}
