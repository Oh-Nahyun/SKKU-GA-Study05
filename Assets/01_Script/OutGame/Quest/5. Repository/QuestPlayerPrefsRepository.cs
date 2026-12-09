using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// 하루치 퀘스트의 기준 날짜와 퀘스트별 진행도·받음을 계정의 이메일을 붙인 키로 PlayerPrefs에 저장하고 불러오는 저장소.
public class QuestPlayerPrefsRepository : IQuestRepository
{
    private const string DateKeySuffix = "_Quest_Date";
    private const string QuestKeyPrefix = "_Quest_";
    private const string ProgressKeySuffix = "_Progress";
    private const string ClaimedKeySuffix = "_Claimed";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public QuestPlayerPrefsRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 퀘스트인지 알 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(DailyQuests quests)
    {
        // 저장할 퀘스트가 없으면 무엇을 저장할지 알 수 없다
        if (quests == null)
        {
            throw new ArgumentNullException(nameof(quests), "저장할 퀘스트가 없습니다.");
        }

        // 기준 날짜가 없으면 날짜 키를 지우고, 있으면 날짜만 문자열로 저장한다
        if (quests.Date == DateTime.MinValue)
        {
            PlayerPrefs.DeleteKey(DateKey);
        }
        else
        {
            PlayerPrefs.SetString(DateKey, quests.Date.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        // 퀘스트마다 진행도는 정밀도를 잃지 않는 문자열로, 받음은 0/1로 저장한다
        foreach (Quest quest in quests.Quests)
        {
            PlayerPrefs.SetString(ProgressKey(quest.Id), quest.Progress.ToString("R", CultureInfo.InvariantCulture));
            PlayerPrefs.SetInt(ClaimedKey(quest.Id), quest.IsClaimed ? 1 : 0);
        }
    }

    public DailyQuests Load(IReadOnlyList<QuestSpec> specs)
    {
        // 진행도 0인 새 하루를 먼저 만든다. 기획 줄 목록 검증은 여기서 Domain이 맡는다
        DailyQuests fresh = DailyQuests.CreateNew(specs, DateTime.MinValue);

        // 날짜 키가 없거나 읽히지 않으면 날짜 없이 모두 0인 상태를 돌려준다
        if (!TryLoadDate(out DateTime date))
        {
            return fresh;
        }

        // 줄마다 저장된 진행도와 받음을 읽어 퀘스트를 만든다. 깨진 퀘스트만 0으로 둔다
        var quests = new List<Quest>(fresh.Quests.Count);
        foreach (Quest quest in fresh.Quests)
        {
            quests.Add(LoadQuest(quest.Spec));
        }

        return DailyQuests.Restore(quests, date);
    }

    private string DateKey => _email + DateKeySuffix;

    private string ProgressKey(string questId) => _email + QuestKeyPrefix + questId + ProgressKeySuffix;

    private string ClaimedKey(string questId) => _email + QuestKeyPrefix + questId + ClaimedKeySuffix;

    private bool TryLoadDate(out DateTime date)
    {
        // 날짜 키가 없으면 날짜 없음이다
        date = DateTime.MinValue;
        if (!PlayerPrefs.HasKey(DateKey))
        {
            return false;
        }

        // 정해진 형식의 날짜로 읽히는지 본다
        string text = PlayerPrefs.GetString(DateKey, string.Empty);
        return DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }

    private Quest LoadQuest(QuestSpec spec)
    {
        // 진행도를 읽고, 없거나 숫자가 아니거나 음수·NaN·무한대면 0으로 둔다
        string progressText = PlayerPrefs.GetString(ProgressKey(spec.Id), string.Empty);
        if (!double.TryParse(progressText, NumberStyles.Float, CultureInfo.InvariantCulture, out double progress)
            || double.IsNaN(progress) || double.IsInfinity(progress) || progress < 0)
        {
            return new Quest(spec);
        }

        // 받음을 읽고, 0이나 1이 아니면 0으로 둔다
        int claimed = PlayerPrefs.GetInt(ClaimedKey(spec.Id), 0);
        if (claimed != 0 && claimed != 1)
        {
            return new Quest(spec);
        }

        // 진행도가 목표보다 크면 목표로 맞춘다(기획에서 목표를 줄인 경우)
        progress = Math.Min(progress, spec.Target);

        // 받았는데 목표에 못 미치면 앞뒤가 맞지 않으므로 0으로 둔다
        bool isClaimed = claimed == 1;
        if (isClaimed && progress < spec.Target)
        {
            return new Quest(spec);
        }

        // 읽은 값으로 퀘스트를 만든다
        return new Quest(spec, progress, isClaimed);
    }
}
