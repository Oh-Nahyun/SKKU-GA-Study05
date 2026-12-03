using DG.Tweening;
using UnityEngine;

// 카피바라를 직접 클릭했을 때 카메라를 짧게 흔드는 연출.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들 카메라")]
    [SerializeField] private Transform _cameraTransform;

    [Header("흔들림 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.15f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Vector3 _originalPosition;

    private void Awake()
    {
        // 카메라 칸이 비었으면 어느 칸인지 알린다
        if (_cameraTransform == null)
        {
            Debug.LogError($"{nameof(CameraShakeFeedback)}: _cameraTransform 칸이 비어 있습니다. Main Camera를 연결하세요.", this);
            return;
        }

        // 흔들림이 끝나고 돌아갈 카메라 위치를 저장한다
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manul)
        {
            return;
        }

        // 카메라 참조가 없으면 재생하지 않는다 (Awake에서 이미 알렸다)
        if (_cameraTransform == null)
        {
            return;
        }

        // 이전 흔들림을 끊고 카메라를 기준 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 카메라를 흔든다
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
