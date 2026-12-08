# 이슈 7. 수령 연출

- 이슈: `issues.md` 이슈 7
- 관련: US-2, ADR-10

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour (UI) | 변경 (수령 연출 추가, public 시그니처 그대로) |
| `Assets/00_Scene/GameScene.unity` | 씬 | 변경 (연출 오브젝트 4개 연결) |

### 연출 오브젝트 확인
- `UI_AttendancePopup/Confetti`: `Image`(`Attend_BgConfetti`, 화면 전체). 창을 열면 늘 보이는 배경.
- `UI_AttendancePopup/Window/Slot7/FxGlow`·`FxRays`·`FxSparkle`: 모두 `Image`(`Attend_FxGlow`·`Attend_FxRays`·`Attend_FxSparkle`). 7일차 칸 장식으로 늘 보인다.
- 네 오브젝트 모두 `ParticleSystem`·`Animator`·`Animation`이 없고, 프로젝트의 `Assets/04_Animation`에는 카피바라·오리 클립과 컨트롤러만 있다. 그래서 클립을 새로 만들지 않고 코드(코루틴)로 `RectTransform`과 색을 잠깐 움직였다가 처음 모양으로 되돌리는 방식으로 「한 번 재생」을 만들었다.

### UI_AttendancePopup (변경)
출석 창을 열고 닫으며 7칸에 보상과 받은 상태를 그리고, 수령 버튼으로 오늘 칸을 받는 UI.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    private const float EffectDuration = 1f;            // 새로: 연출 길이(초)
    private const float ConfettiDropDistance = 300f;    // 새로: Confetti가 떨어지기 시작하는 높이
    private const float GlowPulseScale = 0.5f;          // 새로
    private const float RaysPulseScale = 0.3f;          // 새로
    private const float SparklePulseScale = 0.6f;       // 새로
    private const float SparkleFlickerCount = 3f;       // 새로

    [SerializeField] private Graphic _confetti;         // 새로: UI_AttendancePopup/Confetti
    [SerializeField] private Graphic _fxGlow;           // 새로: Window/Slot7/FxGlow
    [SerializeField] private Graphic _fxRays;           // 새로: Window/Slot7/FxRays
    [SerializeField] private Graphic _fxSparkle;        // 새로: Window/Slot7/FxSparkle
    private Coroutine _claimEffectRoutine;              // 새로 (그 밖에 처음 모양을 기억하는 private 배열들)

    private void Start();                    // 변경: 맨 앞에서 SaveEffectDefaults()
    public void Close();                     // 변경(동작): StopClaimEffect() 뒤 창을 숨김
    private void OnClaimButtonClicked();     // 변경: Execute()가 true일 때만 PlayClaimEffect 코루틴 시작
    private IEnumerator PlayClaimEffect();   // 새로: 1초 동안 ApplyClaimEffect, 끝나면 처음 모양으로
    private void ApplyClaimEffect(float progress);
    private void SetEffect(int index, Vector2 offset, float scale, Quaternion rotation, float alpha);
    private void StopClaimEffect();
    private void SaveEffectDefaults();
    private void RestoreEffectDefaults();
}
```

- 연출: `Confetti`는 300 위에서 떨어지며 투명 → 원래 색, `FxGlow`는 1.5배까지 부풀었다 돌아옴, `FxRays`는 한 바퀴 돌며 1.3배, `FxSparkle`은 1.6배와 세 번 깜빡임. 시간은 `Time.unscaledDeltaTime`으로 센다.
- 끝나거나 `Close()`로 중간에 멈추면 위치·크기·회전·색을 `Start`에서 기억한 값으로 되돌린다(팝업 루트가 꺼지면 코루틴이 멈추므로 `Close`에서 먼저 정리).
- 창은 닫지 않는다(ADR-10). `Open()`은 연출을 부르지 않으므로 이미 받은 상태로 열면 재생되지 않는다.

## 바꾼 것
- `UI_AttendancePopup`: 위 시그니처대로 수령 연출을 더했다. public·protected 시그니처 변경 없음.
- GameScene Inspector 연결: `UI_AttendancePopup`은 씬의 프리팹 인스턴스에 더한 컴포넌트라 씬에서 `_confetti`·`_fxGlow`·`_fxRays`·`_fxSparkle`을 위 오브젝트의 `Image`로 연결했다.
  - 씬을 저장할 때 Unity가 HUD 프리팹 인스턴스의 레이아웃이 정하는 RectTransform 값(업그레이드 목록 칸과 그 텍스트의 앵커·크기·위치, 목록 높이)을 다시 썼다. 화면 모양은 같다.
- EditMode 99/99 통과, 컴파일 오류 0, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과.

## 화면 연결과 Play 확인 (2026-12-08)

Unity Editor, 테스트 계정 `wiring-f@example.com`. 로그인은 Play 중 `LogInScene`에서 eval로 `LogInOrRegisterUseCase.Execute`를 부른 뒤 `GameScene`을 불러 들어갔고, 버튼은 `ExecuteEvents.pointerClickHandler`로 눌렀다. 연출은 `EditorApplication.update`에 감시 함수를 걸어 매 프레임 `FxRays` 회전·`FxGlow` 크기·`Confetti` 투명도가 처음 값과 다른지 셌다.

- [x] Given 수령 가능한 창, When `ClaimButton`을 누르면, Then `Confetti`와 `Fx*` 연출이 한 번 재생되고 창은 닫히지 않는다. — 자동으로 열린 창에서 누르기 전 약 2.6초 동안 바뀐 프레임 0. 누른 순간(11.54초)부터 12.54초까지만 바뀜(1.0초, 그 뒤 5초 동안 더 바뀌지 않음 = 한 번), `FxGlow` 최대 1.5배, `Confetti` 투명도 0에서 시작. 끝난 뒤 `FxRays` 회전 0으로 돌아옴, `_claimEffectRoutine` null, 팝업 `activeInHierarchy=True`. 스크린샷 `issue7-effect-playing.png`는 연출이 끝난 직후라 움직이는 모습은 담기지 않았고 창이 열린 채 1일차 체크가 보인다(움직임은 위 수치로 확인).
- [x] Given 오늘 이미 받은 상태, When 창을 열면, Then 연출이 재생되지 않는다. — 창을 닫고 감시 수를 0으로 되돌린 뒤 HUD 버튼으로 다시 열고(`CanClaimToday=False`) 약 3초 동안 바뀐 프레임 0. 비활성 `ClaimButton`에 클릭 이벤트를 보내고 `onClick.Invoke()`를 불러도 `_claimEffectRoutine` null, 칸 수 1 그대로.
- [x] Given 연출이 재생된 뒤, When `CloseButton`을 누르면, Then 창이 닫힌다. — 연출이 끝난 뒤 `CloseButton`을 누르자 `activeInHierarchy=False`. 추가로 reflection으로 다음 날 상태를 만들어 받은 직후(연출 중, `Confetti` 투명도 0) 바로 `CloseButton`을 눌러도 창이 닫히고 `Confetti` 투명도 1·위치 (0,0)·`FxRays` 회전 0으로 되돌아옴.
- 확인 뒤 테스트 계정의 PlayerPrefs 키를 지웠다. Console 오류 0.
