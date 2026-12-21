using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 공지 창을 열고 닫으며, 공지를 한 줄씩 늘어놓고 한 줄을 누르면 상세 창을 여는 UI. 불러오지 못하면 실패 문구를 보여 준다.
public class UI_NoticePopup : MonoBehaviour
{
    // 반투명 배경까지 함께 켜고 끄도록 팝업 루트를 연결한다.
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private Button _closeButton;
    [SerializeField] private ScrollRect _noticeList;
    [SerializeField] private Transform _content;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private void Start()
    {
        // 닫기 버튼 클릭을 받는다
        _closeButton.onClick.AddListener(Close);

        // 공지가 바뀌면 목록을 다시 그린다
        NoticeManager.Instance.OnNoticesChanged += Refresh;

        // 지금 가진 공지로 목록을 그리고, 처음에는 닫힌 상태로 둔다
        Refresh();
        Close();
    }

    private void OnDestroy()
    {
        // 닫기 버튼 구독을 해제한다
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 매니저가 남아 있으면 공지 변경 구독을 해제한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 창을 보여 주고 목록을 맨 위부터 보이게 한다
        _popupRoot.SetActive(true);
        _noticeList.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 창을 숨긴다
        _popupRoot.SetActive(false);
    }

    private void Refresh()
    {
        // 불러오지 못했으면 목록 대신 실패 문구를 보여 준다
        bool isFailed = NoticeManager.Instance.IsFailed;
        _errorText.SetActive(isFailed);
        _noticeList.gameObject.SetActive(!isFailed);

        // 전에 만든 줄을 모두 지운다
        foreach (UI_NoticeItem item in _items)
        {
            Destroy(item.gameObject);
        }

        _items.Clear();

        // 공지마다 줄을 하나씩 만들어 순서대로 붙인다
        foreach (Notice notice in NoticeManager.Instance.Notices)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.Bind(notice, OnItemClicked);
            _items.Add(item);
        }
    }

    private void OnItemClicked(Notice notice)
    {
        // 목록을 닫고 그 공지의 상세 창을 연다. 「목록으로」를 누르면 다시 목록을 연다
        Close();
        _detailPopup.Open(notice, Open);
    }
}
