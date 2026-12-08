# 출석체크 PRD

- 원본 기능 정의: `spec-original.md`
- 확정 스펙: `spec-fixed.md`

## 1. 개요

### 목적
플레이어가 하루에 한 번 게임에 들어올 이유를 만든다. 매일 출석하면 골드나 젬을 받고, 7일이 한 바퀴다.

### 핵심 동작
- 하루에 한 번, 받은 다음 칸의 보상을 받는다. 빠진 날이 있어도 진행은 끊기지 않는다(누적 출석).
- 하루는 기기 로컬 시간 자정에 바뀐다.
- 7일차를 받은 다음 날 1일차부터 다시 시작한다.
- 출석 창은 HUD의 출석 버튼으로 열고, GameScene에 들어올 때 받을 수 있으면 자동으로 열린다.
- 받을 수 있을 때는 HUD 출석 버튼에 RedDot이 켜진다.

### 보상

| 1일차 | 2일차 | 3일차 | 4일차 | 5일차 | 6일차 | 7일차 |
| --- | --- | --- | --- | --- | --- | --- |
| 젬 10 | 젬 20 | 골드 1,000 | 젬 50 | 젬 100 | 젬 500 | 젬 1,000 |

### 성공 기준
- `spec-fixed.md`의 출석 규칙과 엣지 케이스가 EditMode 테스트로 검증된다.
- 하루에 두 번 이상 보상을 받을 수 없다(시계를 되돌리거나 버튼을 연타해도).
- 계정마다 출석 진행이 따로 저장되고, 앱을 다시 켜도 유지된다.

## 2. 사용자 스토리

| # | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, 출석 버튼을 눌러 출석 창을 열고 싶다. 그래야 7일 동안 받을 보상을 확인할 수 있다. | HUD `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열리고, 1~7일차 칸마다 보상(재화 아이콘과 금액)이 보인다. `CloseButton`으로 닫힌다. |
| US-2 | 플레이어로서, 오늘 받을 칸에서 보상을 받고 싶다. 그래야 매일 접속할 보람이 있다. | 오늘 받을 칸이 강조되고, `ClaimButton`을 누르면 그 칸의 재화가 지급되며 HUD 재화가 바로 갱신된다. |
| US-3 | 플레이어로서, 이미 받은 칸을 한눈에 알고 싶다. 그래야 진행 상황을 알 수 있다. | 받은 칸에 체크와 `DoneCover`가 표시된다. 7일차를 받은 당일에는 7칸이 모두 체크되어 보인다. |
| US-4 | 플레이어로서, 하루를 빠져도 출석이 끊기지 않았으면 한다. 그래야 놓친 날 때문에 처음부터 다시 하지 않는다. | 마지막으로 받은 날로부터 며칠이 지나도 받은 다음 칸을 받는다. |
| US-5 | 플레이어로서, 7일을 다 받은 뒤에도 계속 출석 보상을 받고 싶다. | 7일차를 받은 다음 날 체크가 모두 지워지고 1일차부터 다시 받는다. |
| US-6 | 플레이어로서, 게임에 들어왔을 때 받을 보상이 있으면 바로 알고 싶다. 그래야 보상을 놓치지 않는다. | 로그인 후, 앱 재시작 후, 재로그인 후 GameScene에 들어왔을 때 받을 수 있으면 출석 창이 자동으로 열린다. 같은 플레이 중에는 다시 자동으로 열리지 않는다. |
| US-7 | 플레이어로서, 창을 닫은 뒤에도 받을 보상이 남아 있다는 걸 알고 싶다. | 받을 수 있으면 `AttendanceButton`의 `RedDot`이 켜지고, 받으면 꺼진다. 플레이 중에 자정을 넘기면 RedDot이 켜진다. |
| US-8 | 플레이어로서, 오늘 이미 받았다면 그 사실을 알고 싶다. | 오늘 받은 뒤에는 `ClaimButton`이 비활성화되고 `MessageText`에 "내일 다시 와 주세요"가 보인다. |
| US-9 | 운영자로서, 하루에 한 번만 보상이 나가길 원한다. 그래야 재화 경제가 무너지지 않는다. | 같은 날 다시 받기, 기기 시계 되돌리기, 버튼 연타로 보상을 두 번 이상 받을 수 없다. |
| US-10 | 기획자로서, 코드를 고치지 않고 칸별 보상을 바꾸고 싶다. | `Assets/07_Data/AttendanceRewardTable.asset`의 Inspector에서 칸마다 재화 종류와 금액을 바꿀 수 있다. 테이블이 잘못되면 시작할 때 무엇이 문제인지 알려 준다. |

## 3. 기술 결정

ADR 형식으로 남긴다. ADR-1은 전체 구조, ADR-2부터는 `spec-fixed.md`에서 정한 규칙과 흐름이다. 모두 **승인됨** 상태다.

### ADR-1. 출석 구조: 엔티티 중심(Upgrade 패턴)

- **Context**: 출석 상태(받은 칸 수, 마지막으로 받은 날)를 어떤 모양으로 들고, 누가 바꾸고 저장할지 정해야 한다. 프로젝트에는 세 가지 선례가 있다. `Upgrade`는 바뀌는 엔티티와 Manager가 저장하는 방식, `Currency`는 불변 값 객체, `Account`는 `IAuthService` 뒤에 판정을 숨기는 방식이다. 아직 게임 서버가 없고 저장은 모두 PlayerPrefs다.
- **Decision**: `Upgrade`와 같은 엔티티 중심 구조로 만든다.
  - `4. Domain/Attendance`(class 엔티티): `ClaimedCount`, `LastClaimDate`(`DateTime?`)를 들고, `CanClaim(today)`, `TryClaim(today)`, `IsClaimed(day, today)`, `IsToday(day, today)`로 규칙을 담는다. 생성자에서 칸 수(0~7)를 검증하고, 상태는 `TryClaim`으로만 바꾼다.
  - `4. Domain/AttendanceReward`, `AttendanceRewardTableSO`: 칸별 보상 기획 값.
  - `4. Domain/IAttendanceRepository`: `Save(Attendance)` / `Load()`.
  - `5. Repository/AttendancePlayerPrefsRepository`: 이메일을 붙인 PlayerPrefs 키로 저장한다.
  - `3. Manager/AttendanceManager`: 엔티티와 보상 테이블을 들고, `Today => DateTime.Now.Date`로 오늘을 계산하고, `TryClaim` → `Save` → `OnAttendanceChanged` 순서로 처리한다.
  - `2. UseCase/ClaimAttendanceUseCase`: `CurrencyManager.Add(보상)` → `AttendanceManager.TryClaim()`.
- **Alternatives**:
  - 불변 값 객체 `AttendanceRecord` + `IClock` 인터페이스: 테스트와 시계 교체가 가장 깔끔하지만 프로젝트에 없던 `IClock` 개념이 생기고 파일이 늘어난다.
  - `IAttendanceService` 위임(Account 패턴): 서버가 판정과 지급을 모두 맡는 구조로 옮기기 쉽지만, PlayerPrefs 구현에서 판정 흐름이 Repository로 새어 outgame.md의 "규칙은 Domain에만"과 어긋나고 테스트가 PlayerPrefs에 묶인다.
- **Consequences**:
  - `Upgrade`/`UpgradeManager`/`PurchaseUpgradeUseCase`와 1:1로 대응해 읽고 리뷰하기 쉽다.
  - 규칙이 모두 엔티티에 있고 날짜를 매개변수로 받으므로, EditMode 테스트로 스펙의 경우를 모두 검증할 수 있다.
  - `AttendanceManager.Today`의 `DateTime.Now`는 테스트 밖에 남는다. 서버 날짜로 바꿀 때는 `Today` 한 곳을 고친다. 판정 자체를 서버로 옮기려면 그때 Manager와 UseCase를 다시 설계해야 한다.

### ADR-2. 출석 진행 방식: 누적 출석

- **Context**: 원본 정의서에는 "하루에 한 번 출석하면 보상을 받는다"만 있고, 하루를 빠졌을 때의 규칙이 없다.
- **Decision**: 누적 출석으로 한다. 빠진 날과 상관없이 받은 다음 칸(`ClaimedCount + 1`일차)을 받는다.
- **Alternatives**:
  - 연속 출석: 하루라도 빠지면 1일차로 초기화한다. 초기화 안내와 연출이 따로 필요하다.
  - 날짜 고정: 칸이 날짜에 묶이고 빠진 칸은 건너뛴다. 건너뛴 칸 표시가 따로 필요하다.
- **Consequences**:
  - 저장 값이 받은 칸 수와 마지막으로 받은 날 두 개로 충분하다.
  - 7일차의 큰 보상(젬 1,000)에 언젠가는 닿으므로 플레이어가 덜 실망한다.
  - 매일 접속하게 만드는 압박은 연속 출석보다 약하다.

### ADR-3. 하루 기준: 기기 로컬 시간 자정

- **Context**: "하루에 한 번"을 판단할 시계와 날짜가 바뀌는 시각이 필요하다. 서버 시간을 받아 올 수단이 없다.
- **Decision**: 기기 로컬 시간 00:00에 다음 날이 된다. 오늘은 `AttendanceManager.Today`(`DateTime.Now.Date`)로 계산하고, 엔티티는 오늘을 매개변수로 받는다.
- **Alternatives**:
  - UTC 자정이나 고정 시각(예: 한국 시간 오전 5시): 모든 플레이어가 같은 순간에 넘어가지만 서버 없이 이점이 적다.
  - 마지막 수령 후 24시간: 받을 수 있는 시각이 점점 뒤로 밀려 출석 느낌이 약하다.
- **Consequences**:
  - 플레이어가 생각하는 달력 날짜와 판정이 일치한다.
  - 시계 조작에 취약하다(ADR-8에서 과거 방향만 막는다).
  - 서버 날짜로 바꿀 때는 `Today` 한 곳만 고친다.

### ADR-4. 한 바퀴 이후: 다음 날 1일차부터 다시 시작

- **Context**: 원본 정의서에 "7일이 한 바퀴이다"라고만 되어 있고, 7일차 이후의 동작이 없다.
- **Decision**: 7일차를 받은 다음 날 받은 칸 수를 0으로 돌리고 1일차부터 다시 받는다. 보상은 첫 바퀴와 같다. 7일차를 받은 당일에는 7칸이 모두 체크된 채로 보인다. 초기화는 `Attendance.TryClaim(today)`가 다음 칸을 받을 때 처리한다.
- **Alternatives**:
  - 7일차에서 멈춤: 한 바퀴 뒤에는 출석할 이유가 없어진다.
  - 바퀴마다 보상 증가: 회차 저장과 밸런스 공식이 필요하고 요청 범위를 넘는다.
- **Consequences**:
  - 회차를 저장하지 않아도 된다.
  - 받은 당일에 체크가 사라져 보이는 혼란이 없다.
  - 한 바퀴의 젬 합계(1,680)가 일정하게 반복해서 들어온다. 밸런스는 테이블 값으로만 조정한다.

### ADR-5. 보상 데이터: ScriptableObject 테이블

- **Context**: 칸별 보상(젬 10 / 젬 20 / 골드 1,000 / 젬 50 / 젬 100 / 젬 500 / 젬 1,000)을 어디에 정의할지 정해야 한다. CLAUDE.md는 기획 값을 `Assets/07_Data`에 두라고 하고, 업그레이드는 `UpgradeSpecTableSO`를 쓴다.
- **Decision**: `AttendanceRewardTableSO`를 만들고 `Assets/07_Data/AttendanceRewardTable.asset`에 7줄(`CurrencyType`, 금액)을 둔다. `AttendanceManager`가 `[SerializeField]`로 들고, Awake에서 정확히 7줄인지, 빈 줄이 없는지, 금액이 0보다 큰지 검증한다.
- **Alternatives**:
  - 코드 상수: 보상을 바꿀 때마다 코드를 고쳐야 한다.
  - 프리팹 텍스트 값 사용: 규칙이 UI에 들어가 outgame.md 계층 규칙에 어긋난다.
- **Consequences**:
  - 기획자가 Inspector에서 보상을 바꿀 수 있다.
  - 테이블이 잘못되면 시작할 때 무엇이 문제인지 알 수 있다.
  - 칸 수 7은 엔티티의 상수와 테이블 줄 수가 같아야 하므로 검증으로 묶는다.

### ADR-6. 저장: 계정별 PlayerPrefs, 재화 먼저 지급

- **Context**: 출석 상태를 계정마다 유지해야 한다. 재화와 업그레이드는 이메일을 붙인 PlayerPrefs 키와 저장소 인터페이스를 쓴다. CLAUDE.md 범위에는 게임 서버 저장이 있지만 아직 서버 코드가 없다.
- **Decision**:
  - `IAttendanceRepository`(Domain)와 `AttendancePlayerPrefsRepository`(Repository)로 저장한다.
  - 키는 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, InvariantCulture)다.
  - 값이 없거나 잘못됐으면(칸 수 범위 밖, 날짜 파싱 실패) 기본 엔티티(0칸, 날짜 없음)를 돌려준다.
  - `ClaimAttendanceUseCase`는 재화를 먼저 지급하고 그다음 출석 상태를 저장한다.
- **Alternatives**:
  - 지금 게임 서버 저장 구현: 출석과 무관한 서버 인프라부터 만들어야 한다.
  - 계정 구분 없는 저장: 한 기기에서 다른 계정으로 로그인하면 출석이 공유된다.
  - 출석 상태를 먼저 저장: 그 사이에 앱이 꺼지면 출석만 되고 보상을 잃는다.
- **Consequences**:
  - 서버 저장으로 바꿀 때 Repository 구현만 교체한다.
  - 지급과 저장 사이에 앱이 꺼지면 같은 칸을 한 번 더 받을 수 있다. 플레이어 손해가 없는 쪽을 택한 것이다.

### ADR-7. 창 자동 열기: GameScene에 들어올 때마다 확인

- **Context**: 원본 정의서는 버튼으로 창을 여는 흐름만 정한다. 받을 수 있는 날 게임에 들어오면 창을 자동으로 열어 달라는 요구가 추가됐다.
- **Decision**: `UI_AttendancePopup.Start`에서 `AttendanceManager.CanClaimToday`를 확인하고, 받을 수 있으면 창을 연다. GameScene이 시작될 때마다(로그인, 앱 재시작, 재로그인) 확인하고, 같은 플레이 중에는 다시 자동으로 열지 않는다.
- **Alternatives**:
  - 하루에 한 번만 자동으로 열기: "자동으로 열린 날짜"라는 상태를 하나 더 저장해야 한다.
  - 자정을 넘기는 순간에도 열기: 플레이 중에 창이 튀어나와 흐름을 끊는다.
- **Consequences**:
  - 저장 값이 늘지 않는다.
  - 받지 않고 닫으면 다음 진입 때 다시 열린다.
  - 판단이 UI에 있으므로 Manager는 UI를 모르는 채로 남는다.

### ADR-8. 시계 조작 대응: 오늘 > 마지막으로 받은 날일 때만 수령

- **Context**: 기기 시계를 쓰므로(ADR-3) 시계를 앞뒤로 돌려 여러 번 받는 조작이 가능하다. 시계를 미래로 돌리는 것은 정상적인 다음 날과 구분할 수 없다.
- **Decision**: `Attendance.CanClaim(today)`는 한 번도 받지 않았거나 `today > LastClaimDate`일 때만 true다. 같은 날이나 과거 날짜는 받을 수 없다. 미래 방향 조작은 범위 밖으로 둔다.
- **Alternatives**:
  - 날짜가 다르기만 하면 받기: 시계를 번갈아 돌리면 무한으로 받을 수 있다.
  - 조작을 감지해 경고하거나 출석 초기화: 시간대를 이동한 정상 플레이어도 벌을 받을 수 있고 경고 UI는 범위 밖이다.
- **Consequences**:
  - 규칙이 비교 한 줄이라 테스트로 경계를 확인하기 쉽다.
  - 시계를 되돌린 플레이어는 실제 날짜가 마지막으로 받은 날을 넘을 때까지 받지 못한다.
  - 미래 방향 조작은 서버 날짜로 바꿀 때 해결한다.

### ADR-9. 자정 넘김 처리: 매번 오늘을 계산, RedDot은 UI가 주기적으로 확인

- **Context**: 플레이 중이나 창이 열린 채로 자정을 넘기면 받을 수 있는 상태가 바뀐다.
- **Decision**:
  - `AttendanceManager`는 오늘을 저장하지 않고 물어볼 때마다 `Today`로 계산한다.
  - 창을 열 때 칸을 새로 그리고, `ClaimAttendanceUseCase.Execute`는 안에서 `CanExecute`를 다시 확인한다.
  - HUD `UI_AttendanceButton`은 1초마다 `CanClaimToday`를 확인해 `RedDot`을 켜고 끈다.
- **Alternatives**:
  - 창을 열 때와 버튼을 누를 때만 판단: 자정을 넘겨도 RedDot이 켜지지 않는다.
  - Manager가 자정을 감지해 이벤트를 보냄: Manager에 Update 기반 시간 감시가 들어가 책임이 늘어난다.
- **Consequences**:
  - 수령은 항상 올바른 날짜로 판단되어 중복 수령이나 잘못된 칸 수령이 없다.
  - 창이 열린 채로 자정을 넘기면 다시 열거나 버튼을 누를 때까지 칸 표시가 어제 기준으로 남는다.
  - RedDot은 최대 1초 늦게 켜진다.

### ADR-10. 수령 직후: 창을 열어 둔 채 결과 표시

- **Context**: 원본 정의서는 "보상을 받은 칸에는 체크가 표시된다"고 한다. 수령한 뒤 창을 어떻게 할지 정해야 한다.
- **Decision**: 수령하면 받은 칸에 `Check`와 `DoneCover`를 켜고 `Confetti`와 `Fx*` 연출을 한 번 재생한다. `ClaimButton`을 비활성화하고 `MessageText`를 "내일 다시 와 주세요"로 바꾼다. 창은 플레이어가 `CloseButton`으로 닫는다. 칸과 RedDot은 `OnAttendanceChanged`, HUD 재화는 `OnCurrencyChanged`로 갱신한다.
- **Alternatives**:
  - 받자마자 자동으로 닫기: 체크가 보이기 전에 창이 닫힌다.
  - 연출이 끝나면 자동으로 닫기: 닫히는 시간이라는 기획 값이 하나 더 생기고, 보는 중에 창이 닫힐 수 있다.
- **Consequences**:
  - 스펙의 체크 표시를 플레이어가 직접 확인한다.
  - 버튼 연타는 첫 수령 뒤 `CanExecute`가 false가 되고 버튼도 비활성화되어 막힌다.
  - 창을 닫는 동작이 한 번 더 필요하다.

## 4. Out of Scope

이번 출석 기능에서 만들지 않는다.

- 연속 출석 보너스, 하루를 빠지면 초기화하는 규칙
- 바퀴(회차)마다 보상이 커지는 규칙
- 빠진 날 보상을 나중에 몰아 받기
- 서버 시간 기준 판정과 시계를 미래로 돌리는 조작 막기
- 게임 서버 저장(지금은 PlayerPrefs로 저장하고, 서버로 바꿀 때 Repository만 교체한다)
- 시계 조작 감지 경고나 출석 초기화 같은 제재
- 플레이 중 자정을 넘길 때 창 자동 열기
- 수령 후 창 자동 닫기
- 출석 관련 푸시 알림
- 골드·젬 이외의 보상(아이템, 업그레이드 등)
- 출석 기록·통계 화면
- 코드로 새 UI 만들기(제공된 `UI_AttendancePopup`, HUD 프리팹만 쓴다)
- CLAUDE.md의 "만들지 않는 것" 전체(피버, 상점·결제·광고, 룰렛·퀘스트, 랭킹 등)

## 5. 용어 정의

| 용어 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 출석 | `Attendance`, `AttendanceManager` | 하루에 한 번 보상을 받는 행위와 그 진행 상태. |
| 칸 | `AttendanceReward`, `UI_AttendanceSlot` | 1~7일차 중 하나. 칸마다 보상이 하나 있다. |
| 한 바퀴 | — | 1일차부터 7일차까지 7칸. |
| 받은 칸 수 | `ClaimedCount` | 이번 바퀴에서 받은 칸의 수(0~7). 다음에 받을 칸은 `받은 칸 수 + 1`일차다. |
| 마지막으로 받은 날 | `LastClaimDate` | 가장 최근에 보상을 받은 날짜(기기 로컬, `yyyy-MM-dd`). 한 번도 받지 않았으면 없다. |
| 오늘 | `DateTime.Now.Date` | 기기 로컬 시간 기준 날짜. 저장하지 않고 물어볼 때마다 계산한다. |
| 받을 수 있음 | `CanClaim(today)` | 한 번도 받지 않았거나 오늘 > 마지막으로 받은 날인 상태. |
| 수령 | `ClaimAttendanceUseCase` | 오늘 받을 칸의 재화를 지급하고 출석 상태를 저장하는 일. |
| 누적 출석 | — | 빠진 날과 상관없이 받은 다음 칸을 받는 진행 방식. |
| 보상 테이블 | `AttendanceRewardTableSO` | 7칸의 재화 종류와 금액을 담은 기획 데이터 에셋. |
| 재화 | `Currency`, `CurrencyType.Gold`, `CurrencyType.Gem` | 보상으로 지급하는 골드와 젬. |
| 출석 창 | `UI_AttendancePopup` | 7칸과 수령 버튼이 있는 팝업. |
| RedDot | `RedDot` | HUD `AttendanceButton` 위의 받을 수 있음 표시. |
| 계정 | `Account`, 이메일 | 출석 진행을 따로 저장하는 단위. 저장 키 앞에 이메일을 붙인다. |
