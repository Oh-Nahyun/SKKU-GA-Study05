# 이슈 3. 계정별 출석 저장

- 이슈: `issues.md` 이슈 3
- 관련: US-9, ADR-6
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Attendance/4. Domain/IAttendanceRepository.cs` | interface (저장소 약속) | 새로 |
| `Assets/01_Script/OutGame/Attendance/5. Repository/AttendancePlayerPrefsRepository.cs` | class (저장소 구현) | 새로 (`5. Repository` 폴더도 새로) |
| `Assets/01_Script/OutGame/Attendance/3. Manager/AttendanceManager.cs` | SingletonBehaviour | 변경 (`Awake`, `TryClaim` 동작과 저장소 필드) |
| `Assets/01_Script/Tests/Editor/Attendance/AttendancePlayerPrefsRepositoryTests.cs` | 테스트 | 새로 |

새 기획 에셋은 없다. 보상은 이슈 1의 `Assets/07_Data/AttendanceRewardTable.asset`을 그대로 쓴다.

### IAttendanceRepository
출석 상태를 저장하고 불러오는 저장소의 약속.

```csharp
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
```

- 이메일은 인터페이스에 넣지 않는다. 구현체가 생성자에서 받는다(`UpgradePlayerPrefsRepository`, `PlayerPrebsRepository`와 같다).

### AttendancePlayerPrefsRepository
받은 칸 수와 마지막으로 받은 날을 계정의 이메일을 붙인 키로 PlayerPrefs에 저장하고 불러오는 저장소.

```csharp
public class AttendancePlayerPrefsRepository : IAttendanceRepository
{
    private const string ClaimedCountKeySuffix = "_Attendance_ClaimedCount";
    private const string LastClaimDateKeySuffix = "_Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public AttendancePlayerPrefsRepository(string email);
    public void Save(Attendance attendance);
    public Attendance Load();
}
```

- 키: `{이메일}_Attendance_ClaimedCount`(int), `{이메일}_Attendance_LastClaimDate`(string, `yyyy-MM-dd`, `CultureInfo.InvariantCulture`) (ADR-6).
- `Save`: 받은 칸 수를 `SetInt`로, 마지막으로 받은 날을 `yyyy-MM-dd` 문자열로 저장한다. 마지막으로 받은 날이 없으면 날짜 키를 지운다(`DeleteKey`). 시각은 저장하지 않는다(날짜만).
- `Load`: 두 키를 읽어 `new Attendance(count, date)`를 돌려준다. 날짜는 `DateTime.TryParseExact(…, "yyyy-MM-dd", InvariantCulture, …)`로 읽는다.
- 이 저장소가 PlayerPrefs에 쓰는 키는 위 두 개뿐이다. 그래서 테스트는 이 두 키를 지우면 자신이 쓴 값을 모두 정리한다.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | email이 null 또는 빈 문자열 | `ArgumentException`(email) |
| Save | attendance가 null | `ArgumentNullException`(attendance) |
| Load | 두 키 모두 없음 | 예외 없이 기본 출석(0칸, 날짜 없음) |
| Load | 받은 칸 수가 0 미만 또는 7 초과 | 예외 없이 기본 출석 |
| Load | 날짜 문자열이 `yyyy-MM-dd`로 읽히지 않음 | 예외 없이 기본 출석 |
| Load | 받은 칸 수와 날짜가 맞지 않음(1칸 이상인데 날짜 없음, 0칸인데 날짜 있음) | 예외 없이 기본 출석 |

### AttendanceManager (변경)
출석 보상 테이블과 출석 상태를 들고, 오늘 받을 수 있는지 알려 주고 받으면 알리는 출석 매니저.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LogInSceneName = "LogInScene";                 // 새로 (UpgradeManager·CurrencyManager와 같은 값)

    [SerializeField] private AttendanceRewardTableSO _rewardTable;     // 이슈 1
    private Attendance _attendance;                                      // 이슈 2
    private IAttendanceRepository _repository;                           // 새로

    protected override void Awake();   // 변경: 테이블 검증 → 로그인 이메일 확인(없으면 경고 후 LogInScene) → _repository = new AttendancePlayerPrefsRepository(email) → _attendance = _repository.Load()
    public bool TryClaim();            // 변경: _attendance.TryClaim(Today) 성공 시 _repository.Save(_attendance) → OnAttendanceChanged
}
```

- 나머지 멤버(`Today`, `CanClaimToday`, `OnAttendanceChanged`, `GetReward`, `IsClaimed`, `IsToday`)는 이슈 2 시그니처 그대로다.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Awake | 로그인한 이메일이 없음(`AccountManager.Instance`가 null 또는 `Email`이 비어 있음) | `Debug.LogWarning` 후 `LogInScene`을 불러오고 출석을 만들지 않음 |
| TryClaim | 오늘 받을 수 없음 | false, 저장하지 않음, 이벤트 없음 |

### AttendancePlayerPrefsRepositoryTests (테스트 고정 장치)
출석 저장소가 계정별 PlayerPrefs 키로 출석을 저장하고, 없거나 깨진 값은 기본 출석으로 불러오는지 확인하는 테스트.

```csharp
public class AttendancePlayerPrefsRepositoryTests
{
    private const string EmailA = "attendance-test-a@example.com";
    private const string EmailB = "attendance-test-b@example.com";

    [SetUp] public void SetUp();          // 두 테스트 이메일의 출석 키 4개를 지워 깨끗하게 시작한다
    [TearDown] public void TearDown();    // 두 테스트 이메일의 출석 키 4개를 지운다(테스트가 쓴 PlayerPrefs 키 정리)
    private static void DeleteKeys(string email);   // {email}_Attendance_ClaimedCount, {email}_Attendance_LastClaimDate를 PlayerPrefs.DeleteKey
}
```

- 테스트는 실제 계정 키와 겹치지 않는 테스트 전용 이메일 두 개만 쓴다. 깨진 값을 넣는 시나리오도 이 두 이메일의 키에만 쓴다.
- 끝날 때 `TearDown`에서 자신이 쓴 키를 지운다(완료 조건 「테스트는 끝날 때 자신이 쓴 PlayerPrefs 키를 지운다」). `PlayerPrefs.DeleteAll`은 쓰지 않는다(다른 계정의 실제 저장 값을 지우지 않기 위해).

### 정한 것
- 이슈 2 문서가 「칸 수와 날짜가 서로 맞지 않는 값은 이슈 3 저장소에서 기본값으로 처리한다」고 넘겼으므로, `Load`는 1칸 이상인데 날짜가 없거나 0칸인데 날짜가 있으면 기본 출석을 돌려준다. `Attendance` 생성자는 바꾸지 않는다.
- 마지막으로 받은 날이 없는 출석을 저장하면 빈 문자열을 남기지 않고 날짜 키를 지운다. 「날짜 없음」을 키가 없는 것 하나로만 나타낸다.
- 저장소가 쓰는 키를 두 개로 묶어 둬서, 테스트 정리(`TearDown`)가 그 두 키만 지우면 되도록 했다. 키 이름이 스펙과 같은지는 시나리오로 확인한다.
- 키 앞의 이메일은 `AccountManager.Email`을 그대로 쓴다(`Account`가 이미 소문자로 정규화한다). 저장소에서 다시 바꾸지 않는다.
- `AttendanceManager`는 싱글톤에 묶여 EditMode 시나리오 대상이 아니다(`UpgradeManager`와 같다). 불러오기·저장 시점은 「Play로 확인」에서 본다. 지금 `AttendanceManager`의 `Today`/`CanClaimToday`/`IsClaimed`/`IsToday`/`TryClaim`은 이슈 2의 `NotImplementedException` stub이므로, 이 이슈의 Play 확인은 이슈 2의 화면 연결이 끝난 뒤에 할 수 있다.
- 이 이슈에서 `ClaimAttendanceUseCase`는 바꾸지 않는다. 「재화 먼저 지급 → 출석 저장」 순서(ADR-6)는 이슈 2에서 정한 `Execute`(지급 → `AttendanceManager.TryClaim`)와 이번 `TryClaim` 안의 저장으로 채운다.

## 테스트 시나리오

### 정상
- [x] [정상] AttendancePlayerPrefsRepository.Save — 이메일 A로 받은 칸 수 3, 마지막으로 받은 날 `2026-12-08`인 출석을 저장한 뒤 이메일 A로 새로 만든 저장소에서 불러오면 ClaimedCount 3, LastClaimDate `2026-12-08`이다
- [x] [정상] AttendancePlayerPrefsRepository.Save — 이메일 A로 받은 칸 수 3, 마지막으로 받은 날 `2026-12-08`인 출석을 저장하면 PlayerPrefs의 `{A}_Attendance_ClaimedCount`가 3, `{A}_Attendance_LastClaimDate`가 `"2026-12-08"`이다
- [x] [정상] AttendancePlayerPrefsRepository.Save — 이메일 A로 (1칸, `2026-12-09`)을 저장한 뒤 (2칸, `2026-12-10`)을 저장하고 불러오면 ClaimedCount 2, LastClaimDate `2026-12-10`이다
- [x] [정상] AttendancePlayerPrefsRepository.Load — 이메일 A로 (3칸, `2026-12-08`), 이메일 B로 (1칸, `2026-12-10`)을 저장하면 이메일 A로 불러올 때 ClaimedCount 3, LastClaimDate `2026-12-08`이다

### 경계
- [x] [경계] AttendancePlayerPrefsRepository.Load — 저장한 적 없는 이메일 A로 불러오면 ClaimedCount 0, LastClaimDate null이다
- [x] [경계] AttendancePlayerPrefsRepository.Load — 이메일 A로 (3칸, `2026-12-08`)을 저장한 뒤 이메일 B로 불러오면 ClaimedCount 0, LastClaimDate null이다
- [x] [경계] AttendancePlayerPrefsRepository.Save — 기본 출석(0칸, 날짜 없음)을 저장하고 불러오면 ClaimedCount 0, LastClaimDate null이다
- [x] [경계] AttendancePlayerPrefsRepository.Save — 받은 칸 수 7, 마지막으로 받은 날 `2026-12-10`인 출석을 저장하고 불러오면 ClaimedCount 7, LastClaimDate `2026-12-10`이다
- [x] [경계] AttendancePlayerPrefsRepository.Save — 마지막으로 받은 날이 `2026-12-08 15:30`인 출석을 저장하고 불러오면 LastClaimDate가 `2026-12-08 00:00`이다
- [x] [경계] AttendancePlayerPrefsRepository.Save — 이메일 A로 (3칸, `2026-12-08`)을 저장한 뒤 기본 출석(0칸, 날짜 없음)을 저장하면 `{A}_Attendance_LastClaimDate` 키가 없다
- [x] [경계] AttendancePlayerPrefsRepository.Load — 이메일 A로 (3칸, `2026-12-08`)을 저장한 뒤 `{A}_Attendance_ClaimedCount`와 `{A}_Attendance_LastClaimDate` 두 키를 지우고 불러오면 ClaimedCount 0, LastClaimDate null이다

### 예외
- [x] [예외] AttendancePlayerPrefsRepository.Load — `{A}_Attendance_ClaimedCount`가 8, `{A}_Attendance_LastClaimDate`가 `"2026-12-08"`이면 ClaimedCount 0, LastClaimDate null이다
- [x] [예외] AttendancePlayerPrefsRepository.Load — `{A}_Attendance_ClaimedCount`가 -1, `{A}_Attendance_LastClaimDate`가 `"2026-12-08"`이면 ClaimedCount 0, LastClaimDate null이다
- [x] [예외] AttendancePlayerPrefsRepository.Load — `{A}_Attendance_ClaimedCount`가 3, `{A}_Attendance_LastClaimDate`가 `"not-a-date"`이면 ClaimedCount 0, LastClaimDate null이다
- [x] [예외] AttendancePlayerPrefsRepository.Load — `{A}_Attendance_ClaimedCount`가 3이고 `{A}_Attendance_LastClaimDate` 키가 없으면 ClaimedCount 0, LastClaimDate null이다
- [x] [예외] AttendancePlayerPrefsRepository.Load — `{A}_Attendance_ClaimedCount`가 0이고 `{A}_Attendance_LastClaimDate`가 `"2026-12-08"`이면 ClaimedCount 0, LastClaimDate null이다
- [x] [예외] AttendancePlayerPrefsRepository 생성자 — 이메일이 null이면 ArgumentException을 던진다
- [x] [예외] AttendancePlayerPrefsRepository 생성자 — 이메일이 빈 문자열 `""`이면 ArgumentException을 던진다
- [x] [예외] AttendancePlayerPrefsRepository.Save — 출석이 null이면 ArgumentNullException을 던진다

모든 시나리오는 `AttendancePlayerPrefsRepositoryTests`의 테스트 전용 이메일 A(`attendance-test-a@example.com`)·B(`attendance-test-b@example.com`)만 쓰고, `TearDown`에서 두 이메일의 출석 키를 지운다.

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 받은 칸 수 3, 마지막으로 받은 날 2026-12-08인 출석, When 저장한 뒤 같은 이메일로 불러오면, Then 받은 칸 수 3, 마지막으로 받은 날 2026-12-08이다. | [정상] Save → 새 저장소로 Load (3칸, `2026-12-08`) |
| Given 저장한 적 없는 이메일, When 불러오면, Then 받은 칸 수 0, 마지막으로 받은 날 없음이다. | [경계] Load 저장한 적 없는 이메일 |
| Given 받은 칸 수가 범위 밖이거나 날짜 문자열이 깨진 저장 값, When 불러오면, Then 기본 출석(0칸, 날짜 없음)이다. | [예외] Load 칸 수 8, [예외] Load 칸 수 -1, [예외] Load `"not-a-date"` |
| Given A 이메일로 저장한 출석, When B 이메일로 불러오면, Then B는 기본 출석이다. | [경계] A 저장 → B Load |
| 테스트는 끝날 때 자신이 쓴 PlayerPrefs 키를 지운다. | 테스트 고정 장치 `TearDown`(두 테스트 이메일의 두 키 삭제), [정상] Save 키 이름 확인, [경계] 두 키를 지우면 기본 출석 |
| 시그니처에서 | [정상] 덮어쓰기, [정상] B 저장이 A에 영향 없음, [경계] 기본 출석 저장, [경계] 7칸 저장, [경계] 시각 버림, [경계] 날짜 없음이면 날짜 키 삭제, [예외] 칸 수·날짜 불일치 2종, [예외] 생성자 null·빈 이메일, [예외] Save(null) |

## Play로 확인
- [ ] Given 오늘 1일차를 받은 상태, When Play를 멈췄다 다시 시작해 같은 계정으로 들어가 창을 열면, Then 1일차가 체크되어 있고 `ClaimButton`이 비활성화되어 있다.
- [ ] Given A 계정으로 1일차를 받은 상태, When B 계정으로 로그인해 창을 열면, Then B는 1일차가 오늘 받을 칸이다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 80개 통과 (사용자 파일 `docs/harness-flow.excalidraw`는 검사에서 뺌) |
| 시나리오 | OK | 19개(정상 4, 경계 7, 예외 8), 이미 동작 0 |
| Red | OK | 새 19개: 구현 없음 19 |
| Green | OK | 1번째 시도, 실패 19 → 0 |
| 검증 | OK | EditMode 충족 5 / Play 미확인 2 |
| Refactor | OK | 고칠 것 0 |
| 커밋 | OK | 커밋 해시는 git log 참고 |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given 오늘 1일차를 받은 상태, When Play를 멈췄다 다시 시작해 같은 계정으로 들어가 창을 열면, Then 1일차가 체크되어 있고 `ClaimButton`이 비활성화되어 있다.
  - [ ] Given A 계정으로 1일차를 받은 상태, When B 계정으로 로그인해 창을 열면, Then B는 1일차가 오늘 받을 칸이다.
- 화면 연결: AttendanceManager.Awake(로그인 이메일로 저장소 만들어 불러오기, 이메일 없으면 로그인 씬), TryClaim(성공 뒤 저장), Today, CanClaimToday, IsClaimed, IsToday가 아직 stub
- 기획 에셋: 없음
- 검증이 제안한 시나리오
  - [경계] Load — 저장된 값이 7칸, 2026-12-10이면 그대로 읽는다
  - [예외] Load — 날짜가 빈 문자열이면 기본 출석
  - [예외] Load — 날짜가 "2026-12-08 15:30"이면 기본 출석(yyyy-MM-dd만 허용)
  - [경계] Save — 시스템 문화권이 달라도 "2026-12-08" 형식으로 저장
- Refactor가 알리기만 한 것: AttendanceManager.LogInSceneName과 _repository는 Awake·TryClaim 구현 때 쓸 자리라 아직 쓰이지 않음

## 화면 연결과 Play 확인 (2026-12-08)

### 바꾼 것
- `AttendanceManager.Awake`: 테이블 검증 뒤 `AccountManager.Instance.Email`을 확인하고, 없으면 `Debug.LogWarning` 후 `LogInScene`을 불러 출석을 만들지 않는다(`CurrencyManager`·`UpgradeManager`와 같은 방식). 있으면 `_repository = new AttendancePlayerPrefsRepository(email)`, `_attendance = _repository.Load()`.
- `AttendanceManager.TryClaim`: `_attendance.TryClaim(Today)`가 성공하면 `_repository.Save(_attendance)` 뒤 `OnAttendanceChanged`. 실패하면 저장·알림 없이 false.
- 나머지 화면 연결(UseCase, 팝업, 칸)은 issue-2.md의 같은 절에 적었다. EditMode 99/99 통과, 컴파일 오류 0.

### Play 확인 (Unity Editor, 테스트 계정 `wiring-a@example.com`, `wiring-b@example.com`)
- [x] Given 오늘 1일차를 받은 상태, When Play를 멈췄다 다시 시작해 같은 계정으로 들어가 창을 열면, Then 1일차가 체크되어 있고 `ClaimButton`이 비활성화되어 있다. — A로 1일차를 받고 Play를 멈춘 뒤 다시 시작해 A로 로그인·`GameScene` 진입, 창을 열어 eval: Slot1 `Check`·`DoneCover` 켜짐, 강조 칸 없음, `interactable=False`, 문구 「내일 다시 와 주세요」, 젬 10 유지.
- [x] Given A 계정으로 1일차를 받은 상태, When B 계정으로 로그인해 창을 열면, Then B는 1일차가 오늘 받을 칸이다. — Play를 다시 시작해 B로 가입·로그인(이때 A의 `…_Attendance_ClaimedCount`는 1), 창을 열어 eval: Slot1 `Highlight`·`ReadyBg` 켜짐, 체크 없음, `interactable=True`, 문구 「오늘 출석 보상을 받으세요.」, 젬 0.
- 확인 뒤 두 테스트 계정의 PlayerPrefs 키를 모두 지웠다.
