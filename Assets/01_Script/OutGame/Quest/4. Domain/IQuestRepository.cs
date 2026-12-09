using System.Collections.Generic;

// 하루치 퀘스트의 진행 상태를 저장하고 불러오는 저장소의 약속.
public interface IQuestRepository
{
    void Save(DailyQuests quests);

    // 기획 줄 목록에 저장된 진행 상태를 붙여 돌려준다. 저장된 날짜가 없으면 날짜 없음(DateTime.MinValue)으로 돌려준다.
    DailyQuests Load(IReadOnlyList<QuestSpec> specs);
}
