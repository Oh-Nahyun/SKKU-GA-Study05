using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄에 태그·제목·내용을 그리고, 누르면 그 공지를 알리는 UI.
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    private Notice _notice;
    private Action<Notice> _onClicked;

    private void Start()
    {
        // 줄을 누르면 맡은 공지를 알린다
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    public void Bind(Notice notice, Action<Notice> onClicked)
    {
        // 이 줄이 맡을 공지와 눌렀을 때 알릴 곳을 정한다
        _notice = notice;
        _onClicked = onClicked;

        // 종류 태그와 제목, 내용을 그린다
        _tag.Apply(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
    }

    private void OnButtonClicked()
    {
        // 맡은 공지가 없으면 아무것도 하지 않는다
        if (_notice == null)
        {
            return;
        }

        // 맡은 공지를 알린다
        _onClicked?.Invoke(_notice);
    }
}
