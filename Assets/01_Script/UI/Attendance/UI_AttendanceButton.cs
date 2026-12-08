using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 누르면 출석 창을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 출석 창을 연다
        _button.onClick.AddListener(_popup.Open);
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_button != null && _popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }
    }
}
