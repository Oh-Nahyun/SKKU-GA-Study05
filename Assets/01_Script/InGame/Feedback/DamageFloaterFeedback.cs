using Lean.Pool;
using UnityEngine;

// 맞은 자리에서 랜덤하게 조금 비켜 대미지 숫자 플로터를 풀에서 꺼내 띄우는 연출.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("플로터 프리팹")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("랜덤 오프셋 (타격 위치 기준 ± 범위)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.3f, 0.2f);

    private void Awake()
    {
        // 프리팹 칸이 비었으면 어느 칸인지 알린다
        if (_floaterPrefab == null)
        {
            Debug.LogError($"{nameof(DamageFloaterFeedback)}: _floaterPrefab 칸이 비어 있습니다. DamageFloater 프리팹을 연결하세요.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 재생하지 않는다 (Awake에서 이미 알렸다)
        if (_floaterPrefab == null)
        {
            return;
        }

        // 타격 위치에 더할 랜덤 오프셋을 고른다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));

        // 오프셋을 더한 위치로 클릭 정보를 새로 만든다
        ClickInfo offsetClickInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 카피바라의 크기 연출에 끌려가지 않도록 부모 없이 풀에서 플로터를 꺼낸다
        DamageFloater floater = LeanPool.Spawn(_floaterPrefab);

        // 플로터에 숫자를 띄우게 한다 (풀로 돌아가는 것은 플로터가 맡는다)
        floater.Show(offsetClickInfo);
    }
}
