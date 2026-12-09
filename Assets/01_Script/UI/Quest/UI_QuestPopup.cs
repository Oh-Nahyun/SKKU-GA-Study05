using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 창을 열고 닫으며, 열 때 항목을 상태 순서로 놓고, 모두 받기 버튼을 다루는 UI.
public class UI_QuestPopup : MonoBehaviour
{
    // 반투명 배경까지 함께 켜고 끄도록 팝업 루트를 연결한다.
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimAllButton;

    // QuestList/Content 아래에 미리 놓아 둔 항목들. 퀘스트 수와 같아야 한다.
    [SerializeField] private UI_QuestItem[] _items;

    private readonly ClaimAllQuestsUseCase _claimAllUseCase = new ClaimAllQuestsUseCase();

    private void Start()
    {
        // 항목 수가 퀘스트 수와 다르면 무엇이 다른지 Console에 남긴다
        int questCount = QuestManager.Instance.Quests.Count;
        if (_items.Length != questCount)
        {
            Debug.LogError($"퀘스트 창의 항목 수({_items.Length})가 퀘스트 수({questCount})와 다릅니다. QuestList/Content 아래 UI_QuestItem 수를 맞춰 주세요.");
        }

        // 닫기 버튼과 모두 받기 버튼 클릭을 받는다
        _closeButton.onClick.AddListener(Close);
        _claimAllButton.onClick.AddListener(OnClaimAllButtonClicked);

        // 퀘스트가 바뀌면 열린 창의 모습만 다시 그린다
        QuestManager.Instance.OnQuestChanged += Refresh;

        // 처음에는 닫힌 상태로 둔다
        Close();
    }

    private void OnDestroy()
    {
        // 닫기 버튼과 모두 받기 버튼 구독을 해제한다
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        if (_claimAllButton != null)
        {
            _claimAllButton.onClick.RemoveListener(OnClaimAllButtonClicked);
        }

        // 매니저가 남아 있으면 퀘스트 변경 구독을 해제한다
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 화면에 보일 순서(받기 가능 → 진행 중 → 완료)를 매니저에 묻는다
        IReadOnlyList<Quest> order = QuestManager.Instance.GetDisplayOrder();

        // 그 순서대로 항목에 퀘스트를 맡기고 자리를 정한다. 열려 있는 동안에는 자리를 바꾸지 않는다
        int count = Mathf.Min(_items.Length, order.Count);
        for (int i = 0; i < count; i++)
        {
            _items[i].Bind(order[i].Id);
            _items[i].transform.SetSiblingIndex(i);
        }

        // 항목 모습과 모두 받기 버튼을 그린다
        Refresh();

        // 창을 보여 준다
        _popupRoot.SetActive(true);
    }

    public void Close()
    {
        // 창을 숨긴다
        _popupRoot.SetActive(false);
    }

    private void Refresh()
    {
        // 항목마다 맡은 퀘스트의 지금 모습을 그린다
        foreach (UI_QuestItem item in _items)
        {
            item.Refresh();
        }

        // 받을 것이 있을 때만 모두 받기를 누를 수 있다
        _claimAllButton.interactable = _claimAllUseCase.CanExecute();
    }

    private void OnClaimAllButtonClicked()
    {
        // 받기 가능한 퀘스트를 모두 받는 일을 유스케이스에 맡긴다. 화면은 매니저 이벤트로 다시 그린다
        _claimAllUseCase.Execute();
    }
}
