using System.Reflection;

// 테스트에서 기획 줄을 만드는 도우미. QuestSpec은 Inspector용 private 필드만 있으므로 직렬화 필드에 리플렉션으로 값을 넣는다.
public static class QuestSpecFactory
{
    private const BindingFlags FieldFlags = BindingFlags.NonPublic | BindingFlags.Instance;

    public static QuestSpec Create(string id, string name, QuestGoalType goalType, double target, CurrencyType rewardType, double rewardAmount)
    {
        // 빈 기획 줄을 만든다
        var spec = new QuestSpec();

        // 직렬화 필드 이름으로 값을 채운다
        SetField(spec, "_id", id);
        SetField(spec, "_name", name);
        SetField(spec, "_goalType", goalType);
        SetField(spec, "_target", target);
        SetField(spec, "_rewardType", rewardType);
        SetField(spec, "_rewardAmount", rewardAmount);
        return spec;
    }

    private static void SetField(QuestSpec spec, string fieldName, object value)
    {
        // 필드 이름이 바뀌었으면 테스트가 바로 알 수 있게 null 참조로 실패한다
        typeof(QuestSpec).GetField(fieldName, FieldFlags).SetValue(spec, value);
    }
}
