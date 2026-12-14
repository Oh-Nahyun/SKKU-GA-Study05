using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 능력치 점수 막대 하나 (0~10점을 막대 길이와 숫자로 보여 주고, 차오르는 연출을 한다)
public class UI_StatBar : MonoBehaviour
{
    private const int MaxScore = 10;
    private const float FillDuration = 0.6f;

    [SerializeField] private Image _fillImage;
    [SerializeField] private TMP_Text _valueText;

    private Tween _fillTween;

    public void Show(int score, float delay)
    {
        // 1. 점수를 0~10으로 자르고 앞 연출을 멈춘다
        int clamped = Mathf.Clamp(score, 0, MaxScore);
        _fillTween?.Kill();

        // 2. 빈 막대에서 시작해, 기다렸다가 점수만큼 차오르며 숫자도 함께 센다
        SetFill(0f);
        _valueText.text = "0";
        _fillTween = DOVirtual.Float(0f, clamped, FillDuration, value =>
            {
                SetFill(value / MaxScore);
                _valueText.text = Mathf.RoundToInt(value).ToString();
            })
            .SetDelay(delay)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject);
    }

    public void Clear()
    {
        // 연출을 멈추고 막대를 비우고 숫자를 지운다
        _fillTween?.Kill();
        SetFill(0f);
        _valueText.text = "-";
    }

    private void SetFill(float ratio)
    {
        // 채움 막대의 오른쪽 끝을 트랙 너비의 비율 자리로 옮긴다
        RectTransform fill = _fillImage.rectTransform;
        fill.anchorMax = new Vector2(ratio, fill.anchorMax.y);
    }
}
