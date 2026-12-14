using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 스킬 한 줄 (아이콘, 키와 이름, 재사용 대기시간·비용, 설명)
public class UI_SkillRow : MonoBehaviour
{
    [SerializeField] private RawImage _iconImage;
    [SerializeField] private TMP_Text _headerText;
    [SerializeField] private TMP_Text _detailText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private CanvasGroup _canvasGroup;

    public void Show(string keyLabel, string skillName, string detail, string description, Texture2D icon)
    {
        // 1. 키(P·Q·W·E·R)는 금색으로, 이름은 그 옆에 쓴다
        _headerText.text = $"<color=#C8AA6E>{keyLabel}</color>  {skillName}";

        // 2. 재사용 대기시간·비용이 없으면(패시브) 그 줄을 숨긴다
        _detailText.text = detail;
        _detailText.gameObject.SetActive(!string.IsNullOrEmpty(detail));

        // 3. 설명을 쓴다
        _descriptionText.text = description;

        // 4. 전에 받은 아이콘을 지우고 새 아이콘을 넣는다
        SetIcon(icon);
    }

    public void PlayReveal(float delay)
    {
        // 1. 앞 연출을 멈추고 투명하게, 아이콘은 작게 시작한다
        _canvasGroup.DOKill();
        _iconImage.transform.DOKill();
        _canvasGroup.alpha = 0f;
        _iconImage.transform.localScale = Vector3.one * 0.6f;

        // 2. 기다렸다가 줄이 나타나고 아이콘이 튕기며 커진다
        _canvasGroup.DOFade(1f, 0.3f).SetDelay(delay).SetLink(gameObject);
        _iconImage.transform.DOScale(1f, 0.4f).SetDelay(delay).SetEase(Ease.OutBack, 3f).SetLink(gameObject);
    }

    public void Clear()
    {
        // 글자와 아이콘을 비운다
        _headerText.text = string.Empty;
        _detailText.text = string.Empty;
        _descriptionText.text = string.Empty;
        SetIcon(null);
    }

    private void SetIcon(Texture2D icon)
    {
        // 1. 내려받아 만든 텍스처는 저절로 지워지지 않으므로 바꾸기 전에 지운다
        if (_iconImage.texture != null)
        {
            Destroy(_iconImage.texture);
        }

        // 2. 아이콘이 없으면 어두운 칸으로 둔다
        _iconImage.texture = icon;
        _iconImage.color = icon != null ? Color.white : new Color(0.1f, 0.1f, 0.12f);
    }

    private void OnDestroy()
    {
        // 화면이 사라질 때 들고 있던 아이콘 텍스처를 지운다
        if (_iconImage != null && _iconImage.texture != null)
        {
            Destroy(_iconImage.texture);
        }
    }
}
