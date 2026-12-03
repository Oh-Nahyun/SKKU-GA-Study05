using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 타격 위치에 대미지 숫자를 띄워 올리며 흐리게 한 뒤 풀로 돌아가는 플로터.
public class DamageFloater : MonoBehaviour, IPoolable
{
    private const float ManualScale = 1f;
    private const float AutoScale = 0.85f;
    private const float PopStartScaleRatio = 0.3f;
    private const float RiseDistance = 1f;

    private static readonly Color ManualColor = Color.white;
    private static readonly Color AutoColor = new Color(0.53f, 0.81f, 0.98f);

    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("시간")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }

    public void OnSpawn()
    {
        // 꺼낼 때 할 일은 없다 (값은 Show에서 다시 정한다)
    }

    public void OnDespawn()
    {
        // 풀로 돌아갈 때 남은 Tween을 끊는다
        _sequence?.Kill();
        _sequence = null;
    }

    public void Show(ClickInfo clickInfo)
    {
        // 글자 칸이 비었으면 알리고 풀로 돌려보낸다
        if (_damageText == null)
        {
            Debug.LogError($"{nameof(DamageFloater)}: _damageText 칸이 비어 있습니다. 자식 DamageText를 연결하세요.", this);
            LeanPool.Despawn(this);
            return;
        }

        // 지난번에 흐려진 글자를 다시 보이게 한다
        _damageText.alpha = 1f;

        // 타격 위치로 옮긴다
        Vector3 startPosition = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        transform.position = startPosition;

        // 대미지를 줄여 적는다
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();

        // 손 클릭과 오리 공격에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manul;
        _damageText.color = isManual ? ManualColor : AutoColor;
        Vector3 targetScale = Vector3.one * (isManual ? ManualScale : AutoScale);

        // 작은 크기에서 시작한다
        transform.localScale = targetScale * PopStartScaleRatio;

        // 이전 연출이 있으면 끊고 새 Sequence를 만든다
        _sequence?.Kill();
        _sequence = DOTween.Sequence();

        // 목표 크기로 튀어나온다
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));

        // 위로 떠오른다
        _sequence.Insert(0f, transform.DOMoveY(startPosition.y + RiseDistance, _riseDuration));

        // 정해진 시점부터 떠오름이 끝날 때까지 흐려진다
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeStartTime);
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, fadeDuration));

        // 연출이 끝나면 풀로 돌려보낸다
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }
}
