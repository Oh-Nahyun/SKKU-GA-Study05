using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// 기준 날짜와 하루치 퀘스트 목록을 들고, 자정 초기화·목표 종류별 보고·받기·표시 순서처럼 여러 퀘스트를 함께 보는 규칙을 판정하는 엔티티.
public class DailyQuests
{
    private static readonly Regex IdPattern = new Regex("^[a-z0-9_]+$");

    private readonly List<Quest> _quests = new List<Quest>();
    private readonly Dictionary<string, Quest> _questsById = new Dictionary<string, Quest>();

    public IReadOnlyList<Quest> Quests => _quests;

    // 이 진행 상태가 어느 날의 것인지. 날짜가 없으면 DateTime.MinValue이고, 다음 초기화 때 그날로 정해진다.
    public DateTime Date { get; private set; }

    public bool HasClaimable
    {
        get
        {
            // 받기 가능한 퀘스트가 하나라도 있는지 본다
            foreach (Quest quest in _quests)
            {
                if (quest.State == QuestState.Claimable)
                {
                    return true;
                }
            }

            return false;
        }
    }

    private DailyQuests(IReadOnlyList<Quest> quests, DateTime date)
    {
        // 검증을 마친 퀘스트 목록과 기준 날짜를 든다
        SetQuests(quests);
        Date = date.Date;
    }

    // 기획 줄마다 진행도 0인 퀘스트로 새 하루를 만든다.
    public static DailyQuests CreateNew(IReadOnlyList<QuestSpec> specs, DateTime date)
    {
        // 기획 줄 목록이 잘못됐으면 무엇이 문제인지 모두 적어 멈춘다
        Validate(specs);

        // 줄 순서대로 진행도 0인 퀘스트를 만들어 담는다
        return new DailyQuests(CreateEmptyQuests(specs), date);
    }

    // 저장해 둔 진행 상태 그대로의 퀘스트들로 하루를 되살린다.
    public static DailyQuests Restore(IReadOnlyList<Quest> quests, DateTime date)
    {
        // 퀘스트 목록이 없으면 무엇을 들지 알 수 없다
        if (quests == null)
        {
            throw new ArgumentNullException(nameof(quests), "퀘스트 목록이 없습니다.");
        }

        // 퀘스트들의 기획 줄이 잘못됐으면 무엇이 문제인지 모두 적어 멈춘다
        var specs = new List<QuestSpec>(quests.Count);
        foreach (Quest quest in quests)
        {
            specs.Add(quest?.Spec);
        }

        Validate(specs);

        // 저장해 둔 진행 상태 그대로 담는다
        return new DailyQuests(quests, date);
    }

    public bool TryResetIfNewDay(DateTime today)
    {
        // 기준 날짜와 같은 날이거나 그보다 앞선 날(시계를 되돌림)이면 아무것도 바꾸지 않는다
        if (today.Date <= Date)
        {
            return false;
        }

        // 모든 퀘스트를 진행도 0·받지 않음으로 돌리고, 오늘을 기준 날짜로 삼는다
        var specs = new List<QuestSpec>(_quests.Count);
        foreach (Quest quest in _quests)
        {
            specs.Add(quest.Spec);
        }

        SetQuests(CreateEmptyQuests(specs));
        Date = today.Date;
        return true;
    }

    public Quest Get(string id)
    {
        // 없는 Id면 무엇이 없는지 알린다
        if (id == null || !_questsById.TryGetValue(id, out Quest quest))
        {
            throw new KeyNotFoundException($"{id} 퀘스트가 없습니다.");
        }

        return quest;
    }

    public bool Report(QuestGoalType goalType, double amount)
    {
        // 그 목표 종류의 퀘스트마다 진행을 더하고, 하나라도 바뀌었는지 모은다
        bool changed = false;
        foreach (Quest quest in _quests)
        {
            if (quest.Spec.GoalType == goalType && quest.TryAddProgress(amount))
            {
                changed = true;
            }
        }

        return changed;
    }

    public bool TryClaim(string id)
    {
        // 그 퀘스트의 받기 규칙에 맡긴다
        return Get(id).TryClaim();
    }

    public IReadOnlyList<string> GetClaimableIds()
    {
        // 줄 순서대로 받기 가능한 퀘스트의 Id를 모은다
        var ids = new List<string>();
        foreach (Quest quest in _quests)
        {
            if (quest.State == QuestState.Claimable)
            {
                ids.Add(quest.Id);
            }
        }

        return ids;
    }

    public IReadOnlyList<Quest> GetDisplayOrder()
    {
        // 받기 가능 → 진행 중 → 완료 순으로, 같은 상태끼리는 줄 순서대로 담는다
        var ordered = new List<Quest>(_quests.Count);
        foreach (QuestState state in new[] { QuestState.Claimable, QuestState.InProgress, QuestState.Completed })
        {
            foreach (Quest quest in _quests)
            {
                if (quest.State == state)
                {
                    ordered.Add(quest);
                }
            }
        }

        return ordered;
    }

    private void SetQuests(IReadOnlyList<Quest> quests)
    {
        // 목록과 Id 찾기표를 새 퀘스트들로 바꾼다
        _quests.Clear();
        _questsById.Clear();
        foreach (Quest quest in quests)
        {
            _quests.Add(quest);
            _questsById.Add(quest.Id, quest);
        }
    }

    private static List<Quest> CreateEmptyQuests(IReadOnlyList<QuestSpec> specs)
    {
        // 줄마다 진행도 0·받지 않은 퀘스트를 만든다
        var quests = new List<Quest>(specs.Count);
        foreach (QuestSpec spec in specs)
        {
            quests.Add(new Quest(spec));
        }

        return quests;
    }

    private static void Validate(IReadOnlyList<QuestSpec> specs)
    {
        // 줄 목록이 없거나 비었으면 퀘스트를 만들 수 없다
        if (specs == null || specs.Count == 0)
        {
            throw new ArgumentException("퀘스트 테이블이 비어 있습니다.", nameof(specs));
        }

        // 줄마다 문제를 몇 번째 줄인지 붙여 모은다
        var problems = new List<string>();
        var seenIds = new HashSet<string>();
        for (int i = 0; i < specs.Count; i++)
        {
            int row = i + 1;
            QuestSpec spec = specs[i];
            if (spec == null)
            {
                problems.Add($"{row}번째 줄이 비어 있습니다");
                continue;
            }

            // Id는 비지 않고, 영어 소문자·숫자·밑줄만 쓰며, 겹치지 않아야 한다
            if (string.IsNullOrEmpty(spec.Id))
            {
                problems.Add($"{row}번째 줄의 Id가 비어 있습니다");
            }
            else
            {
                if (!IdPattern.IsMatch(spec.Id))
                {
                    problems.Add($"{row}번째 줄의 Id '{spec.Id}'에는 영어 소문자, 숫자, 밑줄만 쓸 수 있습니다");
                }

                if (!seenIds.Add(spec.Id))
                {
                    problems.Add($"{row}번째 줄의 Id '{spec.Id}'가 앞 줄과 겹칩니다");
                }
            }

            // 이름은 비지 않아야 한다
            if (string.IsNullOrWhiteSpace(spec.Name))
            {
                problems.Add($"{row}번째 줄의 이름이 비어 있습니다");
            }

            // 목표 종류와 보상 재화는 정의된 값이어야 한다
            if (!Enum.IsDefined(typeof(QuestGoalType), spec.GoalType))
            {
                problems.Add($"{row}번째 줄의 목표 종류가 잘못됐습니다");
            }

            if (spec.RewardType < 0 || spec.RewardType >= CurrencyType.Count)
            {
                problems.Add($"{row}번째 줄의 보상 재화가 잘못됐습니다");
            }

            // 목표 수치와 보상 금액은 1 이상의 유한한 숫자여야 한다
            if (!IsAtLeastOne(spec.Target))
            {
                problems.Add($"{row}번째 줄의 목표 수치({spec.Target})는 1 이상이어야 합니다");
            }

            if (!IsAtLeastOne(spec.RewardAmount))
            {
                problems.Add($"{row}번째 줄의 보상 금액({spec.RewardAmount})은 1 이상이어야 합니다");
            }
        }

        // 하나라도 있으면 모두 적어 예외를 던진다
        if (problems.Count > 0)
        {
            throw new ArgumentException($"퀘스트 테이블이 잘못됐습니다. {string.Join(" / ", problems)}", nameof(specs));
        }
    }

    private static bool IsAtLeastOne(double value)
    {
        // NaN과 무한대를 빼고 1 이상인지 본다
        return value >= 1 && !double.IsInfinity(value);
    }
}
