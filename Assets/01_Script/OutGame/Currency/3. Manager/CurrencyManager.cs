using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 재화 잔액을 보관하고, 바뀔 때마다 저장소에 저장하는 재화 매니저.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private const string LogInSceneName = "LogInScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    public Currency Get(CurrencyType type) => _balances[(int)type];

    // 재화가 바뀌면 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 불러오지 않는다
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

        // 그 이메일의 PlayerPrefs 저장소를 쓰고, 종류마다 저장된 잔액을 불러온다
        // _repository = new PlayerPrebsRepository(email);

        // 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;

        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    // 재화를 더한다.
    public void Add(Currency amount)
    {
        // 같은 종류의 잔액에 더하고 저장한다
        int index = (int)amount.Type;
        _balances[index] += amount;
        _repository.Save(_balances[index]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 재화가 충분하면 쓰고 true를 돌려준다.
    public bool TrySpend(Currency cost)
    {
        // 잔액이 모자라면 실패한다
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 잔액에서 빼고 저장한다
        _balances[index] -= cost;
        _repository.Save(_balances[index]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
