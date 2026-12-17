using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 플레이어 데이터들(재화, 업그레이드 레벨등)을 통합 저장/로드하는 클래스
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 서버 요청에 실어 보낼 로그인 토큰
    private readonly string _token;

    public PlayerDataRepository(string token)
    {
        // 로그인 토큰을 들고 있는다.
        _token = token;
    }

    // 서버 로드/저장
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _token);

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            // 실패한다면
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    // 캐시를 서버에 보내고, 성공하면 true를 돌려준다.
    public async UniTask<bool> SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync(path: "/player", json, _token);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
        }
        else
        {

            Debug.LogError("서버 저장 실패!");
        }

        return response.IsSuccess;
    }

    // 데이터가 바뀌면 알린다. 인자는 바로 저장해야 하는 급한 변경인지다. 언제 저장할지는 받는 쪽이 정한다.
    public event Action<bool> OnChanged;

    public void Save(Currency balance)
    {
        // 캐시만 바꾸고, 하드 커런시면 급한 변경으로 알린다.
        _data.currencies[balance.Type] = balance.Amount;
        OnChanged?.Invoke(balance.Type.IsHardCurrency());
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        // 캐시만 바꾸고 일반 변경으로 알린다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
        OnChanged?.Invoke(false);
    }

    public int Load(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }
}
