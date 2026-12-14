using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 타이틀 화면: 로고와 무작위 챔피언 그림 카드를 보여 주고, 목록이 준비되면 시작 버튼으로 도감을 연다
public class UI_Title : MonoBehaviour
{
    [Header("도감 (목록 준비 알림을 받고, 시작하면 등장 연출을 부른다)")]
    [SerializeField] private UI_ChampionDex _dex;

    [Header("화면")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RawImage _backgroundArt;
    [SerializeField] private RawImage[] _cards;
    [SerializeField] private RectTransform _logo;
    [SerializeField] private TMP_Text _subtitleText;
    [SerializeField] private TMP_Text _versionText;
    [SerializeField] private Image _flash;

    [Header("시작 버튼")]
    [SerializeField] private Button _startButton;
    [SerializeField] private TMP_Text _startLabel;
    [SerializeField] private RectTransform _shine;

    private readonly DataDragonApi _api = new DataDragonApi();
    private readonly List<Texture2D> _textures = new List<Texture2D>();

    // 카드가 날아와 멈출 자리와 기울기 (씬에 놓아 둔 값)
    private Vector2[] _cardPositions;
    private Vector3[] _cardRotations;
    private Vector2 _logoPosition;
    private bool _isReady;
    private bool _isStarting;

    private void Awake()
    {
        // 1. 카드와 로고가 돌아갈 자리를 기억한다
        _cardPositions = _cards.Select(card => card.rectTransform.anchoredPosition).ToArray();
        _cardRotations = _cards.Select(card => card.rectTransform.localEulerAngles).ToArray();
        _logoPosition = _logo.anchoredPosition;

        // 2. 그림이 오기 전에는 카드와 배경을 숨기고 시작 버튼을 막는다
        foreach (RawImage card in _cards)
        {
            card.gameObject.SetActive(false);
        }

        _backgroundArt.color = new Color(1f, 1f, 1f, 0f);
        _flash.color = new Color(1f, 1f, 1f, 0f);
        _flash.raycastTarget = false;
        SetStartButton(false, "불러오는 중...");
        _versionText.text = string.Empty;
    }

    private void Start()
    {
        // 1. 도감의 목록 준비 알림을 구독하고 시작 버튼을 연결한다
        _dex.OnChampionListLoaded += OnChampionListLoaded;
        _dex.OnChampionListFailed += OnChampionListFailed;
        _startButton.onClick.AddListener(OnStartClicked);

        // 2. 로고와 부제목 등장 연출을 시작한다
        PlayIntro();
    }

    private void OnDestroy()
    {
        // 구독과 버튼 연결을 해제하고 받아 둔 그림을 지운다
        if (_dex != null)
        {
            _dex.OnChampionListLoaded -= OnChampionListLoaded;
            _dex.OnChampionListFailed -= OnChampionListFailed;
        }

        _startButton.onClick.RemoveListener(OnStartClicked);
        foreach (Texture2D texture in _textures)
        {
            Destroy(texture);
        }
    }

    private void PlayIntro()
    {
        // 1. 로고가 크게 떨어지듯 나타났다가 자리를 잡는다
        _logo.localScale = Vector3.one * 1.5f;
        CanvasGroup logoGroup = _logo.GetComponent<CanvasGroup>();
        logoGroup.alpha = 0f;
        Sequence intro = DOTween.Sequence().SetLink(gameObject);
        intro.Append(_logo.DOScale(1f, 0.6f).SetEase(Ease.OutBack, 2f));
        intro.Join(logoGroup.DOFade(1f, 0.35f));

        // 2. 부제목이 이어서 나타난다
        _subtitleText.alpha = 0f;
        intro.Append(_subtitleText.DOFade(1f, 0.4f));

        // 3. 그 뒤로 로고가 위아래로 천천히 떠다닌다
        intro.OnComplete(() =>
            _logo.DOAnchorPosY(_logoPosition.y + 18f, 2.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));
    }

    private void OnChampionListLoaded(string version, IReadOnlyDictionary<string, ChampionDTO> champions)
    {
        // 1. 버전과 챔피언 수를 쓰고 시작 버튼을 연다
        _isReady = true;
        _versionText.text = $"버전 {version}  ·  챔피언 {champions.Count}명";
        SetStartButton(true, "도감 열기");
        PlayStartButtonIdle();

        // 2. 무작위 챔피언 그림으로 배경과 카드를 채운다
        string[] picks = champions.Keys.OrderBy(_ => UnityEngine.Random.value).Take(_cards.Length + 1).ToArray();
        LoadArts(picks);
    }

    private void OnChampionListFailed(string message)
    {
        // 실패 이유를 보여 주고 버튼을 다시 시도로 바꾼다
        _isReady = false;
        _versionText.text = message;
        SetStartButton(true, "다시 시도");
    }

    private async void LoadArts(string[] championIds)
    {
        // 1. 배경 하나와 카드 여러 장의 그림을 한꺼번에 요청한다
        Task<Texture2D>[] tasks = championIds.Select(LoadArtOrNullAsync).ToArray();
        Texture2D[] arts = await Task.WhenAll(tasks);

        // 2. 기다리는 동안 화면이 사라졌거나 이미 시작했으면 그림만 지운다
        _textures.AddRange(arts.Where(art => art != null));
        if (this == null || _isStarting)
        {
            return;
        }

        // 3. 첫 그림은 어둡게 깔리는 배경이 되어 천천히 확대된다
        if (arts[0] != null)
        {
            _backgroundArt.texture = arts[0];
            _backgroundArt.DOFade(1f, 1.2f).SetLink(gameObject);
            _backgroundArt.rectTransform.DOScale(1.12f, 18f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        // 4. 나머지 그림은 카드가 되어 아래에서 차례로 날아온다
        for (int i = 0; i < _cards.Length; i++)
        {
            if (arts[i + 1] != null)
            {
                FlyInCard(i, arts[i + 1], i * 0.12f);
            }
        }
    }

    private async Task<Texture2D> LoadArtOrNullAsync(string championId)
    {
        // 그림 하나를 못 받아도 타이틀은 계속 보이도록 빈 칸(null)으로 둔다
        try
        {
            return await _api.LoadLoadingArtAsync(championId);
        }
        catch (Exception exception)
        {
            Debug.LogWarning(exception.Message);
            return null;
        }
    }

    private void FlyInCard(int index, Texture2D art, float delay)
    {
        // 1. 화면 아래, 반대로 기운 자리에서 시작한다
        RawImage card = _cards[index];
        RectTransform rt = card.rectTransform;
        card.texture = art;
        card.gameObject.SetActive(true);
        rt.anchoredPosition = _cardPositions[index] + new Vector2(0f, -900f);
        rt.localEulerAngles = -_cardRotations[index];

        // 2. 제자리로 튕기며 날아오고 기울기를 되찾는다
        rt.DOAnchorPos(_cardPositions[index], 0.7f).SetDelay(delay).SetEase(Ease.OutBack, 1.2f).SetLink(card.gameObject);
        rt.DOLocalRotate(_cardRotations[index], 0.7f).SetDelay(delay).SetEase(Ease.OutBack).SetLink(card.gameObject);

        // 3. 자리를 잡은 뒤에는 카드마다 다른 박자로 살짝 떠다닌다
        rt.DOAnchorPosY(_cardPositions[index].y + 14f, 1.6f + index * 0.3f)
            .SetDelay(delay + 0.7f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(card.gameObject);
    }

    private void PlayStartButtonIdle()
    {
        // 1. 버튼이 톡 튀어나온 뒤 숨 쉬듯 커졌다 작아진다
        Transform button = _startButton.transform;
        button.DOKill();
        button.localScale = Vector3.one * 0.6f;
        button.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 3f).SetLink(gameObject)
            .OnComplete(() => button.DOScale(1.05f, 0.9f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));

        // 2. 빛줄기가 버튼 위를 주기적으로 훑고 지나간다
        float width = ((RectTransform)_startButton.transform).rect.width;
        _shine.DOKill();
        _shine.anchoredPosition = new Vector2(-width, 0f);
        _shine.DOAnchorPosX(width, 0.7f).SetEase(Ease.InOutQuad).SetDelay(1.4f).SetLoops(-1, LoopType.Restart).SetLink(gameObject);
    }

    private void OnStartClicked()
    {
        // 1. 목록을 못 받았으면 다시 받아 본다
        if (!_isReady)
        {
            SetStartButton(false, "불러오는 중...");
            _versionText.text = string.Empty;
            _dex.ReloadChampionList();
            return;
        }

        // 2. 두 번 눌리지 않게 막고 시작 연출을 한다
        if (_isStarting)
        {
            return;
        }

        _isStarting = true;
        _startButton.interactable = false;
        PlayOutro();
    }

    private void PlayOutro()
    {
        // 1. 화면이 하얗게 번쩍인다
        _flash.DOKill();
        Sequence outro = DOTween.Sequence().SetLink(gameObject);
        outro.Insert(0f, _flash.DOFade(0.7f, 0.08f));
        outro.Insert(0.08f, _flash.DOFade(0f, 0.35f));

        // 2. 카드는 좌우와 위로 흩어지고, 로고는 커지며, 타이틀 전체가 사라진다
        for (int i = 0; i < _cards.Length; i++)
        {
            float side = i - (_cards.Length - 1) * 0.5f;
            RectTransform card = _cards[i].rectTransform;
            card.DOKill();
            outro.Insert(0f, card.DOAnchorPos(card.anchoredPosition + new Vector2(side * 900f, 400f), 0.45f).SetEase(Ease.InBack));
        }

        _logo.DOKill();
        outro.Insert(0f, _logo.DOScale(1.3f, 0.45f).SetEase(Ease.InQuad));
        outro.Insert(0.1f, _canvasGroup.DOFade(0f, 0.45f));

        // 3. 도감이 등장하기 시작하고, 다 사라지면 타이틀을 끈다
        outro.InsertCallback(0.2f, () => _dex.PlayEnter());
        outro.OnComplete(() => gameObject.SetActive(false));
    }

    private void SetStartButton(bool interactable, string label)
    {
        // 버튼을 열거나 막고 글자를 바꾼다
        _startButton.interactable = interactable;
        _startLabel.text = label;
    }
}
