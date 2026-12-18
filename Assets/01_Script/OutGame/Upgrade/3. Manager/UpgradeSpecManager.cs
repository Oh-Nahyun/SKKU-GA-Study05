using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 로그인 뒤 서버에서 업그레이드 기획 값(스펙) 목록을 불러와 씬이 바뀌어도 들고 있는 매니저.
public class UpgradeSpecManager : SingletonBehaviour<UpgradeSpecManager>
{
    private IUpgradeSpecRepository _repository;

    // 불러온 스펙 목록. 아직 불러오지 않았으면 null이다.
    public IReadOnlyList<UpgradeSpec> Specs { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 준비하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 게임 씬에서도 스펙을 쓰도록 씬이 바뀌어도 남긴다
        DontDestroyOnLoad(gameObject);

        // 서버 저장소를 쓴다
        _repository = new UpgradeSpecServerRepository();
    }

    // 서버에서 스펙 목록을 불러온다. 성공하면 true, 실패하면 이유를 남기고 false를 돌려준다.
    public async UniTask<bool> LoadAsync()
    {
        try
        {
            // 불러온 목록으로 바꾼다
            Specs = await _repository.LoadAsync();
            return true;
        }
        catch (Exception e) when (!(e is OperationCanceledException))
        {
            // 실패한 원인을 남긴다
            Debug.LogWarning($"업그레이드 스펙 불러오기 실패: {e.Message}");
            return false;
        }
    }
}
