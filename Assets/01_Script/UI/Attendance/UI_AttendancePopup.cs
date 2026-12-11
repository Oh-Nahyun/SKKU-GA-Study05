using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 출석 창을 열고 닫으며 7칸에 보상과 받은 상태를 그리고, 수령 버튼으로 오늘 칸을 받는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string TomorrowMessage = "내일 다시 와 주세요";
    private const float EffectDuration = 1f;
    private const float ConfettiDropDistance = 300f;
    private const float GlowPulseScale = 0.5f;
    private const float RaysPulseScale = 0.3f;
    private const float SparklePulseScale = 0.6f;
    private const float SparkleFlickerCount = 3f;

    // 반투명 배경까지 함께 켜고 끄도록 자식 Window가 아니라 팝업 루트를 연결한다.
    [FormerlySerializedAs("_window")]
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    // 수령 연출에 쓰는 프리팹의 Confetti와 Slot7의 FxGlow·FxRays·FxSparkle. 모두 Image라 코드로 움직인다.
    [SerializeField] private Graphic _confetti;
    [SerializeField] private Graphic _fxGlow;
    [SerializeField] private Graphic _fxRays;
    [SerializeField] private Graphic _fxSparkle;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private string _readyMessage;
    private Graphic[] _effects;
    private Vector2[] _effectPositions;
    private Vector3[] _effectScales;
    private Quaternion[] _effectRotations;
    private Color[] _effectColors;
    private Coroutine _claimEffectRoutine;

    private void Start()
    {
        // 연출이 끝나면 되돌릴 수 있도록 연출 오브젝트의 처음 모양을 기억한다
        SaveEffectDefaults();

        // 받을 수 있을 때 보일 프리팹의 기본 문구를 기억한다
        _readyMessage = _messageText.text;

        // 닫기 버튼과 수령 버튼 클릭을 받는다
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석이 바뀌면 다시 그리고, 보상 테이블을 받으면 창을 열지 정한다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        AttendanceManager.Instance.OnRewardTableLoaded += OpenIfClaimable;

        // 처음에는 닫힌 상태로 둔다
        Close();

        // 보상 테이블을 이미 받았으면 바로 열지 정한다
        if (AttendanceManager.Instance.IsRewardTableLoaded)
        {
            OpenIfClaimable();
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
            AttendanceManager.Instance.OnRewardTableLoaded -= OpenIfClaimable;
        }
    }

    public void Open()
    {
        // 보상 테이블을 아직 받지 못했으면 칸을 그릴 수 없으므로 열지 않는다
        if (!AttendanceManager.Instance.IsRewardTableLoaded)
        {
            return;
        }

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

    private void OpenIfClaimable()
    {
        // 게임에 들어와 보상 테이블을 받았을 때 한 번, 오늘 받을 수 있으면 창을 저절로 연다
        if (AttendanceManager.Instance.CanClaimToday)
        {
            Open();
        }
    }

    public void Close()
    {
        // 재생 중인 연출을 멈추고 처음 모양으로 되돌린다
        StopClaimEffect();

        // 창을 숨긴다
        _popupRoot.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 오늘 칸 수령을 유스케이스에 맡긴다. 이미 받았으면 아무것도 바뀌지 않는다
        if (!_claimUseCase.Execute())
        {
            return;
        }

        // 받았을 때만 연출을 한 번 재생한다. 창은 열어 둔다
        StopClaimEffect();
        _claimEffectRoutine = StartCoroutine(PlayClaimEffect());
    }

    private IEnumerator PlayClaimEffect()
    {
        // 연출 시간 동안 매 프레임 진행도(0→1)에 맞춰 모양을 바꾼다
        float elapsed = 0f;
        while (elapsed < EffectDuration)
        {
            float progress = elapsed / EffectDuration;
            ApplyClaimEffect(progress);
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        // 끝나면 처음 모양으로 되돌린다
        _claimEffectRoutine = null;
        RestoreEffectDefaults();
    }

    private void ApplyClaimEffect(float progress)
    {
        // 커졌다가 돌아오는 정도(0→1→0)를 구한다
        float pulse = Mathf.Sin(progress * Mathf.PI);

        // Confetti는 위에서 떨어지며 나타난다
        SetEffect(0, Vector2.up * (ConfettiDropDistance * (1f - progress)), 1f, Quaternion.identity, progress);

        // FxGlow는 크게 부풀었다가 돌아온다
        SetEffect(1, Vector2.zero, 1f + GlowPulseScale * pulse, Quaternion.identity, 1f);

        // FxRays는 한 바퀴 돌며 조금 커졌다가 돌아온다
        SetEffect(2, Vector2.zero, 1f + RaysPulseScale * pulse, Quaternion.Euler(0f, 0f, -360f * progress), 1f);

        // FxSparkle은 커졌다가 돌아오며 반짝인다
        float flicker = 0.5f + 0.5f * Mathf.Cos(progress * SparkleFlickerCount * 2f * Mathf.PI);
        SetEffect(3, Vector2.zero, 1f + SparklePulseScale * pulse, Quaternion.identity, flicker);
    }

    private void SetEffect(int index, Vector2 offset, float scale, Quaternion rotation, float alpha)
    {
        // 처음 모양을 기준으로 위치·크기·회전·투명도를 바꾼다
        Graphic effect = _effects[index];
        effect.rectTransform.anchoredPosition = _effectPositions[index] + offset;
        effect.rectTransform.localScale = _effectScales[index] * scale;
        effect.rectTransform.localRotation = _effectRotations[index] * rotation;
        Color color = _effectColors[index];
        color.a *= alpha;
        effect.color = color;
    }

    private void StopClaimEffect()
    {
        // 재생 중이면 멈춘다
        if (_claimEffectRoutine != null)
        {
            StopCoroutine(_claimEffectRoutine);
            _claimEffectRoutine = null;
        }

        // 처음 모양으로 되돌린다
        RestoreEffectDefaults();
    }

    private void SaveEffectDefaults()
    {
        // 연출 순서(Confetti, FxGlow, FxRays, FxSparkle)대로 묶는다
        _effects = new[] { _confetti, _fxGlow, _fxRays, _fxSparkle };
        _effectPositions = new Vector2[_effects.Length];
        _effectScales = new Vector3[_effects.Length];
        _effectRotations = new Quaternion[_effects.Length];
        _effectColors = new Color[_effects.Length];

        // 하나씩 위치·크기·회전·색을 기억한다
        for (int i = 0; i < _effects.Length; i++)
        {
            _effectPositions[i] = _effects[i].rectTransform.anchoredPosition;
            _effectScales[i] = _effects[i].rectTransform.localScale;
            _effectRotations[i] = _effects[i].rectTransform.localRotation;
            _effectColors[i] = _effects[i].color;
        }
    }

    private void RestoreEffectDefaults()
    {
        // 기억하기 전이면 되돌릴 것이 없다
        if (_effects == null)
        {
            return;
        }

        // 하나씩 기억한 위치·크기·회전·색으로 되돌린다
        for (int i = 0; i < _effects.Length; i++)
        {
            _effects[i].rectTransform.anchoredPosition = _effectPositions[i];
            _effects[i].rectTransform.localScale = _effectScales[i];
            _effects[i].rectTransform.localRotation = _effectRotations[i];
            _effects[i].color = _effectColors[i];
        }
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
