---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트(카피바라가 맞았을 때의 연출)를 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기", "맞을 때 ~ 연출 넣어 줘"처럼 타격 연출을 새로 만들 때 쓴다.
---

# add-feedback

카피바라가 맞았을 때 재생할 연출을 `IFeedback` 구현체 하나로 추가한다. 새 피드백은 Capybara 아래에 붙기만 하면 `FeedbackContainer`가 모아서 재생하므로, 다른 파일은 고치지 않는 것이 원칙이다.

## 먼저 읽을 것

- `CLAUDE.md` (코드 규칙, 범위, 작업 방식)
- `Assets/01_Script/InGame/Feedback/IFeedback.cs`
- `Assets/01_Script/InGame/Feedback/FeedbackContainer.cs`
- 같은 폴더의 기존 피드백 전부 (`ScaleFeedback`, `FlashFeedback`, `SoundFeedback` 등)
- 재생 메서드가 받는 매개변수 타입 (지금은 `Assets/01_Script/InGame/Click/ClickInfo.cs`)

## 작업 순서

1. **약속 확인.** `IFeedback`의 재생 메서드 이름과 매개변수를 읽는다(현재 `void Play(ClickInfo clickInfo)`). 새 연출에 필요한 참조(SpriteRenderer, AudioSource, Camera, 프리팹 등)와 조절값(세기, 시간, 색 등)을 정리하고, 매개변수에서 쓸 값(대미지, 타격 위치, 클릭 종류)을 고른다.
2. **멈출 조건 확인.** 연출을 만들려면 `Capybara`, `FeedbackContainer`, `IFeedback`, `GameManager`, 기존 피드백 중 하나라도 바꿔야 한다면 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 사용자에게 알린다. 예: 매개변수에 없는 정보가 필요하다, 재생 순서를 바꿔야 한다.
3. **파일 하나만 만든다.** `Assets/01_Script/InGame/Feedback/<이름>Feedback.cs` 하나만 만든다. `.meta`는 Unity가 만든다.
4. **검사.**
   - 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` (커밋 훅과 같은 검사). 공백만 있는 빈 줄도 오류이니 실패하면 해당 줄만 고친다. Windows에서 `sed -i`로 고치면 줄 끝이 바뀌므로 Edit 도구를 쓴다.
   - 컴파일: Unity Editor가 연결돼 있으면 다시 컴파일한 뒤 상태를 확인해 Console의 컴파일 오류가 없는지 본다. 다시 컴파일 요청이 실패해도 Unity가 자동으로 컴파일하므로, 상태 조회의 오류 목록과 `Library/ScriptAssemblies/Assembly-CSharp.dll`이 새 파일보다 나중에 갱신됐는지로 확인한다. 연결이 없으면 **컴파일 미확인**으로 보고한다.

## 구현 규칙

- **연출만 한다.** 재생 메서드는 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- **조절값**은 기본값을 둔 `[SerializeField] private` 필드로 둔다. 묶음이 있으면 `[Header("...")]`를 붙인다.
- **고정된 참조**는 `Awake`에서 한 번 찾는다. 재생할 때마다 `GetComponent`/`Find`를 부르지 않는다. 같은 오브젝트의 필수 컴포넌트는 `[RequireComponent]`를 붙인다.
- **Tween 재시작.** 같은 대상에 Tween을 다시 시작하면 이전 Tween을 `DOKill()`로 끊고 기준값으로 되돌린 뒤 시작한다. 기준값은 `Awake`에서 저장해 둔다(`ScaleFeedback`, `FlashFeedback` 참고). 연타해도 값이 밀리지 않아야 한다.
- **빈 Inspector 칸.** 필수 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 검사해 `Debug.LogError($"...", this)`로 어느 칸이 비었는지 알린다.
- **씬과 프리팹은 건드리지 않는다.** 컴포넌트를 붙이고 칸을 연결하는 일은 사용자에게 안내만 한다.
- **CLAUDE.md 코드 규칙**을 따른다: 클래스 위 한 줄 한국어 주석, 메서드 안 단계마다 한 줄 주석, `private` 필드는 `_camelCase`, Unity 메서드에도 `private`, 중괄호는 새 줄, 공백 4칸.
- 신형 Input System 규칙, 범위 밖 기능 금지(피버 등) 같은 CLAUDE.md 제약도 그대로 지킨다.

## 뼈대

```csharp
using DG.Tweening;
using UnityEngine;

// <무엇을 하는 연출인지 한 줄>.
public class ExampleFeedback : MonoBehaviour, IFeedback
{
    [Header("<묶음 이름>")]
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private Transform _target;

    private Vector3 _originalPosition;

    private void Awake()
    {
        // 필수 칸이 비었으면 알린다
        if (_target == null)
        {
            Debug.LogError($"{nameof(ExampleFeedback)}: _target 칸이 비어 있습니다.", this);
            return;
        }

        // 되돌아갈 기준값을 저장한다
        _originalPosition = _target.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 필수 참조가 없으면 재생하지 않는다 (Awake에서 이미 알렸다)
        if (_target == null)
        {
            return;
        }

        // 이전 Tween을 끊고 기준값으로 되돌린다
        _target.DOKill();
        _target.localPosition = _originalPosition;

        // 연출을 시작한다
        _target.DOShakePosition(_duration);
    }
}
```

## 보고할 것

- **파일:** 새로 만든 파일 경로, 기존 파일을 바꿨는지 여부(원칙상 "바꾸지 않음")
- **검사:** 서식 검사 결과, Console 컴파일 오류 확인 여부(확인함 / 컴파일 미확인)
- **붙이는 법:** 어느 오브젝트에 붙일지(예: `Capybara/Visual`, 또는 Capybara 아래 새 자식), Inspector에서 연결할 칸과 넣을 것, Play에서 카피바라를 눌렀을 때 보일 동작
