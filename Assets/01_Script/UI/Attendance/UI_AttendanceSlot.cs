using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나에 일차, 재화 아이콘, 금액을 그리는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    // Day 텍스트는 프리팹에서 Overflow가 Linked로 Amount와 묶여 있어, 둘째 줄이 Amount 자리에 보인다.
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        // 첫 줄에 일차, 둘째 줄에 금액과 재화 이름을 적는다
        _dayText.text = $"{day}일차\n+{reward} {GetCurrencyName(reward.Type)}".TrimEnd();

        // 재화 아이콘을 바꾸고, 아이콘이 없으면 숨긴다
        _coinImage.sprite = icon;
        _coinImage.enabled = icon != null;
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 골드와 젬만 이름을 적고, 다른 재화는 금액만 적는다
        switch (type)
        {
            case CurrencyType.Gold:
                return "골드";
            case CurrencyType.Gem:
                return "젬";
            default:
                return string.Empty;
        }
    }
}
