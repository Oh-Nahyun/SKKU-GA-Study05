# 이슈 6. HUD 출석 버튼 RedDot

- 이슈: `issues.md` 이슈 6
- 관련: US-7, ADR-9

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | MonoBehaviour (UI) | 변경 (이슈 1에서 버튼 열기만 있던 클래스에 RedDot을 더함) |
| `Assets/00_Scene/GameScene.unity` | 씬 | 변경 (`_redDot` 연결) |

### UI_AttendanceButton (변경)
HUD 출석 버튼을 누르면 출석 창을 열고, 오늘 받을 수 있으면 RedDot을 켠다.

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    private const float CheckInterval = 1f;              // 새로: 받을 수 있는지 다시 확인하는 간격(초)

    [SerializeField] private Button _button;             // 그대로
    [SerializeField] private UI_AttendancePopup _popup;  // 그대로
    [SerializeField] private GameObject _redDot;         // 새로: HUD AttendanceButton/RedDot

    private float _checkTimer;                           // 새로

    private void Start();       // 변경: 버튼 구독 → OnAttendanceChanged += Refresh → Refresh()
    private void Update();      // 새로: unscaledDeltaTime으로 1초마다 Refresh()
    private void OnDestroy();   // 변경: 버튼 구독 해제 → OnAttendanceChanged -= Refresh
    private void Refresh();     // 새로: _redDot.SetActive(AttendanceManager.Instance.CanClaimToday)
}
```

### 정한 것
- 이슈 설명은 「추가」지만 `UI_AttendanceButton`은 이슈 1에서 버튼으로 창을 여는 클래스로 이미 있었다. 새 클래스를 만들지 않고 이 클래스에 RedDot을 더했다(공개·protected 멤버 변화 없음).
- 받으면 바로 꺼지는 것은 `OnAttendanceChanged` 구독으로, 자정 넘김은 1초마다 `CanClaimToday`를 다시 묻는 것으로 채운다(ADR-9). `AttendanceManager`에는 시간 감시를 넣지 않는다.
- 1초 타이머는 `Time.unscaledDeltaTime`으로 센다. 게임 속도(`timeScale`)와 관계없이 실제 1초마다 확인한다.
- 자정을 넘겨도 창은 열지 않는다. 이 클래스는 RedDot만 바꾸고 `_popup.Open`은 버튼을 눌렀을 때만 부른다.

## 바꾼 것
- `UI_AttendanceButton`: 위 시그니처대로 `_redDot`, `Refresh`, 1초 확인을 더했다.
- GameScene Inspector 연결: `UI_AttendanceButton`은 씬의 HUD 프리팹 인스턴스에 더한 컴포넌트라 씬에서 `_redDot` = `HUD/TopBar/AttendanceButton/RedDot`을 연결했다. 씬 변경은 이 참조 한 줄(과 그 프리팹 오브젝트의 stripped 항목)뿐이다.
- EditMode 99/99 통과, 컴파일 오류 0, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과.

## 화면 연결과 Play 확인 (2026-12-08)

Unity Editor, 테스트 계정 `wiring-e@example.com`. 로그인은 Play 중 `LogInScene`에서 eval로 `LogInOrRegisterUseCase.Execute`를 부른 뒤 `GameScene`을 불러 들어갔고, 버튼은 `ExecuteEvents.pointerClickHandler`로 눌렀다.

- [x] Given 오늘 아직 받지 않은 계정, When GameScene에 들어오면, Then `RedDot`이 켜져 있다. — 진입 직후 eval: `RedDot.activeSelf=True`(자동으로 열린 창도 열림). 창을 닫은 뒤 스크린샷 `issue6-reddot-on.png`에서 HUD 오른쪽 위 달력 버튼에 빨간 점.
- [x] Given `RedDot`이 켜진 상태, When 보상을 받으면, Then `RedDot`이 바로 꺼진다. — HUD 버튼으로 창을 열고 `ClaimButton`을 누른 같은 eval·같은 프레임 안에서 `RedDot` True → False(1초 확인을 기다리지 않음 = 이벤트로 갱신). 저장 칸 수 1.
- [x] Given 오늘 이미 받은 상태로 플레이 중, When 기기 시계가 자정을 넘기면, Then 1초 안에 `RedDot`이 켜지고 창은 자동으로 열리지 않는다. — 기기 시계는 바꾸지 않았다. 대신 Play 중 reflection으로 `AttendanceManager._attendance`를 `new Attendance(1, 어제)`로 바꿨다. 오늘(`Today`)이 마지막으로 받은 날을 넘는 것은 자정을 넘긴 것과 같은 판정이고, 이 방법은 `OnAttendanceChanged`를 보내지 않으므로 1초 확인만으로 켜지는지 볼 수 있다. 바꾼 순간 `RedDot=False` → `EditorApplication.update`로 지켜본 결과 0.91초 뒤 켜짐. 그동안 팝업 `activeInHierarchy=False` 그대로.
- [x] Given 자정을 넘긴 뒤, When 창을 열어 `ClaimButton`을 누르면, Then 다음 칸을 받는다. — 이어서 HUD 버튼으로 창을 열면 Slot2만 강조, `ClaimButton`을 누르자 Slot1·Slot2 체크, HUD 젬 10 → 30(2일차 +20), `RedDot` 꺼짐. 스크린샷 `issue6-after-midnight-claim.png`.
- 확인 뒤 테스트 계정의 PlayerPrefs 키를 지웠다. Console 오류 0.
