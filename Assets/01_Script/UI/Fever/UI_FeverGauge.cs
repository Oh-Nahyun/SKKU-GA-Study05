using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 매니저의 게이지 비율, 정수 %, 피버 여부를 Fill, Percent, Fill 스프라이트, Banner에 그리는 UI.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private void Start()
    {
        // 피버가 바뀌면 다시 그린다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 처음 상태를 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        FeverManager feverManager = FeverManager.Instance;

        // 게이지 비율과 정수 %를 그린다
        _fill.fillAmount = feverManager.GaugeRatio;
        _percent.text = $"{feverManager.GaugePercent}%";

        // 피버 중이면 피버 스프라이트와 배너를, 아니면 기본 스프라이트를 보인다
        bool isActive = feverManager.IsActive;
        _fill.sprite = isActive ? _feverFillSprite : _normalFillSprite;
        _banner.SetActive(isActive);
    }
}
