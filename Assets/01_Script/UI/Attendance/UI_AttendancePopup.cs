using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 출석 창을 열고 닫으며 7칸에 보상과 받은 상태를 그리고, 수령 버튼으로 오늘 칸을 받는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string TomorrowMessage = "내일 다시 와 주세요";

    // 반투명 배경까지 함께 켜고 끄도록 자식 Window가 아니라 팝업 루트를 연결한다.
    [FormerlySerializedAs("_window")]
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private string _readyMessage;

    private void Start()
    {
        // 받을 수 있을 때 보일 프리팹의 기본 문구를 기억한다
        _readyMessage = _messageText.text;

        // 닫기 버튼과 수령 버튼 클릭을 받는다
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석이 바뀌면 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;

        // 처음에는 닫힌 상태로 둔다
        Close();

        // 게임에 들어올 때 한 번만, 오늘 받을 수 있으면 창을 저절로 연다
        if (AttendanceManager.Instance.CanClaimToday)
        {
            Open();
        }
    }

    private void OnDestroy()
    {
        // 닫기 버튼과 수령 버튼 구독을 해제한다
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        }

        // 매니저가 남아 있으면 출석 변경 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 칸마다 그 일차의 보상과 재화 아이콘을 그린다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = AttendanceManager.Instance.GetReward(day);
            _slots[i].SetReward(day, reward, GetIcon(reward.Type), GetCurrencyName(reward.Type));
        }

        // 칸 상태와 수령 버튼, 안내 문구를 그린다
        Refresh();

        // 창을 보여 준다
        _popupRoot.SetActive(true);
    }

    public void Close()
    {
        // 창을 숨긴다
        _popupRoot.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 오늘 칸 수령을 유스케이스에 맡긴다. 이미 받았으면 아무것도 바뀌지 않는다
        _claimUseCase.Execute();
    }

    private void Refresh()
    {
        // 칸마다 받은 칸인지, 오늘 받을 칸인지 그린다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            _slots[i].SetState(AttendanceManager.Instance.IsClaimed(day), AttendanceManager.Instance.IsToday(day));
        }

        // 오늘 받을 수 있을 때만 수령 버튼을 누를 수 있다
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;

        // 받을 수 있으면 기본 문구를, 아니면 내일 오라는 문구를 보여 준다
        _messageText.text = canClaim ? _readyMessage : TomorrowMessage;
    }

    private Sprite GetIcon(CurrencyType type)
    {
        // 골드와 젬만 아이콘이 있고, 다른 재화는 아이콘 없이 둔다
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
