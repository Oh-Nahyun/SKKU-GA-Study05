# 이슈 2. 오늘 칸 보상 수령

- 이슈: `issues.md` 이슈 2
- 관련: US-2, US-3, US-4, US-8, US-9, ADR-1, ADR-2, ADR-3, ADR-10
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs` | class (엔티티) | 새로 |
| `Assets/01_Script/OutGame/Attendance/3. Manager/AttendanceManager.cs` | SingletonBehaviour | 변경 |
| `Assets/01_Script/OutGame/Attendance/2. UseCase/ClaimAttendanceUseCase.cs` | class (UseCase) | 새로 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 변경 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | MonoBehaviour | 변경 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | 테스트 | 새로 |

새 기획 에셋은 없다. 보상은 이슈 1의 `Assets/07_Data/AttendanceRewardTable.asset`을 그대로 쓴다.

### Attendance
받은 칸 수와 마지막으로 받은 날을 들고, 오늘 받을 수 있는지와 칸 상태를 판정하는 출석 엔티티.

```csharp
public class Attendance
{
    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);
    public bool CanClaim(DateTime today);
    public bool TryClaim(DateTime today);
    public bool IsClaimed(int day, DateTime today);
    public bool IsToday(int day, DateTime today);
}
```

- 한 바퀴의 칸 수는 이슈 1의 `AttendanceRewardTableSO.DaysPerCycle`(7)을 그대로 쓴다(같은 Domain 안).
- 날짜는 `.Date`로 비교하고 `LastClaimDate`에는 `today.Date`를 넣는다(ADR-3, 자정 기준).
- `CanClaim(today)`: 한 번도 받지 않았거나 `today.Date > LastClaimDate`일 때 true (ADR-8의 규칙. 과거 날짜 시나리오는 이슈 4에서 다룬다).
- `TryClaim(today)`: `CanClaim`이 true면 `ClaimedCount`를 하나 올리고 `LastClaimDate = today.Date`.
- `IsClaimed(day, today)`: `day <= ClaimedCount`.
- `IsToday(day, today)`: `CanClaim(today)`이고 `day == ClaimedCount + 1`.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | claimedCount < 0 또는 > 7 | `ArgumentOutOfRangeException`(claimedCount) |
| TryClaim | `CanClaim(today)`가 false (같은 날 다시) | false, 상태 그대로 |
| IsClaimed | day < 1 또는 day > 7 | `ArgumentOutOfRangeException`(day) |
| IsToday | day < 1 또는 day > 7 | `ArgumentOutOfRangeException`(day) |

이슈 4에서: 받은 칸 수가 7일 때 다음 날 0으로 돌리고 1일차를 받는 규칙, 7칸을 다 받은 다음 날의 `IsClaimed`/`IsToday`, 과거 날짜 시나리오.

### AttendanceManager (변경)
출석 보상 테이블과 출석 상태를 들고, 오늘 받을 수 있는지 알려 주고 받으면 알리는 출석 매니저.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;   // 이슈 1
    private Attendance _attendance;                                    // 새로: 이 이슈는 메모리에만(저장은 이슈 3)

    public DateTime Today { get; }             // => DateTime.Now.Date
    public bool CanClaimToday { get; }         // => _attendance.CanClaim(Today)
    public event Action OnAttendanceChanged;

    protected override void Awake();           // 이슈 1 + _attendance = new Attendance()
    public Currency GetReward(int day);        // 이슈 1
    public bool IsClaimed(int day);            // => _attendance.IsClaimed(day, Today)
    public bool IsToday(int day);              // => _attendance.IsToday(day, Today)
    public bool TryClaim();                    // _attendance.TryClaim(Today) 성공 시 OnAttendanceChanged
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| TryClaim | 오늘 받을 수 없음 | false, 이벤트 없음 |
| IsClaimed / IsToday | day < 1 또는 > 7 | `ArgumentOutOfRangeException`(day) (엔티티가 던짐) |

### ClaimAttendanceUseCase
오늘 받을 칸의 재화를 지급하고 출석 상태를 바꾸는 수령 시나리오.

```csharp
public class ClaimAttendanceUseCase
{
    public bool CanExecute();    // => AttendanceManager.Instance.CanClaimToday
    public bool Execute();       // CanExecute 재확인 → 오늘 칸(IsToday인 day)의 GetReward → CurrencyManager.Add → AttendanceManager.TryClaim
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Execute | `CanExecute()`가 false | false, 재화·출석 그대로 |

### UI_AttendancePopup (변경)
출석 창을 열고 닫으며 7칸에 보상과 받은 상태를 그리고, 수령 버튼으로 오늘 칸을 받는 UI.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 이슈 1 필드: _popupRoot, _closeButton, _slots, _goldIcon, _gemIcon
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private string _readyMessage;             // 프리팹의 MessageText 기본 문구를 Start에서 기억

    private void Start();                     // + 수령 버튼, OnAttendanceChanged 구독
    private void OnDestroy();                 // + 구독 해제
    public void Open();                       // 칸 보상과 상태를 그리고 연다
    public void Close();
    private void OnClaimButtonClicked();      // _claimUseCase.Execute()
    private void Refresh();                   // 칸 상태, ClaimButton.interactable, MessageText
}
```

- 받을 수 있으면 `MessageText`는 프리팹 기본 문구(「오늘 출석 보상을 받으세요.」), 받을 수 없으면 「내일 다시 와 주세요」.

### UI_AttendanceSlot (변경)
출석 칸 하나에 일차, 재화 아이콘, 금액과 받은 칸·오늘 칸 표시를 그리는 UI.

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    // 이슈 1 필드: _dayText, _coinImage
    [SerializeField] private GameObject _check;        // Check (자식 CheckIcon 포함)
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;

    public void SetReward(int day, Currency reward, Sprite icon, string currencyName);   // 이슈 1
    public void SetState(bool isClaimed, bool isToday);
}
```

### 정한 것
- `DaysPerCycle`을 `Attendance`에 다시 두지 않고 이슈 1의 `AttendanceRewardTableSO.DaysPerCycle`을 쓴다(이슈 1 문서에서 정한 대로).
- `IsToday`는 오늘 받을 수 있을 때만 true다. 오늘 이미 받았으면 다음 칸을 강조하지 않는다(「받을 수 있음」 용어 정의와 US-8을 따름).
- 생성자는 칸 수 범위만 검증한다(issues.md 이슈 2). 칸 수와 날짜가 서로 맞지 않는 값(1칸인데 날짜 없음 등)은 막지 않는다. 저장 값 검증은 이슈 3 저장소에서 기본값으로 처리한다.
- UI가 칸 상태를 그리려면 오늘 기준 판정이 필요해 `AttendanceManager`에 `IsClaimed(day)`/`IsToday(day)`를 더한다(issues.md 목록에 없는 Manager 멤버). `IReadOnlyAttendance`는 만들지 않는다.
- UseCase는 지급할 칸을 `IsToday(day)`가 true인 일차로 찾는다(다음 칸 규칙을 Domain에만 둠).
- `ClaimAttendanceUseCase`, `AttendanceManager`는 싱글톤에 묶여 EditMode 시나리오 대상이 아니다(`PurchaseUpgradeUseCase`와 같다). 「Play로 확인」에서 본다.

## 테스트 시나리오

### 정상
- [x] [정상] Attendance 생성자 — 받은 칸 수 3, 마지막으로 받은 날 `2026-12-08`이면 ClaimedCount 3, LastClaimDate `2026-12-08`인 출석을 만든다
- [x] [정상] Attendance.CanClaim — 한 번도 받지 않은 출석(0칸, 날짜 없음)이면 `2026-12-10`으로 물을 때 true를 돌려준다
- [x] [정상] Attendance.TryClaim — 한 번도 받지 않은 출석이면 `2026-12-10`에 받을 때 true를 돌려주고 ClaimedCount 1, LastClaimDate `2026-12-10`이 된다
- [x] [정상] Attendance.TryClaim — `2026-12-09`에 1칸을 받은 출석이면 `2026-12-10`에 받을 때 ClaimedCount가 2가 된다
- [x] [정상] Attendance.TryClaim — `2026-12-07`에 3칸째를 받은 출석이면 `2026-12-10`에 받을 때 ClaimedCount가 4가 된다
- [x] [정상] Attendance.IsClaimed — 받은 칸 수 2(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 1일차와 2일차가 true다
- [x] [정상] Attendance.IsToday — 받은 칸 수 2(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 3일차가 true다

### 경계
- [x] [경계] Attendance 생성자 — 인자 없이 만들면 ClaimedCount 0, LastClaimDate null이다
- [x] [경계] Attendance 생성자 — 받은 칸 수 7이면 ClaimedCount 7인 출석을 만든다
- [x] [경계] Attendance.CanClaim — `2026-12-10 23:59`에 받은 출석이면 `2026-12-11 00:00`으로 물을 때 true다
- [x] [경계] Attendance.CanClaim — `2026-12-10 00:00`에 받은 출석이면 `2026-12-10 23:59`로 물을 때 false다
- [x] [경계] Attendance.TryClaim — `2026-12-09`에 6칸째를 받은 출석이면 `2026-12-10`에 받을 때 ClaimedCount가 7이 된다
- [x] [경계] Attendance.IsClaimed — 받은 칸 수 2(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 3일차가 false다
- [x] [경계] Attendance.IsClaimed — 한 번도 받지 않은 출석이면 `2026-12-10`에 1일차가 false다
- [x] [경계] Attendance.IsToday — 한 번도 받지 않은 출석이면 `2026-12-10`에 1일차가 true다
- [x] [경계] Attendance.IsToday — 받은 칸 수 2(마지막 `2026-12-09`)인 출석이면 `2026-12-10`에 2일차와 4일차가 false다
- [x] [경계] Attendance.IsToday — 받은 칸 수 2(마지막 `2026-12-10`)인 출석이면 같은 날 `2026-12-10`에 3일차가 false다

### 예외
- [x] [예외] Attendance 생성자 — 받은 칸 수 -1이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance 생성자 — 받은 칸 수 8이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance.CanClaim — `2026-12-10`에 1칸을 받은 출석이면 같은 날 `2026-12-10`으로 물을 때 false다
- [x] [예외] Attendance.TryClaim — `2026-12-10`에 1칸을 받은 출석이면 같은 날 다시 받을 때 false를 돌려주고 ClaimedCount 1, LastClaimDate `2026-12-10` 그대로다
- [x] [예외] Attendance.IsClaimed — 일차 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance.IsClaimed — 일차 8이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance.IsToday — 일차 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance.IsToday — 일차 8이면 ArgumentOutOfRangeException을 던진다

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 한 번도 받지 않은 출석, When 아무 날짜로 받을 수 있는지 물으면, Then true다. | [정상] CanClaim 0칸 `2026-12-10` |
| Given 한 번도 받지 않은 출석, When 오늘 받으면, Then 받은 칸 수가 1이고 마지막으로 받은 날이 오늘이다. | [정상] TryClaim 처음 받음 |
| Given 오늘 1칸을 받은 출석, When 같은 날 다시 받으면, Then false를 돌려주고 받은 칸 수는 1 그대로다. | [예외] TryClaim 같은 날 다시, [예외] CanClaim 같은 날 |
| Given 어제 받은 출석, When 오늘 받으면, Then 받은 칸 수가 하나 는다. | [정상] TryClaim `2026-12-09` 1칸 → 2 |
| Given 사흘 전에 3칸째를 받은 출석, When 오늘 받으면, Then 빠진 날과 상관없이 4칸째를 받는다. | [정상] TryClaim `2026-12-07` 3칸 → 4 |
| Given 받은 칸 수가 2인 출석, When 1·2·3일차의 상태를 물으면, Then 1·2일차는 받은 칸, 3일차는 오늘 받을 칸이다. | [정상] IsClaimed 1·2일차, [정상] IsToday 3일차, [경계] IsClaimed 3일차 false |
| Given 받은 칸 수가 0 미만이거나 7 초과인 값, When 출석을 만들면, Then 예외가 난다. | [예외] 생성자 -1, [예외] 생성자 8 |
| 시그니처에서 | [정상] 생성자 값 보관, [경계] 생성자 기본값·7, [경계] 자정 전후 CanClaim, [경계] TryClaim 6 → 7, [경계] IsClaimed 0칸, [경계] IsToday 0칸·2·4일차·이미 받은 날, [예외] IsClaimed/IsToday 일차 0·8 |

## Play로 확인
- [ ] Given 처음 출석하는 계정, When 출석 창을 열면, Then 1일차 칸에 `Highlight`와 `ReadyBg`가 켜져 있다.
- [ ] Given 1일차가 강조된 창, When `ClaimButton`을 누르면, Then HUD 젬이 10 늘고 1일차 칸에 체크와 `DoneCover`가 켜진다.
- [ ] Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`이 비활성화되고 `MessageText`가 "내일 다시 와 주세요"다.
- [ ] Given 수령 가능한 창, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다.

## 자율 루프 STOP
- 날짜: 2026-12-08
- 단계: 커밋
- 이유: 이슈 밖 변경: docs/harness-flow.excalidraw (루프 도중 15:06에 새로 생긴 추적 안 된 파일)
- 지난 단계: 사전 점검 OK(기존 40개 통과), 시나리오 OK(25개), Red OK(새 25개, 구현 없음 25), Green OK(1번째 시도, 실패 25 → 0), 검증 OK(EditMode 충족 7 / Play 미확인 4), Refactor OK(고칠 것 0)
- 커밋 전 테스트: 65개 통과, 0개 실패(40 + 25 기대와 같음)
- 마지막 JSON:
  ```json
  { "stage": "commit", "status": "STOP", "issue": 2, "tests": { "passed": 65, "failed": 0 }, "out_of_issue": ["docs/harness-flow.excalidraw"], "stop_reason": "이슈 밖 변경: docs/harness-flow.excalidraw" }
  ```

### 사람이 할 일
- `docs/harness-flow.excalidraw`를 따로 처리(커밋하거나 옮김)한 뒤 이슈 2 파일만 커밋한다.
- 「Play로 확인」 완료 조건
  - [ ] Given 처음 출석하는 계정, When 출석 창을 열면, Then 1일차 칸에 `Highlight`와 `ReadyBg`가 켜져 있다.
  - [ ] Given 1일차가 강조된 창, When `ClaimButton`을 누르면, Then HUD 젬이 10 늘고 1일차 칸에 체크와 `DoneCover`가 켜진다.
  - [ ] Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`이 비활성화되고 `MessageText`가 "내일 다시 와 주세요"다.
  - [ ] Given 수령 가능한 창, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다.
- 화면 연결: 아직 `NotImplementedException`인 stub — AttendanceManager.Today, CanClaimToday, IsClaimed, IsToday, TryClaim, Awake / ClaimAttendanceUseCase.CanExecute, Execute / UI_AttendancePopup.OnClaimButtonClicked, Refresh / UI_AttendanceSlot.SetState. 그리고 새 [SerializeField] 필드의 Inspector 연결. (AttendanceManager.Awake·UI_AttendancePopup.Refresh가 예외를 던지므로 지금 Play하면 출석 창이 깨질 수 있다.)
- 검증이 제안한 시나리오
  - [경계] Attendance.TryClaim — 시각이 포함된 `2026-12-10 15:30`에 받으면 LastClaimDate가 `2026-12-10 00:00`(Date만 저장)이 된다
  - [경계] Attendance.IsClaimed — 받은 칸 수 7인 출석이면 `2026-12-10`에 7일차가 true다
  - [경계] Attendance.IsToday — 한 번도 받지 않은 출석이면 `2026-12-10`에 7일차가 false다
  - [경계] Attendance.CanClaim — 마지막으로 받은 날이 `2026-12-11`인 출석이면 `2026-12-10`으로 물을 때 false다 (이슈 4와 겹침)
  - [경계] Attendance.TryClaim — 받은 칸 수 7인 출석이 다음 날 받을 때의 동작 (이슈 4 순환 규칙)
- Refactor가 알리기만 한 것
  - Attendance.IsClaimed의 today 매개변수가 쓰이지 않음(public 시그니처라 그대로 둠)
  - AttendanceManager.GetReward의 일차 범위 검사와 Attendance.ValidateDay가 중복(합치려면 시그니처 변경 필요)

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 40개 통과 |
| 시나리오 | OK | 25개(정상 7, 경계 10, 예외 8), 이미 동작 0 |
| Red | OK | 새 25개: 구현 없음 25 |
| Green | OK | 1번째 시도, 실패 25 → 0 |
| 검증 | OK | EditMode 충족 7 / Play 미확인 4 |
| Refactor | OK | 고칠 것 0 |
| 커밋 | OK | 위 STOP의 `docs/harness-flow.excalidraw`는 사용자 파일이라 커밋에서 빼고, 사용자 지시로 이슈 2 파일만 커밋 |

사람이 할 일은 위 「자율 루프 STOP」 절의 「사람이 할 일」과 같다.

## 화면 연결과 Play 확인 (2026-12-08)

### 바꾼 것
- `AttendanceManager`: `Today`(`DateTime.Now.Date`), `CanClaimToday`, `IsClaimed`, `IsToday`를 출석 엔티티에 맡겨 구현. `TryClaim`은 성공하면 저장한 뒤 `OnAttendanceChanged`를 알린다(저장과 `Awake`는 이슈 3 절 참고).
- `ClaimAttendanceUseCase`: `CanExecute`는 `CanClaimToday`. `Execute`는 `CanExecute`를 다시 확인 → `IsToday`가 true인 일차를 찾아 `GetReward` → `CurrencyManager.Add` → `AttendanceManager.TryClaim`. 오늘 칸을 찾지 못하면 false.
- `UI_AttendancePopup`: `Start`에서 `MessageText`의 프리팹 기본 문구를 `_readyMessage`로 기억하고, `ClaimButton` 클릭과 `OnAttendanceChanged`를 구독(해제는 `OnDestroy`). `Open`이 칸 보상을 그린 뒤 `Refresh`를 부른다. `Refresh`는 칸 상태(`SetState`), `ClaimButton.interactable`, `MessageText`(받을 수 있으면 기본 문구, 아니면 「내일 다시 와 주세요」)를 그린다. 문구는 private const `TomorrowMessage`로 뒀다(public·protected 시그니처 변경 없음).
- `UI_AttendanceSlot.SetState`: 받은 칸이면 `Check`·`DoneCover`, 오늘 칸이면 `Highlight`·`ReadyBg`를 켠다.
- GameScene Inspector 연결: 이슈 1처럼 `UI_AttendancePopup`·`UI_AttendanceSlot`은 씬의 프리팹 인스턴스에 더한 컴포넌트라 씬에서 연결했다. `_claimButton` = `Window/ClaimButton`, `_messageText` = `Window/MessageText`, 칸마다 `_check` = `Check`, `_doneCover` = `Check/DoneCover`, `_highlight` = `Highlight`, `_readyBg` = `Highlight/ReadyBg`.
  - `Slot7`에는 `ReadyBg`가 없고 같은 자리에 `Highlight/ReadyGlow`가 있어 그것을 `_readyBg`로 연결했다.
  - 씬을 저장할 때 Unity가 다른 값도 다시 썼다: 팝업 칸들의 레이아웃이 정하는 RectTransform 값(앵커·크기·위치)이 0으로 바뀌었고, `GameManager`의 코드에 없는 옛 필드 `_clickPower`·`_autoPower`가 빠졌다. Play 화면(아래 스크린샷)은 이전과 같게 보인다.
- 이슈 5의 자동 열기(`Start`에서 `CanClaimToday`면 `Open`)는 이번 범위가 아니라 넣지 않았다.
- EditMode 99/99 통과, 컴파일 오류 0.

### Play 확인 (Unity Editor, 테스트 계정 `wiring-a@example.com`)
- 로그인은 Play 중 `LogInOrRegisterUseCase.Execute`를 eval로 부른 뒤 `GameScene`을 불러 들어갔다. 버튼은 이슈 1처럼 EventSystem의 클릭 이벤트(`ExecuteEvents.pointerClickHandler`)로 눌렀다.
- [x] Given 처음 출석하는 계정, When 출석 창을 열면, Then 1일차 칸에 `Highlight`와 `ReadyBg`가 켜져 있다. — eval: Slot1 `Highlight`·`ReadyBg` 켜짐, 다른 칸은 모두 꺼짐, `ClaimButton` 활성, 문구 「오늘 출석 보상을 받으세요.」. 스크린샷에서 1일차가 노란 강조.
- [x] Given 1일차가 강조된 창, When `ClaimButton`을 누르면, Then HUD 젬이 10 늘고 1일차 칸에 체크와 `DoneCover`가 켜진다. — eval: 젬 0 → 10, HUD 젬 텍스트 `10`, Slot1 `Check`·`DoneCover` 켜짐·강조 꺼짐. 스크린샷에서 1일차에 체크와 회색 덮개, HUD 젬 10.
- [x] Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`이 비활성화되고 `MessageText`가 "내일 다시 와 주세요"다. — eval: `interactable=False`, 문구 「내일 다시 와 주세요」. 스크린샷에서 버튼이 어두워짐.
- [x] Given 수령 가능한 창, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다. — 한 프레임 안에 클릭 이벤트 5번을 보낸 뒤 `onClick.Invoke()`를 3번 더 불러도(비활성 버튼을 건너뛰는 경우) 젬은 10 그대로. PlayerPrefs 출석 칸 수 1, 날짜 `2026-12-08`.
- 확인 뒤 테스트 계정 두 개(`wiring-a`, `wiring-b`)의 PlayerPrefs 키(`Auth_…`, `…_Currency_…`, `…_Attendance_…`)를 지웠다. Console 오류 0.
