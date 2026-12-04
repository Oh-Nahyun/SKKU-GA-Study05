using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨·이름·설명·비용을 그리는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private Upgrade _upgrade;

    private void Start()
    {
        // 업그레이드 변경 이벤트를 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += Refresh;

        // 구매 버튼 클릭을 받는다.
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 현재 상태로 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void Refresh(Upgrade upgrade)
    {
        if (upgrade.Type != _upgradeType) return;

        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = upgrade.Spec.Name;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적는다.
        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();
    }

    private void OnBuyButtonClicked()
    {
        // 구매는 다음에 연결한다.
    }
}