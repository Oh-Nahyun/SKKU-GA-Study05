# 이슈 4. 7일 한 바퀴 반복과 시계 되돌림 방지

- 이슈: `issues.md` 이슈 4
- 관련: US-3, US-5, US-9, ADR-4, ADR-8
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs` | class (엔티티) | 변경 (동작만, 시그니처 그대로) |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | 테스트 | 변경 (시나리오 추가) |

새 기획 에셋은 없다. 보상은 이슈 1의 `Assets/07_Data/AttendanceRewardTable.asset`을 그대로 쓴다.
이슈 3(계정별 저장)의 타입(`IAttendanceRepository` 등)에는 기대지 않는다. 이 이슈는 `Attendance` 엔티티의 판정 규칙만 바꾼다.

### Attendance (변경)
받은 칸 수와 마지막으로 받은 날을 들고, 오늘 받을 수 있는지와 칸 상태를 판정하는 출석 엔티티.

```csharp
public class Attendance
{
    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);   // 그대로
    public bool CanClaim(DateTime today);                                     // 그대로 (today.Date > LastClaimDate)
    public bool TryClaim(DateTime today);                                     // 변경: 7칸이면 0으로 돌리고 1일차를 받음
    public bool IsClaimed(int day, DateTime today);                           // 변경: 한 바퀴를 마친 다음 날에는 모두 false
    public bool IsToday(int day, DateTime today);                             // 변경: 한 바퀴를 마친 다음 날에는 1일차가 true
}
```

- 공개 멤버는 추가·삭제 없이 이슈 2 그대로다. 바뀌는 것은 동작뿐이다.
- 「한 바퀴를 마치고 다음 날이 됨」 = `ClaimedCount == AttendanceRewardTableSO.DaysPerCycle`이고 `CanClaim(today)`가 true.
- `CanClaim(today)`: 이미 ADR-8대로 `today.Date > LastClaimDate.Date`일 때만 true다(같은 날·과거 날짜는 false). 이 이슈에서 코드를 바꾸지 않고 과거 날짜 시나리오만 더한다.
- `TryClaim(today)`: `CanClaim`이 true일 때, 받은 칸 수가 7이면 0으로 돌린 뒤 하나 올린다(→ 1). `LastClaimDate = today.Date`.
- `IsClaimed(day, today)`: 한 바퀴를 마친 다음 날이면 false, 아니면 `day <= ClaimedCount`.
- `IsToday(day, today)`: `CanClaim(today)`이고, 한 바퀴를 마친 다음 날이면 `day == 1`, 아니면 `day == ClaimedCount + 1`.
- 7일차를 받은 당일(또는 시계를 그보다 과거로 돌린 때)에는 `CanClaim`이 false라 7칸 모두 받은 칸, 오늘 받을 칸 없음으로 보인다.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | claimedCount < 0 또는 > 7 | `ArgumentOutOfRangeException`(claimedCount) (이슈 2 그대로) |
| CanClaim | today.Date ≤ LastClaimDate (같은 날·과거) | false |
| TryClaim | `CanClaim(today)`가 false (같은 날·과거) | false, 상태 그대로 |
| IsClaimed | day < 1 또는 day > 7 | `ArgumentOutOfRangeException`(day) (이슈 2 그대로) |
| IsToday | day < 1 또는 day > 7 | `ArgumentOutOfRangeException`(day) (이슈 2 그대로) |

### 정한 것
- 완료 조건 「1일차 보상을 받는다」는 엔티티에서 `TryClaim` 뒤 `ClaimedCount` 1과, 받기 전 `IsToday(1, today)` true로 확인한다. 지급할 칸은 `ClaimAttendanceUseCase`가 `IsToday(day)`가 true인 일차로 찾으므로(이슈 2에서 정함) 1일차 보상이 지급된다. 새 멤버(예: 다음 일차를 돌려주는 메서드)는 만들지 않는다.
- 초기화는 ADR-4대로 `TryClaim`이 받을 때 처리한다. 받기 전에는 `ClaimedCount`가 7 그대로이고, 화면 판정(`IsClaimed`/`IsToday`)이 오늘 날짜로 한 바퀴를 마친 다음 날인지 본다. 그래서 이슈 2에서 쓰이지 않던 `IsClaimed`의 `today` 매개변수를 이제 쓴다.
- 7칸을 받은 뒤 시계를 과거로 돌린 경우는 `CanClaim`이 false이므로 7칸 모두 받은 칸으로 보인다(같은 날과 같은 모양).
- 미래 방향 시계 조작은 ADR-8대로 범위 밖이다.
- `AttendanceManager`, `ClaimAttendanceUseCase`, UI는 바꾸지 않는다(엔티티에 맡김). 싱글톤에 묶여 EditMode 시나리오 대상도 아니다.

## 테스트 시나리오

### 정상
- [x] [정상] Attendance.TryClaim — `2026-12-09`에 7칸째를 받은 출석이면 `2026-12-10`에 받을 때 true를 돌려주고 ClaimedCount 1, LastClaimDate `2026-12-10`이 된다
- [x] [정상] Attendance.IsClaimed — 받은 칸 수 7(마지막 `2026-12-10`)인 출석이면 같은 날 `2026-12-10`에 1~7일차가 모두 true다 (이미 동작)
- [x] [정상] Attendance.IsClaimed — 받은 칸 수 7(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 1~7일차가 모두 false다
- [x] [정상] Attendance.IsToday — 받은 칸 수 7(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 1일차가 true다
- [x] [정상] Attendance.CanClaim — 받은 칸 수 7(마지막 `2026-12-09`)인 출석이면 `2026-12-10`으로 물을 때 true다 (이미 동작)

### 경계
- [x] [경계] Attendance.IsToday — 받은 칸 수 7(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 2~7일차가 모두 false다 (이미 동작)
- [x] [경계] Attendance.IsToday — 받은 칸 수 7(마지막 `2026-12-10`)인 출석이면 같은 날 `2026-12-10`에 1~7일차가 모두 false다 (이미 동작)
- [x] [경계] Attendance.TryClaim — `2026-12-09`에 7칸째를 받은 출석이 `2026-12-10`에 받은 뒤 `2026-12-11`에 다시 받으면 ClaimedCount가 2가 된다
- [x] [경계] Attendance.TryClaim — `2026-12-10`에 7칸째를 받은 출석이면 같은 날 다시 받을 때 false를 돌려주고 ClaimedCount 7 그대로다 (이미 동작)
- [x] [경계] Attendance.CanClaim — `2026-12-10 00:00`에 받은 출석이면 `2026-12-09 23:59`로 물을 때 false다 (이미 동작)
- [x] [경계] Attendance.IsClaimed — 받은 칸 수 7(마지막 `2026-12-10`)인 출석이면 과거 `2026-12-09`에 1~7일차가 모두 true다 (이미 동작)

### 예외
- [x] [예외] Attendance.CanClaim — `2026-12-10`에 받은 출석이면 `2026-12-09`로 물을 때 false다 (이미 동작)
- [x] [예외] Attendance.TryClaim — `2026-12-10`에 3칸째를 받은 출석이면 `2026-12-09`로 받을 때 false를 돌려주고 ClaimedCount 3, LastClaimDate `2026-12-10` 그대로다 (이미 동작)
- [x] [예외] Attendance.IsToday — 받은 칸 수 3(마지막 `2026-12-10`)인 출석이면 `2026-12-09`에 4일차가 false다 (이미 동작)
- [x] [예외] Attendance.TryClaim — `2026-12-10`에 7칸째를 받은 출석이면 `2026-12-09`로 받을 때 false를 돌려주고 ClaimedCount 7, LastClaimDate `2026-12-10` 그대로다 (이미 동작)

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 오늘 7일차를 받은 출석, When 같은 날 1~7일차 상태를 물으면, Then 7칸 모두 받은 칸이다. | [정상] IsClaimed 7칸 같은 날 모두 true, [경계] IsToday 7칸 같은 날 모두 false |
| Given 어제 7일차를 받은 출석, When 오늘 1~7일차 상태를 물으면, Then 모든 칸이 받지 않은 칸이고 1일차가 오늘 받을 칸이다. | [정상] IsClaimed 7칸 다음 날 모두 false, [정상] IsToday 7칸 다음 날 1일차 true, [경계] IsToday 7칸 다음 날 2~7일차 false |
| Given 어제 7일차를 받은 출석, When 오늘 받으면, Then 받은 칸 수가 1이고 1일차 보상을 받는다. | [정상] TryClaim 7칸 다음 날 → ClaimedCount 1, [정상] IsToday 7칸 다음 날 1일차 true(UseCase가 이 일차의 보상을 지급) |
| Given 2026-12-10에 받은 출석, When 2026-12-09로 받을 수 있는지 물으면, Then false다. | [예외] CanClaim `2026-12-10` → `2026-12-09` false |
| Given 2026-12-10에 받은 출석, When 2026-12-09로 받으려 하면, Then false를 돌려주고 상태는 그대로다. | [예외] TryClaim 3칸 과거 날짜, [예외] TryClaim 7칸 과거 날짜 |
| 시그니처에서 | [정상] CanClaim 7칸 다음 날 true, [경계] TryClaim 두 번째 바퀴 1 → 2, [경계] TryClaim 7칸 같은 날 다시, [경계] CanClaim 자정 직전 과거, [경계] IsClaimed 7칸 과거 날짜, [예외] IsToday 과거 날짜 |

## Play로 확인
- [ ] Given 7일차를 받은 다음 날로 기기 시계를 맞춘 상태, When 창을 열면, Then 체크가 모두 지워지고 1일차가 강조된다.
- [ ] Given 오늘 받은 뒤 기기 시계를 하루 전으로 돌린 상태, When 창을 열면, Then `ClaimButton`이 비활성화되어 있다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 65개 통과 (사용자 파일 `docs/harness-flow.excalidraw`는 검사에서 뺌) |
| 시나리오 | OK | 15개(정상 5, 경계 6, 예외 4), 이미 동작 11 |
| Red | OK | 새 15개: 아직 안 함 4, 이미 동작 11 |
| Green | OK | 1번째 시도, 실패 4 → 0 |
| 검증 | OK | EditMode 충족 5 / Play 미확인 2 |
| Refactor | OK | 고칠 것 0 |
| 커밋 | OK | 커밋 해시는 git log 참고 |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given 7일차를 받은 다음 날로 기기 시계를 맞춘 상태, When 창을 열면, Then 체크가 모두 지워지고 1일차가 강조된다.
  - [ ] Given 오늘 받은 뒤 기기 시계를 하루 전으로 돌린 상태, When 창을 열면, Then `ClaimButton`이 비활성화되어 있다.
- 화면 연결: 이번 이슈에서 새로 남은 stub은 없다. 이슈 2에서 남긴 stub(AttendanceManager, ClaimAttendanceUseCase, UI_AttendancePopup, UI_AttendanceSlot)을 구현해야 위 Play 확인을 할 수 있다.
- 기획 에셋: 없음
- 검증이 제안한 시나리오
  - [경계] Attendance.TryClaim — 7칸째를 받은 날과 같은 날 TryClaim이 실패한 뒤 다음 날 다시 받으면 ClaimedCount가 1이 된다
  - [경계] Attendance.IsClaimed — 받은 칸 수 7(마지막 2026-12-09)인 출석이면 2026-12-09 같은 날에는 1~7일차가 모두 true다
  - [경계] Attendance.IsToday — 받은 칸 수 7(마지막 2026-12-09)인 출석이면 2026-12-15에도 1일차만 true다
  - [경계] Attendance.TryClaim — 두 바퀴 연속으로 받으면 ClaimedCount가 7로 돌아온 뒤 다음 날 1이 된다
- Refactor가 알리기만 한 것
  - Attendance.IsNewCycleDay가 안에서 CanClaim을 다시 불러 TryClaim·IsToday에서 CanClaim을 두 번 확인한다(동작 같음, 이득이 작아 그대로 둠)

## 화면 연결과 Play 확인 (2026-12-08)

### 바꾼 것
- 코드 변경 없음. 7일 순환과 시계 되돌림 판정은 `Attendance`에 이미 있고, 이슈 2·3 화면 연결(`AttendanceManager`가 `Today`로 엔티티에 묻고 팝업이 `IsClaimed`/`IsToday`/`CanExecute`로 그림)로 화면에 그대로 드러난다.
- EditMode 99/99 통과, 컴파일 오류 0.

### Play 확인 (Unity Editor, 테스트 계정 `wiring-c@example.com`)
- 기기 시계는 바꾸지 않았다. 대신 같은 상황을 저장 값으로 만들었다: Play 중 `LogInScene`에서 eval로 `LogInOrRegisterUseCase.Execute`를 부르고, PlayerPrefs의 `{이메일}_Attendance_ClaimedCount`·`{이메일}_Attendance_LastClaimDate`를 바꾼 뒤 `GameScene`을 불러 들어갔다(`AttendanceManager.Awake`가 그 값을 불러온다). 창은 HUD `AttendanceButton`에 `ExecuteEvents.pointerClickHandler`를 보내 열었다.
- [x] Given 7일차를 받은 다음 날로 기기 시계를 맞춘 상태, When 창을 열면, Then 체크가 모두 지워지고 1일차가 강조된다. — 저장 값을 (7칸, 어제 `2026-12-07`)로 두고 들어감 = 7일차를 받은 다음 날. eval: 7칸 모두 `Check` 꺼짐, Slot1만 `Highlight` 켜짐, `ClaimButton` 활성, 문구 「오늘 출석 보상을 받으세요.」. 스크린샷(`issue4-cycle-reset.png`)에서 1일차만 노란 강조, 체크 없음.
- [x] Given 오늘 받은 뒤 기기 시계를 하루 전으로 돌린 상태, When 창을 열면, Then `ClaimButton`이 비활성화되어 있다. — 위 창에서 `ClaimButton`을 눌러 1일차를 받고(저장 값 1칸, `2026-12-08`), 저장된 날짜를 내일 `2026-12-09`로 바꾼 뒤 `GameScene`을 다시 불러 들어감 = 오늘 받은 뒤 시계를 하루 전으로 돌린 것과 같은 비교(오늘 < 마지막으로 받은 날). eval: `CanClaimToday=False`, `interactable=False`, Slot1 체크, 강조 칸 없음, 문구 「내일 다시 와 주세요」. 스크린샷(`issue4-clock-back.png`)에서 버튼이 어두워짐.
- 확인 뒤 테스트 계정의 PlayerPrefs 키를 지웠다. Console 오류 0.
