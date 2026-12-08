using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 피버 기획 에셋이 넣은 클릭 수, 지속 시간, 배율을 그대로 돌려주는지 확인하는 테스트.
public class FeverSpecSOTests
{
    private FeverSpecSO _spec;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 기획 에셋을 새로 만든다.
        _spec = ScriptableObject.CreateInstance<FeverSpecSO>();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 기획 에셋을 지운다.
        Object.DestroyImmediate(_spec);
    }

    [Test]
    public void 클릭_수_50_지속_시간_10_배율_2를_넣으면_세_프로퍼티가_50_10_2를_돌려준다()
    {
        // 준비: 클릭 수 50, 지속 시간 10, 배율 2를 넣는다.
        Fill(50, 10f, 2);

        // 실행: 세 프로퍼티를 읽는다.
        var values = (_spec.ClicksToFill, _spec.DurationSeconds, _spec.DamageMultiplier);

        // 확인: 50, 10, 2여야 한다.
        Assert.That(values, Is.EqualTo((50, 10f, 2.0)));
    }

    [Test]
    public void 클릭_수_5_지속_시간_3_배율_1_5를_넣으면_세_프로퍼티가_5_3_1_5를_돌려준다()
    {
        // 준비: 클릭 수 5, 지속 시간 3, 배율 1.5를 넣는다.
        Fill(5, 3f, 1.5);

        // 실행: 세 프로퍼티를 읽는다.
        var values = (_spec.ClicksToFill, _spec.DurationSeconds, _spec.DamageMultiplier);

        // 확인: 5, 3, 1.5여야 한다.
        Assert.That(values, Is.EqualTo((5, 3f, 1.5)));
    }

    // 직렬화 필드에 기획 값을 채운다.
    private void Fill(int clicksToFill, float durationSeconds, double damageMultiplier)
    {
        // 직렬화 필드 이름으로 JSON을 만들어 덮어쓴다
        string json = FormattableString.Invariant(
            $"{{\"_clicksToFill\":{clicksToFill},\"_durationSeconds\":{durationSeconds},\"_damageMultiplier\":{damageMultiplier}}}");
        JsonUtility.FromJsonOverwrite(json, _spec);
    }
}
