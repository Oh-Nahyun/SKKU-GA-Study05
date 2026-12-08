using System;
using UnityEngine;

// 피버 기획 값으로 피버를 만들어 들고, 수동 클릭 충전을 받아 피버 상태가 바뀌면 알리는 피버 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _feverSpec;
    private Fever _fever;

    public bool IsActive => _fever.IsActive;
    public float GaugeRatio => _fever.GaugeRatio;
    public int GaugePercent => _fever.GaugePercent;
    public double DamageMultiplier => _fever.DamageMultiplier;
    public event Action OnFeverChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복 인스턴스로 지워질 쪽이면 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 기획 값으로 피버를 만든다. 잘못됐으면 Update를 멈추고 무엇이 문제인지 오류로 남긴다
        try
        {
            _fever = CreateFever();
        }
        catch (InvalidOperationException)
        {
            enabled = false;
            throw;
        }
    }

    public void Charge()
    {
        // 충전이 받아들여졌을 때만 피버가 바뀌었다고 알린다
        if (_fever.TryCharge())
        {
            OnFeverChanged?.Invoke();
        }
    }

    private void Update()
    {
        // 게임 시간만큼 피버 시간을 흘리고, 상태가 바뀌었으면 알린다
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke();
        }
    }

    private Fever CreateFever()
    {
        // 기획 데이터가 연결되지 않았으면 피버를 만들 수 없다
        if (_feverSpec == null)
        {
            throw new InvalidOperationException("FeverManager에 FeverSpecSO가 연결되지 않았습니다.");
        }

        // 기획 값 검증은 피버 생성자에 맡기고, 실패하면 무엇이 문제인지 적어 다시 던진다
        try
        {
            return new Fever(_feverSpec.ClicksToFill, _feverSpec.DurationSeconds, _feverSpec.DamageMultiplier);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new InvalidOperationException($"피버 기획 값이 잘못됐습니다({_feverSpec.name}). {exception.Message}", exception);
        }
    }
}
