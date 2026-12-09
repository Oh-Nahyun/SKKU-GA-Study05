using System;

// 퀘스트 한 줄의 기획 값과 진행도·받음을 들고, 진행을 더하고 보상을 받는 규칙을 판정하는 엔티티.
public class Quest : IEquatable<Quest>
{
    public QuestSpec Spec { get; }

    public double Progress { get; private set; }

    public bool IsClaimed { get; private set; }

    public string Id => Spec.Id;

    public double Target => Spec.Target;

    public QuestState State
    {
        get
        {
            // 받았으면 완료, 목표를 채웠으면 받기 가능, 아니면 진행 중이다
            if (IsClaimed)
            {
                return QuestState.Completed;
            }

            return Progress >= Target ? QuestState.Claimable : QuestState.InProgress;
        }
    }

    public Quest(QuestSpec spec, double progress = 0, bool isClaimed = false)
    {
        // 기획 값이 없으면 퀘스트를 만들 수 없다
        Spec = spec ?? throw new ArgumentNullException(nameof(spec), "퀘스트 기획 값이 없습니다.");

        // 진행도는 0부터 목표 사이의 유한한 숫자여야 한다
        if (double.IsNaN(progress) || progress < 0 || progress > spec.Target)
        {
            throw new ArgumentOutOfRangeException(nameof(progress), progress, $"진행도는 0부터 목표({spec.Target})까지여야 합니다.");
        }

        // 목표를 채우지 않았는데 받은 상태일 수는 없다
        if (isClaimed && progress < spec.Target)
        {
            throw new ArgumentException("목표를 채우지 않은 퀘스트는 받은 상태일 수 없습니다.", nameof(isClaimed));
        }

        // 진행도와 받음을 보관한다
        Progress = progress;
        IsClaimed = isClaimed;
    }

    public bool TryAddProgress(double amount)
    {
        // 진행 중이 아니면 더 올리지 않는다
        if (State != QuestState.InProgress)
        {
            return false;
        }

        // 0 이하, NaN, 무한대는 진행으로 치지 않는다
        if (!(amount > 0) || double.IsInfinity(amount))
        {
            return false;
        }

        // 더하되 목표에서 멈춘다
        Progress = Math.Min(Progress + amount, Target);
        return true;
    }

    public bool TryClaim()
    {
        // 받기 가능일 때만 받는다. 이미 받았거나 진행 중이면 실패한다
        if (State != QuestState.Claimable)
        {
            return false;
        }

        // 받은 상태로 바꾼다
        IsClaimed = true;
        return true;
    }

    public bool Equals(Quest other)
    {
        // Id가 같으면 같은 퀘스트다
        return other != null && Id == other.Id;
    }

    public override bool Equals(object obj)
    {
        // Quest일 때만 Id로 비교한다
        return obj is Quest other && Equals(other);
    }

    public override int GetHashCode()
    {
        // Id로 해시를 만든다
        return Id.GetHashCode();
    }
}
