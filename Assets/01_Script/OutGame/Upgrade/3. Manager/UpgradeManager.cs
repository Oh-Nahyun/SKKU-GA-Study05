using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 서버에서 불러온 기획 값(스펙)과 로그인한 계정의 저장 레벨로 업그레이드들을 만들어 보관하고, 레벨이 오르면 알리는 업그레이드 매니저.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    // Upgrade들에 대한 관리(BREAD)

    private const string LogInSceneName = "LogInScene";

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    private IUpgradeRepository _repository;

    // 클릭 파워. 저장하지 않고 읽을 때마다 업그레이드 효과로 계산한다.
    // (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100)
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워. 저장하지 않고 읽을 때마다 업그레이드 효과로 계산한다.
    // (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100)
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 업그레이드 레벨이 오르면 그 업그레이드를 알린다. 매니저는 UI를 모르고 구독자에게 알리기만 한다.
    public event Action<Upgrade> OnUpgradeChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 만들지 않는다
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

        // 서버에서 불러온 스펙이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        IReadOnlyList<UpgradeSpec> specs = UpgradeSpecManager.Instance != null ? UpgradeSpecManager.Instance.Specs : null;
        if (specs == null)
        {
            Debug.LogWarning("불러온 업그레이드 스펙이 없어 로그인 씬으로 돌아갑니다.");
            SceneManager.LoadScene(LogInSceneName);
            return;
        }

        // 스펙이 비었거나 종류가 빠지거나 겹치면 멈춘다
        ValidateSpecs(specs);

        // 그 이메일의 PlayerPrefs 저장소를 쓰고, 테이블의 줄마다 저장된 레벨로 업그레이드를 만든다
        // _repository = new UpgradePlayerPrefsRepository(email);

        // 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.UpgradeRepository;

        foreach (UpgradeSpec spec in specs)
        {
            // 기획에서 최대 레벨이 줄었거나 저장 값이 잘못돼도 0부터 최대 레벨 안으로 맞춘다
            int level = Mathf.Clamp(_repository.Load(spec.Type), 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }
    }

    // 종류로 업그레이드를 돌려준다.
    public Upgrade Get(UpgradeType type)
    {
        // 없는 종류면 무엇이 없는지 알린다
        if (!_upgrades.TryGetValue(type, out Upgrade upgrade))
        {
            throw new KeyNotFoundException($"{type} 업그레이드가 없습니다.");
        }

        return upgrade;
    }

    // 그 종류의 레벨을 하나 올린다. 올렸으면 true를 돌려준다.
    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 실패한다
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다
        _repository.Save(upgrade);

        // 레벨이 올랐다고 알린다
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private static void ValidateSpecs(IReadOnlyList<UpgradeSpec> specs)
    {
        // 종류마다 몇 줄 있는지 센다
        var counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("업그레이드 테이블에 빈 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다
        var missing = new List<string>();
        var duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type.ToString());
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}줄)");
            }
        }

        // 하나라도 있으면 무엇이 문제인지 적어 멈춘다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 모든 종류가 한 번씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }
    }
}
