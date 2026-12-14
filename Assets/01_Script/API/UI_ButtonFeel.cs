using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 버튼을 누르면 꾹 눌렸다가 손을 떼면 튕기며 돌아오고, 누를 때 클릭 소리를 낸다
[RequireComponent(typeof(Button))]
public class UI_ButtonFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("소리 (비워 두면 소리 없이 움직이기만 한다)")]
    [SerializeField] private AudioSource _clickSound;
    [SerializeField] private float _minPitch = 0.95f;
    [SerializeField] private float _maxPitch = 1.1f;

    [Header("눌림")]
    [SerializeField] private float _pressedScale = 0.9f;
    [SerializeField] private float _pressDuration = 0.08f;
    [SerializeField] private float _releaseDuration = 0.35f;

    private Button _button;
    private Vector3 _baseScale;

    private void Awake()
    {
        // 버튼과 처음 크기를 기억한다
        _button = GetComponent<Button>();
        _baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        // 꺼질 때 움직임을 멈추고 크기를 되돌린다
        transform.DOKill();
        transform.localScale = _baseScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 1. 막힌 버튼은 반응하지 않는다
        if (!_button.interactable)
        {
            return;
        }

        // 2. 살짝 작아지며 눌린 느낌을 준다
        transform.DOKill();
        transform.DOScale(_baseScale * _pressedScale, _pressDuration).SetEase(Ease.OutQuad).SetLink(gameObject);

        // 3. 매번 같은 소리로 들리지 않게 높낮이를 조금씩 바꿔 클릭 소리를 낸다
        if (_clickSound != null)
        {
            _clickSound.pitch = Random.Range(_minPitch, _maxPitch);
            _clickSound.PlayOneShot(_clickSound.clip);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // 원래 크기보다 조금 넘쳤다가 돌아오도록 튕겨서 되돌린다
        transform.DOKill();
        transform.DOScale(_baseScale, _releaseDuration).SetEase(Ease.OutBack, 4f).SetLink(gameObject);
    }
}
