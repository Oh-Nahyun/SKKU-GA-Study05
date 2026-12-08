using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 누르면 출석 창을 열고, 오늘 받을 수 있으면 RedDot을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    private const float CheckInterval = 1f;

    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private float _checkTimer;

    private void Start()
    {
        // 버튼을 누르면 출석 창을 연다
        _button.onClick.AddListener(_popup.Open);

        // 출석이 바뀌면 바로 RedDot을 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;

        // 처음 RedDot을 그린다
        Refresh();
    }

    private void Update()
    {
        // 1초가 지날 때까지 기다린다
        _checkTimer += Time.unscaledDeltaTime;
        if (_checkTimer < CheckInterval)
        {
            return;
        }

        // 타이머를 되돌리고, 자정을 넘겼을 수 있으니 받을 수 있는지 다시 확인한다
        _checkTimer = 0f;
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_button != null && _popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }

        // 매니저가 남아 있으면 출석 변경 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 RedDot을 켠다
        _redDot.SetActive(AttendanceManager.Instance.CanClaimToday);
    }
}
