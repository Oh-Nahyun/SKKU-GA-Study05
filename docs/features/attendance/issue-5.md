# 이슈 5. 게임 진입 시 출석 창 자동 열기

- 이슈: `issues.md` 이슈 5
- 관련: US-6, ADR-7
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour (UI) | 변경 (`Start` 동작만, 시그니처 그대로) |

새 타입, 새 멤버, 새 기획 에셋은 없다. 보상은 이슈 1의 `Assets/07_Data/AttendanceRewardTable.asset`을 그대로 쓴다.
이슈 3(계정별 저장)의 타입에는 기대지 않는다. 계정별로 「오늘 받았는지」가 달라지는 것은 이슈 3이 들어간 뒤 Play 확인에서 본다.

### UI_AttendancePopup (변경)
출석 창을 열고 닫으며 7칸에 보상과 받은 상태를 그리고, 수령 버튼으로 오늘 칸을 받는 UI.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    private void Start();   // 변경: 닫기 버튼 구독 → Close() → AttendanceManager.Instance.CanClaimToday가 true면 Open()
    public void Open();     // 그대로
    public void Close();    // 그대로
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Start | `AttendanceManager.Instance.CanClaimToday`가 false (오늘 이미 받음, 시계를 과거로 돌림) | 창을 열지 않고 닫힌 상태 그대로 |

### 정한 것
- ADR-7대로 판단은 UI(`UI_AttendancePopup.Start`)에 두고 `AttendanceManager`는 UI를 모르는 채로 둔다. Manager에 새 멤버나 이벤트를 더하지 않고 이슈 2에서 정한 `CanClaimToday`를 그대로 쓴다.
- 「같은 플레이 중에는 다시 자동으로 열리지 않는다」는 `Start`가 GameScene이 시작될 때 한 번만 불린다는 것으로 채운다. 「자동으로 열었음」 같은 상태를 저장하거나 들고 있지 않는다(ADR-7 Consequences: 저장 값이 늘지 않는다).
- `AttendanceManager.Awake`가 `UI_AttendancePopup.Start`보다 먼저 불리므로 `Start`에서 `Instance`를 읽어도 된다.
- 지금 코드에서 `AttendanceManager.CanClaimToday`는 `NotImplementedException`인 stub이다(이슈 2 화면 연결 전). 이 이슈의 Play 확인은 이슈 2의 화면 연결(Manager의 `Today`/`CanClaimToday`/`Awake`, 팝업의 `Refresh`)이 끝난 뒤에 할 수 있다.
- `UI_AttendancePopup`과 `AttendanceManager`는 MonoBehaviour·싱글톤에 묶여 EditMode 시나리오 대상이 아니다. 「오늘 받을 수 있는지」 판정 자체는 이슈 2·4의 `Attendance.CanClaim` 시나리오로 이미 확인했다.

## 테스트 시나리오

이 이슈의 완료 조건은 모두 「Play로 확인」이다. EditMode로 확인할 완료 조건과 새 시그니처가 없으므로 시나리오를 뽑지 않는다.

### 정상
(없음)

### 경계
(없음)

### 예외
(없음)

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| (없음 — 완료 조건 4개 모두 Play로 확인) | — |

## Play로 확인
- [ ] Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열린다.
- [ ] Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then 출석 창이 열리지 않는다.
- [ ] Given 자동으로 열린 창을 받지 않고 닫은 상태, When 같은 플레이 중에 계속 진행하면, Then 창이 다시 자동으로 열리지 않는다.
- [ ] Given 받지 않고 닫은 상태, When Play를 다시 시작해 GameScene에 들어오면, Then 창이 다시 자동으로 열린다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 80개 통과 (사용자 파일 `docs/harness-flow.excalidraw`는 검사에서 뺌) |
| 시나리오 | OK | 0개, EditMode 완료 조건 없음 |
| Red | 건너뜀 | EditMode 완료 조건 없음 |
| Green | 건너뜀 | EditMode 완료 조건 없음 |
| 검증 | 건너뜀 | EditMode 완료 조건 없음 |
| Refactor | 건너뜀 | 바뀐 코드 없음 |
| 커밋 | OK | issue-5.md만 커밋 |

### 사람이 할 일
- 화면 연결: `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`의 `Start`에서 `AttendanceManager.CanClaimToday`를 확인해 창 열기. 이슈 2의 stub(AttendanceManager.CanClaimToday 등)을 먼저 구현해야 한다.
- 「Play로 확인」 완료 조건
  - [ ] Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열린다.
  - [ ] Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then 출석 창이 열리지 않는다.
  - [ ] Given 자동으로 열린 창을 받지 않고 닫은 상태, When 같은 플레이 중에 계속 진행하면, Then 창이 다시 자동으로 열리지 않는다.
  - [ ] Given 받지 않고 닫은 상태, When Play를 다시 시작해 GameScene에 들어오면, Then 창이 다시 자동으로 열린다.
- 참고: 2·4번째 조건의 「이미 받은」 상태가 Play를 다시 시작한 뒤에도 남으려면 이슈 3(계정별 저장)이 필요하다.

## 화면 연결과 Play 확인 (2026-12-08)

### 바꾼 것
- `UI_AttendancePopup.Start`: 구독과 `Close()` 뒤에 `AttendanceManager.Instance.CanClaimToday`가 true면 `Open()`을 부른다(시그니처 그대로). 「자동으로 열었음」 상태는 들고 있지 않고, `Start`가 `GameScene`이 시작될 때 한 번만 불리는 것으로 「같은 플레이 중 다시 열지 않음」을 채운다(ADR-7).
- EditMode 99/99 통과, 컴파일 오류 0, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과.

### Play 확인 (Unity Editor, 테스트 계정 `wiring-d@example.com`)
- 로그인은 Play 중 `LogInScene`에서 eval로 `LogInOrRegisterUseCase.Execute`를 부른 뒤 `GameScene`을 불러 들어갔다(로그인 화면에서 들어가는 것과 같은 `GameScene` 진입). 버튼은 `ExecuteEvents.pointerClickHandler`로 눌렀다.
- [x] Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열린다. — 새 계정으로 들어간 직후 eval: 팝업 `activeInHierarchy=True`, Slot1 `Highlight` 켜짐. 스크린샷 `issue5-auto-open.png`.
- [x] Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then 출석 창이 열리지 않는다. — 같은 계정으로 1일차를 받은 뒤(저장 값 1칸) Play를 멈췄다 다시 시작해 로그인·진입. eval: `CanClaimToday=False`, 팝업 `activeInHierarchy=False`.
- [x] Given 자동으로 열린 창을 받지 않고 닫은 상태, When 같은 플레이 중에 계속 진행하면, Then 창이 다시 자동으로 열리지 않는다. — 자동으로 열린 창의 `CloseButton`을 누른 뒤(Time.time 8.8초) 약 8초 동안 여러 번 eval로 확인: `CanClaimToday=True`인데도 계속 `activeInHierarchy=False`. 스크린샷 `issue5-closed-stays.png`에서 게임 화면만 보임.
- [x] Given 받지 않고 닫은 상태, When Play를 다시 시작해 GameScene에 들어오면, Then 창이 다시 자동으로 열린다. — 위 상태에서 Play를 멈췄다 다시 시작해 같은 계정으로 로그인·진입. eval: 팝업 `activeInHierarchy=True`(저장 값 칸 수 없음 = 아직 받지 않음).
- 확인 뒤 테스트 계정의 PlayerPrefs 키를 지웠다. Console 오류 0.
