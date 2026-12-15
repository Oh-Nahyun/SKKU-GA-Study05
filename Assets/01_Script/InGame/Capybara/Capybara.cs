using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    // 카피바라를 때리는 방법
    // 1. 사용자 : 마우스 클릭
    // 2. 오리 : 자동 클릭
    // 3. 스페이스바 : 클릭
    // 그리고 이 모든 것은 상호작용에 의해서 이루어지는데

    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 피드백 컨테이너를 찾아 둔다
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 때린 순간의 피버 배율을 곱해 이번 타격의 정보를 하나로 묶는다
        ClickInfo clickInfo = new ClickInfo(damage * FeverManager.Instance.DamageMultiplier, hitPosition, clickType);

        // 대미지만큼 골드를 더한다
        //Debug.Log($"카피바라를 때렸다! (데미지 : {clickInfo.Damage})");
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));

        // 때려서 번 골드를 퀘스트에 보고한다(직접 누르기와 오리 자동 공격 모두, 피버 배율 포함)
        QuestManager.Instance.Report(QuestGoalType.GoldEarned, clickInfo.Damage);

        // 직접 누른 클릭만 피버 게이지를 채우고 누르기 퀘스트에 보고한다
        if (clickType == ClickType.Manul)
        {
            FeverManager.Instance.Charge();
            QuestManager.Instance.Report(QuestGoalType.CapybaraTap, 1);
        }

        // 맞았을 때의 피드백에 클릭 정보를 넘겨 한꺼번에 재생한다
        _feedbackContainer.PlayAll(clickInfo);

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
