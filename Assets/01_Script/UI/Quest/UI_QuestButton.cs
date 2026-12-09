using UnityEngine;
using UnityEngine.UI;

// HUD 퀘스트 버튼을 누르면 퀘스트 창을 열고, 받기 가능한 퀘스트가 있으면 RedDot을 켠다.
public class UI_QuestButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_QuestPopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼을 누르면 퀘스트 창을 연다
        _button.onClick.AddListener(_popup.Open);

        // 퀘스트가 바뀌면 RedDot을 다시 그린다
        QuestManager.Instance.OnQuestChanged += Refresh;

        // 처음 RedDot을 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_button != null && _popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }

        // 매니저가 남아 있으면 퀘스트 변경 구독을 해제한다
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 받기 가능한 퀘스트가 있을 때만 RedDot을 켠다
        _redDot.SetActive(QuestManager.Instance.HasClaimable);
    }
}
