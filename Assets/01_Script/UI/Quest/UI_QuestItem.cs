using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 항목 하나에 이름·진행도·보상을 그리고, 상태(진행 중·받기 가능·완료)에 맞는 모습과 받기 버튼을 다루는 UI.
public class UI_QuestItem : MonoBehaviour
{
    private const string InProgressLabel = "진행 중";
    private const string ClaimableLabel = "받기";
    private const string CompletedLabel = "완료";

    [Header("자식")]
    [SerializeField] private Image _background;
    [SerializeField] private Image _iconFrame;
    [SerializeField] private Image _rewardIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private Image _progressBackground;
    [SerializeField] private Image _progressFill;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Image _claimButtonImage;
    [SerializeField] private TextMeshProUGUI _claimButtonLabel;
    [SerializeField] private TextMeshProUGUI _rewardText;

    [Header("보상 아이콘")]
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    [Header("진행 중 모습")]
    [SerializeField] private Sprite _inProgressBackground;
    [SerializeField] private Sprite _inProgressButton;
    [SerializeField] private Sprite _inProgressFill;

    [Header("받기 가능 모습")]
    [SerializeField] private Sprite _claimableBackground;
    [SerializeField] private Sprite _claimableButton;
    [SerializeField] private Sprite _claimableFill;

    [Header("완료 모습")]
    [SerializeField] private Sprite _completedBackground;
    [SerializeField] private Sprite _completedButton;
    [SerializeField] private Sprite _completedFill;
    [SerializeField] private Sprite _completedProgressBackground;
    [SerializeField] private Sprite _completedIconFrame;

    private readonly ClaimQuestUseCase _claimUseCase = new ClaimQuestUseCase();
    private string _questId;
    private Sprite _defaultProgressBackground;
    private Sprite _defaultIconFrame;

    private void Awake()
    {
        // 진행 중·받기 가능일 때 쓸 진행 막대 배경과 아이콘 틀은 프리팹의 기본 모습을 기억해 둔다
        _defaultProgressBackground = _progressBackground.sprite;
        _defaultIconFrame = _iconFrame.sprite;
    }

    private void Start()
    {
        // 받기 버튼 클릭을 받는다
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
    }

    private void OnDestroy()
    {
        // 받기 버튼 구독을 해제한다
        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        }
    }

    public void Bind(string questId)
    {
        // 이 항목이 그릴 퀘스트를 정하고 바로 그린다
        _questId = questId;
        Refresh();
    }

    public void Refresh()
    {
        // 맡은 퀘스트가 없으면 그리지 않는다
        if (string.IsNullOrEmpty(_questId))
        {
            return;
        }

        // 퀘스트의 이름과 보상을 그린다
        Quest quest = QuestManager.Instance.Get(_questId);
        _nameText.text = quest.Spec.Name;
        _rewardIcon.sprite = GetIcon(quest.Spec.RewardType);
        _rewardText.text = $"+{FormatNumber(quest.Spec.RewardAmount)}";

        // 진행도는 목표를 넘지 않게 버림한 정수를 쉼표와 함께 적고, 막대는 그 비율로 채운다
        double shown = Math.Floor(Math.Min(quest.Progress, quest.Target));
        _progressText.text = $"{FormatNumber(shown)} / {FormatNumber(quest.Target)}";
        _progressBar.value = (float)(quest.Progress / quest.Target);

        // 상태에 맞는 모습과 받기 버튼을 그린다
        ApplyState(quest.State);
    }

    private void ApplyState(QuestState state)
    {
        // 상태마다 배경·버튼·채움 스프라이트와 버튼 글자를 고른다
        switch (state)
        {
            case QuestState.Claimable:
                ApplyLook(_claimableBackground, _claimableButton, _claimableFill, _defaultProgressBackground, _defaultIconFrame, ClaimableLabel);
                break;
            case QuestState.Completed:
                ApplyLook(_completedBackground, _completedButton, _completedFill, _completedProgressBackground, _completedIconFrame, CompletedLabel);
                break;
            default:
                ApplyLook(_inProgressBackground, _inProgressButton, _inProgressFill, _defaultProgressBackground, _defaultIconFrame, InProgressLabel);
                break;
        }

        // 받기 가능일 때만 버튼이 반응한다. 스프라이트 교체 방식이라 눌리지 않아도 모습은 그대로다
        _claimButton.interactable = state == QuestState.Claimable;
    }

    private void ApplyLook(Sprite background, Sprite button, Sprite fill, Sprite progressBackground, Sprite iconFrame, string label)
    {
        // 고른 스프라이트와 글자를 한꺼번에 바꾼다
        _background.sprite = background;
        _claimButtonImage.sprite = button;
        _progressFill.sprite = fill;
        _progressBackground.sprite = progressBackground;
        _iconFrame.sprite = iconFrame;
        _claimButtonLabel.text = label;
    }

    private void OnClaimButtonClicked()
    {
        // 맡은 퀘스트가 없으면 아무것도 하지 않는다
        if (string.IsNullOrEmpty(_questId))
        {
            return;
        }

        // 보상 받기를 유스케이스에 맡긴다. 화면은 매니저 이벤트로 다시 그린다
        _claimUseCase.Execute(_questId);
    }

    private Sprite GetIcon(CurrencyType type)
    {
        // 골드와 젬만 아이콘이 있다
        switch (type)
        {
            case CurrencyType.Gold:
                return _goldIcon;
            case CurrencyType.Gem:
                return _gemIcon;
            default:
                return null;
        }
    }

    private static string FormatNumber(double value)
    {
        // 천 단위 쉼표를 넣은 정수로 적는다(예: 12,345)
        return value.ToString("N0", CultureInfo.InvariantCulture);
    }
}
