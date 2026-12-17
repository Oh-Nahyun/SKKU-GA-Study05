using System;

// 바뀐 데이터를 언제 저장할지 정하는 클래스. 첫 변경부터 정해진 시간 안에 한 번 저장하고, 급한 변경은 바로 저장한다.
public class SaveScheduler
{
    private readonly float _delaySeconds;

    // 저장할 시각. 저장할 변경이 없으면 null이다.
    private float? _dueTime;

    // 아직 저장하지 않은 변경이 있으면 true다.
    public bool HasPendingChange => _dueTime.HasValue;

    public SaveScheduler(float delaySeconds)
    {
        // 기다릴 시간은 0초 이상이어야 한다.
        if (float.IsNaN(delaySeconds) || delaySeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(delaySeconds), delaySeconds, "저장 지연 시간은 0 이상이어야 합니다.");
        }

        _delaySeconds = delaySeconds;
    }

    // 데이터가 바뀌었음을 기록한다.
    public void MarkChanged(float now, bool isUrgent)
    {
        // 급한 변경은 지금, 아니면 지연 시간 뒤에 저장할 시각을 정한다.
        float dueTime = isUrgent ? now : now + _delaySeconds;

        // 이미 더 이른 예약이 있으면 미루지 않고 그대로 둔다.
        if (!_dueTime.HasValue || dueTime < _dueTime.Value)
        {
            _dueTime = dueTime;
        }
    }

    // 지금 저장할 때가 되었으면 true다.
    public bool IsDue(float now)
    {
        // 저장할 변경이 있고 예약 시각이 지났는지 본다.
        return _dueTime.HasValue && now >= _dueTime.Value;
    }

    // 저장을 시작하며 예약을 비운다.
    public void Clear()
    {
        // 저장할 변경이 없는 상태로 돌린다.
        _dueTime = null;
    }
}
