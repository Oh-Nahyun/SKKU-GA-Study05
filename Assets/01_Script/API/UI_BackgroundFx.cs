using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// 배경 색과 그림 테두리가 천천히 숨 쉬듯 바뀌고, 금빛 먼지 알갱이가 아래에서 위로 떠오른다
public class UI_BackgroundFx : MonoBehaviour
{
    [Header("배경 숨쉬기")]
    [SerializeField] private Image _background;
    [SerializeField] private Color _backgroundTo = new Color32(18, 30, 58, 255);
    [SerializeField] private float _breathDuration = 6f;

    [Header("그림 테두리 빛")]
    [SerializeField] private Image _frame;
    [SerializeField] private Color _frameTo = new Color32(240, 215, 150, 255);
    [SerializeField] private float _glowDuration = 1.6f;

    [Header("떠오르는 먼지 (씬에 놓아 둔 Image들)")]
    [SerializeField] private RectTransform _area;
    [SerializeField] private Image[] _motes;
    [SerializeField] private float _minRiseDuration = 8f;
    [SerializeField] private float _maxRiseDuration = 15f;
    [SerializeField] private float _minSize = 6f;
    [SerializeField] private float _maxSize = 18f;
    [SerializeField] private float _maxAlpha = 0.45f;

    private void Start()
    {
        // 1. 배경 색을 두 색 사이로 천천히 오간다 (비워 두면 건너뛴다)
        if (_background != null)
        {
            _background.DOColor(_backgroundTo, _breathDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        // 2. 그림 테두리를 밝은 금색으로 반짝이게 한다 (비워 두면 건너뛴다)
        if (_frame != null)
        {
            _frame.DOColor(_frameTo, _glowDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        // 3. 먼지 알갱이마다 떠오르기 시작한다. 처음에는 화면 곳곳에 흩어져 있도록 중간부터 시작한다
        foreach (Image mote in _motes)
        {
            Rise(mote, true);
        }
    }

    private void Rise(Image mote, bool startMidway)
    {
        // 1. 크기, 가로 위치, 걸리는 시간, 밝기를 알갱이마다 다르게 정한다
        RectTransform rt = mote.rectTransform;
        Vector2 half = _area.rect.size * 0.5f;
        float size = Random.Range(_minSize, _maxSize);
        float x = Random.Range(-half.x, half.x);
        float duration = Random.Range(_minRiseDuration, _maxRiseDuration);
        float alpha = Random.Range(_maxAlpha * 0.3f, _maxAlpha);

        // 2. 화면 아래 밖에 투명하게 놓는다
        rt.sizeDelta = new Vector2(size, size);
        rt.anchoredPosition = new Vector2(x, -half.y - size);
        Color color = mote.color;
        color.a = 0f;
        mote.color = color;

        // 3. 위로 떠오르며 좌우로 살짝 흔들리고, 처음엔 나타났다가 끝에서 사라진다
        Sequence sequence = DOTween.Sequence().SetLink(mote.gameObject);
        sequence.Join(rt.DOAnchorPosY(half.y + size, duration).SetEase(Ease.Linear));
        sequence.Join(rt.DOAnchorPosX(x + Random.Range(-60f, 60f), duration).SetEase(Ease.InOutSine));
        sequence.Join(mote.DOFade(alpha, duration * 0.2f));
        sequence.Insert(duration * 0.7f, mote.DOFade(0f, duration * 0.3f));

        // 4. 다 떠오르면 새 자리에서 다시 시작한다
        sequence.OnComplete(() => Rise(mote, false));

        // 5. 처음 한 번은 아무 지점부터 보여 줘 화면이 비어 보이지 않게 한다
        if (startMidway)
        {
            sequence.Goto(Random.Range(0f, duration), true);
        }
    }
}
