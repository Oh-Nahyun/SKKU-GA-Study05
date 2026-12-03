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

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! (데미지 : {damage})");
        GameManager.Instance.AddGold(damage);

        // 맞았을 때의 피드백을 한꺼번에 재생한다
        _feedbackContainer.Play();

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
