// 받기 가능한 퀘스트 하나의 보상을 먼저 지급하고 받은 상태로 바꾸는 시나리오.
public class ClaimQuestUseCase
{
    public bool CanExecute(string questId)
    {
        // 그 퀘스트가 받기 가능인지 퀘스트 매니저에 묻는다
        return QuestManager.Instance.Get(questId).State == QuestState.Claimable;
    }

    public bool Execute(string questId)
    {
        // 자정이 지났으면 먼저 초기화해, 어제 받기 가능이던 퀘스트의 보상이 나가지 않게 한다
        QuestManager.Instance.RefreshDay();

        // 실행 직전에 다시 받을 수 있는지 확인한다. 연타한 두 번째 호출은 여기서 멈춘다
        if (!CanExecute(questId))
        {
            return false;
        }

        // 보상을 먼저 지급한다. 그 뒤에 앱이 꺼져도 보상은 잃지 않는다
        Currency reward = QuestManager.Instance.Get(questId).Spec.ToReward();
        CurrencyManager.Instance.Add(reward);

        // 받은 상태로 바꾼다
        return QuestManager.Instance.TryClaim(questId);
    }
}
