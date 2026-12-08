using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나에 일차, 재화 아이콘, 금액을 그리는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        throw new NotImplementedException();
    }
}
