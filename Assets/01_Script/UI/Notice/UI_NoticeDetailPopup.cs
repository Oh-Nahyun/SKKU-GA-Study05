using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 한 건의 태그·제목·내용을 보여 주고, 「목록으로」를 누르면 목록으로 돌아가는 상세 창 UI.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    // 반투명 배경까지 함께 켜고 끄도록 팝업 루트를 연결한다.
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _subjectText;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;

    private Action _onBackToList;

    private void Start()
    {
        // 「목록으로」와 닫기 버튼 클릭을 받는다
        _listButton.onClick.AddListener(OnListButtonClicked);
        _closeButton.onClick.AddListener(Close);

        // 처음에는 닫힌 상태로 둔다
        Close();
    }

    private void OnDestroy()
    {
        // 「목록으로」와 닫기 버튼 구독을 해제한다
        if (_listButton != null)
        {
            _listButton.onClick.RemoveListener(OnListButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    public void Open(Notice notice, Action onBackToList)
    {
        // 「목록으로」를 눌렀을 때 돌아갈 곳을 기억한다
        _onBackToList = onBackToList;

        // 종류 태그와 제목, 내용을 그린다
        _tag.Apply(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;

        // 창을 보여 주고 내용을 맨 위부터 보이게 한다
        _popupRoot.SetActive(true);
        _bodyScroll.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 창을 숨긴다
        _popupRoot.SetActive(false);
    }

    private void OnListButtonClicked()
    {
        // 상세 창을 닫고 목록으로 돌아간다
        Close();
        _onBackToList?.Invoke();
    }
}
