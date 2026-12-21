using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류에 맞춰 태그의 그림과 글자(공지·이벤트·업데이트)를 바꾸는 UI. 목록 한 줄과 상세 창이 함께 쓴다.
public class UI_NoticeTag : MonoBehaviour
{
    private const string NoticeLabel = "공지";
    private const string EventLabel = "이벤트";
    private const string UpdateLabel = "업데이트";

    [Header("자식")]
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _label;

    [Header("종류별 그림")]
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Apply(NoticeType type)
    {
        // 종류마다 그림과 글자를 고른다
        switch (type)
        {
            case NoticeType.Event:
                ApplyLook(_eventSprite, EventLabel);
                break;
            case NoticeType.Update:
                ApplyLook(_updateSprite, UpdateLabel);
                break;
            default:
                ApplyLook(_noticeSprite, NoticeLabel);
                break;
        }
    }

    private void ApplyLook(Sprite sprite, string label)
    {
        // 고른 그림과 글자를 한꺼번에 바꾼다
        _image.sprite = sprite;
        _label.text = label;
    }
}
