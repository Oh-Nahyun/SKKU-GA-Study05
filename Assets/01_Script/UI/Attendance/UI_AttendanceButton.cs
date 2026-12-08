using System;
using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 누르면 출석 창을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        throw new NotImplementedException();
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }
}
