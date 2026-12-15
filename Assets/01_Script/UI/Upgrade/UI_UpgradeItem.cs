using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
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
    [FormerlySerializedAs("_upgradeButton")]
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        // 업그레이드 변경 이벤트를 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += Refresh;

        // 재화가 바뀌면 살 수 있는지 다시 그리도록 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 구매 버튼 클릭을 받는다.
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 현재 상태로 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다.
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= Refresh;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }

    private void OnCurrencyChanged()
    {
        // 재화가 바뀌면 이 항목의 업그레이드로 다시 그린다.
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

        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }

    private void OnBuyButtonClicked()
    {
        //Debug.Log("구매 버튼 클릭!");

        _purchaseUpgradeUseCase.Execute(_upgradeType);
    }
}