using System;
using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elpsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 매 프레임 자동 공격을 시도한다
        TryAutoHit();
    }

    // 간격이 차면 카피바라를 한 번 때린다.
    private void TryAutoHit()
    {
        // 때릴 카피바라가 없으면 멈춘다
        if (_capybara == null)
        {
            return;
        }

        // 흐른 시간을 쌓는다
        _elpsed += Time.deltaTime;

        // 간격이 아직 안 찼으면 기다린다
        if (_elpsed < _interval)
        {
            return;
        }

        // 시간을 되돌리고 카피바라를 때린다
        _elpsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
