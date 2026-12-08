using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 매니저의 게이지 비율, 정수 %, 피버 여부를 Fill, Percent, Fill 스프라이트, Banner에 그리는 UI.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private void Start()
    {
        throw new NotImplementedException();
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }

    private void Refresh()
    {
        throw new NotImplementedException();
    }
}
