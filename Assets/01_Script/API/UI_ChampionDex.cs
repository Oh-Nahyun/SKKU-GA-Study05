using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ChampionDex : MonoBehaviour
{
    private static readonly Color SelectedTabColor = new Color32(200, 170, 110, 255);
    private static readonly Color SelectedTabTextColor = new Color32(10, 20, 40, 255);
    private static readonly Color TabColor = new Color32(20, 34, 60, 255);
    private static readonly Color TabTextColor = new Color32(160, 170, 190, 255);
    private static readonly Color ErrorColor = new Color32(235, 110, 100, 255);
    private const float TabFadeDuration = 0.25f;
    private const float TabSlideDistance = 30f;

    [Header("입력")]
    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private Button _searchButton;

    [Header("결과")]
    [SerializeField] private UI_SkinViewer _skinViewer;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _infoText;
    [SerializeField] private TMP_Text _loreText;
    [SerializeField] private ScrollRect _loreScroll;
    [SerializeField] private TMP_Text _statusText;

    [Header("탭 (버튼과 패널은 같은 순서)")]
    [SerializeField] private Button[] _tabButtons;
    [SerializeField] private GameObject[] _tabPanels;
    [SerializeField] private UI_SkillPanel _skillPanel;
    [SerializeField] private UI_StatPanel _statPanel;

    [Header("등장 연출 (도감 화면 전체를 담은 묶음)")]
    [SerializeField] private CanvasGroup _contentGroup;
    [SerializeField] private RectTransform _titleText;

    // 챔피언 목록을 받았을 때(버전, 목록)와 받지 못했을 때(이유) 알린다
    public event Action<string, IReadOnlyDictionary<string, ChampionDTO>> OnChampionListLoaded;
    public event Action<string> OnChampionListFailed;

    private readonly DataDragonApi _api = new DataDragonApi();
    private int _selectedTab;
    private string _version;
    private Dictionary<string, ChampionDTO> _champions;
    private int _searchId;

    // 연출이 끝나면 돌아갈 안내 문구 색과 탭 패널 자리
    private Color _statusBaseColor;
    private Vector2 _panelBasePosition;

    private void Start()
    {
        _statusBaseColor = _statusText.color;
        _panelBasePosition = ((RectTransform)_tabPanels[0].transform).anchoredPosition;

        _searchButton.onClick.AddListener(OnSearchClicked);
        _searchInput.onSubmit.AddListener(OnSearchSubmitted);

        // 탭 버튼마다 자기 번호의 패널을 열도록 연결하고 첫 탭을 연다
        for (int i = 0; i < _tabButtons.Length; i++)
        {
            int index = i;
            _tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }

        SelectTab(0);

        ClearResult();
        LoadChampionList();
    }

    private void OnDestroy()
    {
        _searchButton.onClick.RemoveListener(OnSearchClicked);
        _searchInput.onSubmit.RemoveListener(OnSearchSubmitted);

        foreach (Button tabButton in _tabButtons)
        {
            tabButton.onClick.RemoveAllListeners();
        }
    }

    private async void LoadChampionList()
    {
        _searchButton.interactable = false;
        ShowLoading("챔피언 목록을 불러오는 중...");

        string message;
        bool failed = false;
        try
        {
            _version = await _api.LoadLatestVersionAsync();
            _champions = await _api.LoadChampionListAsync(_version);
            message = $"챔피언 {_champions.Count}명 (버전 {_version}) · 이름을 검색하세요";
        }
        catch (Exception exception)
        {
            message = exception.Message;
            failed = true;
        }

        if (this == null)
        {
            return;
        }

        if (failed)
        {
            ShowError(message, false);
            OnChampionListFailed?.Invoke(message);
        }
        else
        {
            ShowStatus(message);
            OnChampionListLoaded?.Invoke(_version, _champions);
        }

        _searchButton.interactable = _champions != null;
    }

    public void ReloadChampionList()
    {
        // 목록을 못 받았을 때 다시 받아 본다
        LoadChampionList();
    }

    public void PlayEnter()
    {
        // 1. 도감 화면 전체가 살짝 작고 투명한 상태에서 튕기며 나타난다
        _contentGroup.DOKill();
        _contentGroup.transform.DOKill();
        _contentGroup.alpha = 0f;
        _contentGroup.transform.localScale = Vector3.one * 0.94f;
        _contentGroup.DOFade(1f, 0.4f).SetLink(gameObject);
        _contentGroup.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack, 2f).SetLink(gameObject);

        // 2. 제목이 한 번 튀고, 지금 탭 패널도 다시 떠오른다
        _titleText.DOKill(true);
        _titleText.DOPunchScale(Vector3.one * 0.15f, 0.4f, 6, 0.6f).SetDelay(0.25f).SetLink(gameObject);
        SelectTab(_selectedTab);
    }

    private void OnSearchClicked()
    {
        Search(_searchInput.text);
    }

    private void OnSearchSubmitted(string text)
    {
        Search(text);
    }

    private async void Search(string query)
    {
        if (_champions == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            ShowError("챔피언 이름을 입력하세요", true);
            return;
        }

        ChampionDTO found = FindChampion(query);
        if (found == null)
        {
            ClearResult();
            ShowError($"'{query.Trim()}' 챔피언을 찾을 수 없습니다", true);
            return;
        }

        int searchId = ++_searchId;
        ShowLoading($"{found.name} 정보를 불러오는 중...");

        ChampionDTO champion;
        Texture2D splash;
        Texture2D[] icons;
        try
        {
            // 상세 정보를 받은 뒤 스플래시와 스킬 아이콘 다섯 개를 함께 받는다
            champion = await _api.LoadChampionAsync(_version, found.id);
            Task<Texture2D> splashTask = _api.LoadSplashAsync(found.id);
            Task<Texture2D[]> iconsTask = LoadSkillIconsAsync(champion);
            splash = await splashTask;
            icons = await iconsTask;
        }
        catch (Exception exception)
        {
            if (this != null && searchId == _searchId)
            {
                ShowError(exception.Message, false);
            }

            return;
        }

        if (this == null || searchId != _searchId)
        {
            // 늦게 온 결과의 텍스처는 쓰지 않으므로 지운다
            Destroy(splash);
            foreach (Texture2D icon in icons)
            {
                if (icon != null)
                {
                    Destroy(icon);
                }
            }

            return;
        }

        ShowChampion(champion, splash, icons);
        ShowStatus(string.Empty);
    }

    private async Task<Texture2D[]> LoadSkillIconsAsync(ChampionDTO champion)
    {
        // 1. 패시브와 Q·W·E·R 아이콘 요청을 한꺼번에 보낸다
        var tasks = new Task<Texture2D>[champion.spells.Count + 1];
        tasks[0] = LoadIconOrNullAsync(_api.LoadPassiveIconAsync(_version, champion.passive.image.full));
        for (int i = 0; i < champion.spells.Count; i++)
        {
            tasks[i + 1] = LoadIconOrNullAsync(_api.LoadSpellIconAsync(_version, champion.spells[i].image.full));
        }

        // 2. 모두 올 때까지 기다려 순서대로 돌려준다
        return await Task.WhenAll(tasks);
    }

    private static async Task<Texture2D> LoadIconOrNullAsync(Task<Texture2D> iconTask)
    {
        // 아이콘 하나를 못 받아도 검색 전체가 실패하지 않도록 빈 칸(null)으로 둔다
        try
        {
            return await iconTask;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(exception.Message);
            return null;
        }
    }

    private ChampionDTO FindChampion(string query)
    {
        string key = Normalize(query);

        foreach (ChampionDTO champion in _champions.Values)
        {
            if (Normalize(champion.name) == key || Normalize(champion.id) == key)
            {
                return champion;
            }
        }

        return null;
    }

    private static string Normalize(string text)
    {
        // 띄어쓰기를 지우고 소문자로 바꾼다 ("미스 포츈" → "미스포츈", "Ahri" → "ahri")
        return text.Replace(" ", string.Empty).Trim().ToLowerInvariant();
    }

    private void ShowChampion(ChampionDTO champion, Texture2D splash, Texture2D[] icons)
    {
        _nameText.text = $"{champion.name}\n<size=60%>{champion.title}</size>";

        string tags = champion.tags != null ? string.Join(" · ", champion.tags.ConvertAll(ToKoreanRole)) : "-";
        // 자원이 있는 챔피언만 역할 옆에 자원 이름(마나, 기력 등)을 붙인다
        bool hasResource = !string.IsNullOrEmpty(champion.partype) && champion.stats.mp > 0f;
        string resource = hasResource ? $"  <color=#8C96AA>·  {champion.partype}</color>" : string.Empty;
        _infoText.text = $"{tags}{resource}\n<size=75%><color=#8C96AA>No.{champion.key}  {champion.id}</color></size>";

        _loreText.text = string.IsNullOrEmpty(champion.lore) ? champion.blurb : champion.lore;

        _loreScroll.StopMovement();
        _loreScroll.content.anchoredPosition = Vector2.zero;

        // 스킨 넘기기, 스킬 탭, 능력치 탭을 채운다
        _skinViewer.Show(_api, champion, splash);
        _skillPanel.Show(champion, icons);
        _statPanel.Show(champion);

        // 이름은 튕기며 커지고, 정보 줄은 조금 늦게 나타난다
        PopIn(_nameText, 0f);
        PopIn(_infoText, 0.08f);
    }

    private void PopIn(TMP_Text text, float delay)
    {
        // 작고 투명하게 시작해 제 크기로 튕기며 나타난다
        text.transform.DOKill();
        text.DOKill();
        text.transform.localScale = Vector3.one * 0.85f;
        text.alpha = 0f;
        text.transform.DOScale(1f, 0.4f).SetDelay(delay).SetEase(Ease.OutBack, 3f).SetLink(gameObject);
        text.DOFade(1f, 0.25f).SetDelay(delay).SetLink(gameObject);
    }

    private void SelectTab(int index)
    {
        // 1. 고른 탭의 패널만 켜고, 버튼 색은 부드럽게 바꾼다
        _selectedTab = index;
        for (int i = 0; i < _tabButtons.Length; i++)
        {
            bool selected = i == index;
            _tabPanels[i].SetActive(selected);
            _tabButtons[i].image.DOColor(selected ? SelectedTabColor : TabColor, 0.15f).SetLink(gameObject);
            _tabButtons[i].GetComponentInChildren<TMP_Text>().DOColor(selected ? SelectedTabTextColor : TabTextColor, 0.15f).SetLink(gameObject);
        }

        // 2. 새로 연 패널은 조금 아래에서 떠오르며 나타난다
        RectTransform panel = (RectTransform)_tabPanels[index].transform;
        panel.DOKill();
        panel.anchoredPosition = _panelBasePosition - new Vector2(0f, TabSlideDistance);
        panel.DOAnchorPos(_panelBasePosition, TabFadeDuration).SetEase(Ease.OutCubic).SetLink(panel.gameObject);

        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.DOKill();
            group.alpha = 0f;
            group.DOFade(1f, TabFadeDuration).SetLink(panel.gameObject);
        }
    }

    private void ShowStatus(string message)
    {
        // 깜빡임과 색 연출을 멈추고 평소 색으로 문구를 쓴다
        _statusText.DOKill();
        _statusText.color = _statusBaseColor;
        _statusText.text = message;
    }

    private void ShowLoading(string message)
    {
        // 불러오는 동안 문구가 천천히 깜빡인다
        ShowStatus(message);
        _statusText.DOFade(0.35f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    private void ShowError(string message, bool shakeInput)
    {
        // 1. 문구를 빨갛게 띄웠다가 평소 색으로 천천히 돌린다
        ShowStatus(message);
        _statusText.color = ErrorColor;
        _statusText.DOColor(_statusBaseColor, 1.2f).SetDelay(0.4f).SetLink(gameObject);

        // 2. 입력이 잘못됐으면 입력창을 좌우로 흔든다
        if (shakeInput)
        {
            RectTransform input = (RectTransform)_searchInput.transform;
            input.DOComplete();
            input.DOShakeAnchorPos(0.4f, new Vector2(24f, 0f), 18, 0f, false, true).SetLink(gameObject);
        }
    }

    private static string ToKoreanRole(string tag)
    {
        switch (tag)
        {
            case "Fighter": return "전사";
            case "Tank": return "탱커";
            case "Mage": return "마법사";
            case "Assassin": return "암살자";
            case "Marksman": return "원거리 딜러";
            case "Support": return "서포터";
            default: return tag;
        }
    }

    private void ClearResult()
    {
        _nameText.text = string.Empty;
        _infoText.text = string.Empty;
        _loreText.text = string.Empty;
        _skinViewer.Clear();
        _skillPanel.Clear();
        _statPanel.Clear();
    }
}
