using System.Collections.Generic;

// 받기 가능한 퀘스트를 모두 받는 시나리오. 퀘스트 하나 받기(ClaimQuestUseCase)를 반복해 결과를 같게 한다.
public class ClaimAllQuestsUseCase
{
    private readonly ClaimQuestUseCase _claimQuestUseCase = new ClaimQuestUseCase();

    public bool CanExecute()
    {
        // 받기 가능한 퀘스트가 하나라도 있는지 퀘스트 매니저에 묻는다
        return QuestManager.Instance.HasClaimable;
    }

    public bool Execute()
    {
        // 자정이 지났으면 먼저 초기화해, 어제 받기 가능이던 퀘스트를 목록에 넣지 않는다
        QuestManager.Instance.RefreshDay();

        // 실행 직전에 다시 받을 것이 있는지 확인한다
        if (!CanExecute())
        {
            return false;
        }

        // 받는 동안 목록이 바뀌지 않도록 받기 가능한 Id를 먼저 복사해 둔다
        var questIds = new List<string>(QuestManager.Instance.GetClaimableIds());

        // 하나씩 퀘스트 하나 받기에 맡기고, 하나라도 받았는지 모은다
        bool claimedAny = false;
        foreach (string questId in questIds)
        {
            if (_claimQuestUseCase.Execute(questId))
            {
                claimedAny = true;
            }
        }

        return claimedAny;
    }
}
