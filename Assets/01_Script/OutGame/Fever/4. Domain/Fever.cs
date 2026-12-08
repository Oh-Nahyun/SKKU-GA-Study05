using System;

// 쌓인 클릭 수와 남은 피버 시간을 들고, 수동 클릭 충전으로 피버를 시작하며 게이지 비율을 계산하는 피버 엔티티.
public class Fever
{
    private readonly int _clicksToFill;
    private readonly float _durationSeconds;
    private readonly double _damageMultiplier;

    public int ChargedClicks { get; private set; }

    public float RemainingSeconds { get; private set; }

    public bool IsActive { get; private set; }

    public float GaugeRatio
    {
        get
        {
            // 피버 중이면 남은 시간 비율을 돌려준다
            if (IsActive)
            {
                return RemainingSeconds / _durationSeconds;
            }

            // 충전 중이면 쌓인 클릭 수 비율을 돌려준다
            return (float)ChargedClicks / _clicksToFill;
        }
    }

    public int GaugePercent
    {
        get
        {
            // 피버 중이면 남은 시간 비율을 %로 버림한다
            if (IsActive)
            {
                return (int)Math.Floor(RemainingSeconds * 100.0 / _durationSeconds);
            }

            // 충전 중이면 정수 나눗셈으로 버림해 부동소수 오차를 피한다
            return ChargedClicks * 100 / _clicksToFill;
        }
    }

    public double DamageMultiplier
    {
        get
        {
            // 피버 중이면 기획 배율을, 충전 중이면 일반 대미지인 1을 돌려준다
            return IsActive ? _damageMultiplier : 1;
        }
    }

    public Fever(int clicksToFill, float durationSeconds, double damageMultiplier)
    {
        // 가득 차는 클릭 수는 1 이상이어야 한다
        if (clicksToFill < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(clicksToFill), clicksToFill, "가득 차는 클릭 수는 1 이상이어야 합니다.");
        }

        // 지속 시간은 0보다 커야 한다
        if (durationSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds), durationSeconds, "피버 지속 시간은 0초보다 커야 합니다.");
        }

        // 대미지 배율은 1 이상이어야 한다
        if (damageMultiplier < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(damageMultiplier), damageMultiplier, "피버 대미지 배율은 1 이상이어야 합니다.");
        }

        // 기획 값을 담는다
        _clicksToFill = clicksToFill;
        _durationSeconds = durationSeconds;
        _damageMultiplier = damageMultiplier;
    }

    public bool TryCharge()
    {
        // 피버 중이면 충전하지 않는다
        if (IsActive)
        {
            return false;
        }

        // 쌓인 클릭 수를 1 올린다
        ChargedClicks++;

        // 가득 차면 그 자리에서 피버를 시작한다
        if (ChargedClicks >= _clicksToFill)
        {
            IsActive = true;
            RemainingSeconds = _durationSeconds;
            ChargedClicks = 0;
        }

        return true;
    }

    public bool Tick(float deltaSeconds)
    {
        // 피버 중이 아니거나 흐른 시간이 0보다 크지 않으면(NaN 포함) 상태를 바꾸지 않는다
        if (!IsActive || !(deltaSeconds > 0f))
        {
            return false;
        }

        // 남은 시간이 다 지나면 피버를 끝내고 남는 시간은 버린다
        if (deltaSeconds >= RemainingSeconds)
        {
            RemainingSeconds = 0f;
            IsActive = false;
            return true;
        }

        // 흐른 시간만큼 남은 시간을 줄인다
        RemainingSeconds -= deltaSeconds;
        return true;
    }
}
