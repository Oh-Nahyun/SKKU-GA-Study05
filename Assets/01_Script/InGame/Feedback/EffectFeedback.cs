using Lean.Pool;
using UnityEngine;

// 맞은 자리에 지정된 파티클 이펙트를 풀에서 꺼내 재생하고, 재생이 끝나면 풀로 돌려보내는 연출.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("파티클 프리팹")]
    [SerializeField] private ParticleSystem _effectPrefab;

    private float _despawnDelay;

    private void Awake()
    {
        // 프리팹 칸이 비었으면 어느 칸인지 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{nameof(EffectFeedback)}: _effectPrefab 칸이 비어 있습니다. 파티클 프리팹을 연결하세요.", this);
            return;
        }

        // 반복 재생 파티클은 재생 중에 풀로 돌아가 끊기므로 알린다
        ParticleSystem.MainModule main = _effectPrefab.main;
        if (main.loop)
        {
            Debug.LogError($"{nameof(EffectFeedback)}: _effectPrefab의 Looping이 켜져 있습니다. 끄지 않으면 이펙트가 중간에 끊깁니다.", this);
        }

        // 방출 시간과 가장 긴 입자 수명을 더해 풀로 돌려보낼 시간을 정한다
        ParticleSystem.MinMaxCurve lifetime = main.startLifetime;
        bool isCurve = lifetime.mode == ParticleSystemCurveMode.Curve || lifetime.mode == ParticleSystemCurveMode.TwoCurves;
        float maxLifetime = isCurve ? lifetime.curveMultiplier : lifetime.constantMax;
        _despawnDelay = main.duration + maxLifetime;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 재생하지 않는다 (Awake에서 이미 알렸다)
        if (_effectPrefab == null)
        {
            return;
        }

        // 타격 위치를 구한다 (z는 프리팹 값을 따른다)
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _effectPrefab.transform.position.z);

        // 카피바라의 크기 연출에 끌려가지 않도록 부모 없이 풀에서 이펙트를 꺼낸다
        ParticleSystem effect = LeanPool.Spawn(_effectPrefab, position, _effectPrefab.transform.rotation);

        // 지난번에 남은 입자를 지우고 처음부터 재생한다
        effect.Clear(true);
        effect.Play(true);

        // 재생이 끝날 시간이 지나면 풀로 돌려보낸다
        LeanPool.Despawn(effect, _despawnDelay);
    }
}
