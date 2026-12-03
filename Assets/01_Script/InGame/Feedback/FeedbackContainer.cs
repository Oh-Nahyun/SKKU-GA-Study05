using UnityEngine;

// 자식에 붙은 IFeedback들을 모아 두었다가 한꺼번에 재생하는 컨테이너.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자기 자신과 자식에 붙은 피드백을 모두 모은다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모아 둔 피드백에 클릭 정보를 넘겨 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
