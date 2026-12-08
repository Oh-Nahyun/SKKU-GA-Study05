using UnityEngine;

// 피버의 가득 차는 클릭 수, 지속 시간, 대미지 배율 기획 값을 담는 에셋.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "Data/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private int _clicksToFill = 50;
    [SerializeField] private float _durationSeconds = 10f;
    [SerializeField] private double _damageMultiplier = 2;

    public int ClicksToFill => _clicksToFill;
    public float DurationSeconds => _durationSeconds;
    public double DamageMultiplier => _damageMultiplier;
}
