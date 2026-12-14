using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 스플래시 아트를 보여 주고 좌우 버튼으로 챔피언의 스킨을 넘겨 본다
public class UI_SkinViewer : MonoBehaviour
{
    // 스킨을 넘길 때 그림이 옆에서 밀려 들어오는 거리와 새 챔피언 그림이 줄어들며 나타나는 시작 크기
    private const float SlideDistance = 60f;
    private const float RevealZoom = 1.08f;
    private const float RevealDuration = 0.4f;

    [SerializeField] private RawImage _splashImage;
    [SerializeField] private Button _prevButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private TMP_Text _skinNameText;

    private DataDragonApi _api;
    private ChampionDTO _champion;
    private int _skinIndex;

    // 스플래시가 있는 스킨만 모은 목록 (색 변형은 그림이 따로 없어 뺀다)
    private List<ChampionSkinDTO> _skins = new List<ChampionSkinDTO>();

    // 마지막으로 보낸 스킨 요청 번호 (늦게 온 앞 요청 결과를 버리는 데 쓴다)
    private int _requestId;

    // 그림을 맞춰 넣을 RawImage의 처음 크기
    private Vector2 _fitArea;

    // 밀려 들어온 그림이 돌아갈 원래 자리
    private Vector2 _basePosition;

    private void Awake()
    {
        // 받은 그림 크기와 상관없이 처음 영역 안에 맞추도록 크기를 기억한다
        _fitArea = _splashImage.rectTransform.sizeDelta;
        _basePosition = _splashImage.rectTransform.anchoredPosition;
    }

    private void Start()
    {
        // 좌우 버튼을 스킨 넘기기에 연결한다
        _prevButton.onClick.AddListener(OnPrevClicked);
        _nextButton.onClick.AddListener(OnNextClicked);
    }

    private void OnDestroy()
    {
        // 연결한 버튼 이벤트를 해제하고 들고 있던 텍스처를 지운다
        _prevButton.onClick.RemoveListener(OnPrevClicked);
        _nextButton.onClick.RemoveListener(OnNextClicked);
        if (_splashImage != null && _splashImage.texture != null)
        {
            Destroy(_splashImage.texture);
        }
    }

    public void Show(DataDragonApi api, ChampionDTO champion, Texture2D defaultSplash)
    {
        // 1. 새 챔피언을 기억하고 기본 스킨(0번째)부터 보여 준다
        _api = api;
        _champion = champion;
        _skins = champion.skins != null ? champion.skins.FindAll(skin => skin.parentSkin == null) : new List<ChampionSkinDTO>();
        _skinIndex = 0;
        _requestId++;

        // 2. 이미 받아 온 기본 스플래시를 넣고 스킨 이름을 쓴다
        SetSplash(defaultSplash);
        RefreshSkinName();
        PlayReveal(0f);

        // 3. 스킨이 두 벌 이상일 때만 좌우 버튼을 연다
        bool canBrowse = _skins.Count > 1;
        _prevButton.interactable = canBrowse;
        _nextButton.interactable = canBrowse;
    }

    public void Clear()
    {
        // 그림과 스킨 이름을 비우고 버튼을 막는다
        _champion = null;
        _requestId++;
        SetSplash(null);
        _skinNameText.text = string.Empty;
        _prevButton.interactable = false;
        _nextButton.interactable = false;
    }

    private void OnPrevClicked()
    {
        // 앞 스킨으로 간다 (처음에서 누르면 마지막으로)
        ShowSkin(_skinIndex - 1, -SlideDistance);
    }

    private void OnNextClicked()
    {
        // 다음 스킨으로 간다 (마지막에서 누르면 처음으로)
        ShowSkin(_skinIndex + 1, SlideDistance);
    }

    private async void ShowSkin(int index, float slideFrom)
    {
        // 1. 챔피언이 없으면 넘기지 않는다
        if (_champion == null)
        {
            return;
        }

        // 2. 범위를 넘으면 반대쪽 끝으로 돌린다
        int count = _skins.Count;
        _skinIndex = (index % count + count) % count;
        int requestId = ++_requestId;
        ChampionSkinDTO skin = _skins[_skinIndex];
        _skinNameText.text = $"{SkinName(skin)} 불러오는 중...";

        // 3. 그 스킨의 스플래시 아트를 받는다
        Texture2D splash;
        try
        {
            splash = await _api.LoadSplashAsync(_champion.id, skin.num);
        }
        catch (Exception)
        {
            if (this != null && requestId == _requestId)
            {
                _skinNameText.text = $"{SkinName(skin)} 그림을 받지 못했습니다";
            }

            return;
        }

        // 4. 화면이 사라졌거나 그 사이 다른 스킨을 눌렀으면 받은 그림을 버린다
        if (this == null || requestId != _requestId)
        {
            Destroy(splash);
            return;
        }

        // 5. 그림과 스킨 이름을 바꾸고 누른 쪽에서 밀려 들어오게 한다
        SetSplash(splash);
        RefreshSkinName();
        PlayReveal(slideFrom);
    }

    private void RefreshSkinName()
    {
        // "한복 아리  2 / 105"처럼 이름과 몇 번째인지 쓴다
        ChampionSkinDTO skin = _skins[_skinIndex];
        _skinNameText.text = $"{SkinName(skin)}  <color=#8C96AA>{_skinIndex + 1} / {_skins.Count}</color>";
    }

    private string SkinName(ChampionSkinDTO skin)
    {
        // 기본 스킨은 이름이 "default"라서 한글로 바꾼다
        return skin.num == 0 ? $"기본 {_champion.name}" : skin.name;
    }

    private void SetSplash(Texture2D splash)
    {
        // 1. 내려받아 만든 텍스처는 저절로 지워지지 않으므로 바꾸기 전에 지운다
        if (_splashImage.texture != null)
        {
            Destroy(_splashImage.texture);
        }

        // 2. 그림이 없으면 어두운 바탕을 처음 크기로 둔다
        _splashImage.texture = splash;
        if (splash == null)
        {
            StopReveal();
            _splashImage.color = new Color(0.1f, 0.1f, 0.12f);
            _splashImage.rectTransform.sizeDelta = _fitArea;
            return;
        }

        // 3. 그림 비율을 지키면서 처음 영역 안에 꽉 차도록 크기를 맞춘다
        _splashImage.color = Color.white;
        float scale = Mathf.Min(_fitArea.x / splash.width, _fitArea.y / splash.height);
        _splashImage.rectTransform.sizeDelta = new Vector2(splash.width * scale, splash.height * scale);
    }

    private void PlayReveal(float slideFrom)
    {
        // 1. 앞 연출을 멈춘다
        StopReveal();
        RectTransform rt = _splashImage.rectTransform;

        // 2. 옆으로 비켜난 자리에서 투명하게 시작한다. 새 챔피언(slideFrom 0)은 조금 크게 시작한다
        rt.anchoredPosition = _basePosition + new Vector2(slideFrom, 0f);
        rt.localScale = Vector3.one * (slideFrom == 0f ? RevealZoom : 1f);
        _splashImage.color = new Color(1f, 1f, 1f, 0f);

        // 3. 제자리, 제 크기로 미끄러지며 나타난다
        rt.DOAnchorPos(_basePosition, RevealDuration).SetEase(Ease.OutCubic).SetLink(gameObject);
        rt.DOScale(1f, RevealDuration * 1.5f).SetEase(Ease.OutCubic).SetLink(gameObject);
        _splashImage.DOFade(1f, RevealDuration).SetLink(gameObject);

        // 4. 스킨 이름도 살짝 튀어 오르게 한다
        _skinNameText.transform.DOKill(true);
        _skinNameText.transform.DOPunchScale(Vector3.one * 0.12f, 0.3f, 6, 0.5f).SetLink(gameObject);
    }

    private void StopReveal()
    {
        // 그림 연출을 멈추고 자리와 크기를 되돌린다
        RectTransform rt = _splashImage.rectTransform;
        rt.DOKill();
        _splashImage.DOKill();
        rt.anchoredPosition = _basePosition;
        rt.localScale = Vector3.one;
    }
}
