using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나에 일차, 재화 아이콘, 금액과 받은 칸·오늘 칸 표시를 그리는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    // Day 텍스트는 프리팹에서 Overflow가 Linked로 Amount와 묶여 있어, 둘째 줄이 Amount 자리에 보인다.
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;

    // 재화마다 어떤 아이콘과 이름을 쓸지는 UI_AttendancePopup이 정해서 넘긴다.
    public void SetReward(int day, Currency reward, Sprite icon, string currencyName)
    {
        // 첫 줄에 일차, 둘째 줄에 금액과 재화 이름을 적는다. 이름이 없으면 끝 공백을 지운다
        _dayText.text = $"{day}일차\n+{reward} {currencyName}".TrimEnd();

        // 재화 아이콘을 바꾸고, 아이콘이 없으면 숨긴다
        _coinImage.sprite = icon;
        _coinImage.enabled = icon != null;
    }

    public void SetState(bool isClaimed, bool isToday)
    {
        // 받은 칸이면 체크와 덮개를 켠다
        _check.SetActive(isClaimed);
        _doneCover.SetActive(isClaimed);

        // 오늘 받을 칸이면 강조와 준비 배경을 켠다
        _highlight.SetActive(isToday);
        _readyBg.SetActive(isToday);
    }
}
