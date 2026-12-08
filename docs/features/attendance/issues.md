# 출석체크 이슈 분해

`prd.md`(ADR-1 엔티티 중심 구조)를 기준으로 수직 슬라이스로 나눈다.

- 이슈 하나를 끝내면 화면에서 보여 줄 수 있는 동작이 하나 생긴다.
- 앞 이슈의 결과를 다음 이슈가 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then으로 적었다. **EditMode 테스트**는 `Assets/01_Script/Tests/Editor/Attendance/`에서 자동으로 확인하고, **Play로 확인**은 Unity Editor에서 GameScene을 플레이해 눈으로 확인한다.

| # | 제목 | 화면에서 보여 줄 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 출석 창 열기와 7칸 보상 표시 | 출석 버튼을 누르면 창이 열리고 7칸 보상이 보인다 | — |
| 2 | 오늘 칸 보상 수령 | 보상 수령을 누르면 재화가 늘고 칸이 체크된다 | 1 |
| 3 | 계정별 출석 저장 | 껐다 켜도 받은 칸이 유지된다 | 2 |
| 4 | 7일 한 바퀴 반복과 시계 되돌림 방지 | 7일차 다음 날 1일차부터 다시 받는다 | 3 |
| 5 | 게임 진입 시 출석 창 자동 열기 | 받을 수 있는 날 게임에 들어오면 창이 저절로 열린다 | 3 |
| 6 | HUD 출석 버튼 RedDot | 받을 수 있으면 출석 버튼에 RedDot이 켜진다 | 3 |
| 7 | 수령 연출 | 받는 순간 Confetti와 반짝임이 나온다 | 2 |

---

## 이슈 1. 출석 창 열기와 7칸 보상 표시

### 설명
HUD의 출석 버튼으로 출석 창을 열고 닫는다. 창의 7칸에는 보상 테이블에서 읽은 일차, 재화 아이콘, 금액을 그린다. 아직 수령은 할 수 없다.

- `4. Domain/AttendanceReward`, `AttendanceRewardTableSO` 추가
- `Assets/07_Data/AttendanceRewardTable.asset`: 테스트 통과 뒤 사람이 Unity Editor에서 만든다. 값은 젬 10 / 젬 20 / 골드 1,000 / 젬 50 / 젬 100 / 젬 500 / 젬 1,000
- `3. Manager/AttendanceManager` 추가: 보상 테이블을 `[SerializeField]`로 들고 Awake에서 검증, `GetReward(day)` 제공. GameScene `--- Manager ---` 아래에 배치
- `UI/Attendance/UI_AttendancePopup`(열기·닫기), `UI_AttendanceSlot`(`Day`, `Amount`, `Coin` 그리기), HUD `AttendanceButton` 연결
- 관련: US-1, US-10, ADR-5

### 완료 조건

**EditMode 테스트**
- Given 재화 종류와 0보다 큰 금액으로 만든 보상, When 그 보상의 재화를 읽으면, Then 같은 종류와 금액의 `Currency`가 나온다.
- Given 금액이 0 이하인 보상 값, When 보상을 만들면, Then 예외가 난다.

**Play로 확인**
- Given GameScene에 로그인해 들어온 상태, When HUD `AttendanceButton`을 누르면, Then `UI_AttendancePopup`이 열린다.
- Given 출석 창이 열린 상태, When 칸을 보면, Then 1~7일차에 차례로 젬 10, 젬 20, 골드 1,000, 젬 50, 젬 100, 젬 500, 젬 1,000이 재화 아이콘과 함께 보인다.
- Given 출석 창이 열린 상태, When `CloseButton`을 누르면, Then 창이 닫힌다.
- Given 보상 테이블의 금액을 Inspector에서 바꾼 상태, When 창을 열면, Then 바뀐 금액이 보인다.
- Given 보상 테이블이 7줄이 아니거나 빈 줄 또는 0 이하 금액이 있는 상태, When Play를 시작하면, Then Console에 무엇이 문제인지 적힌 오류가 난다.

---

## 이슈 2. 오늘 칸 보상 수령

### 설명
출석 창에서 오늘 받을 칸을 강조하고, 「보상 수령」을 누르면 그 칸의 재화를 받는다. 받은 칸에는 체크가 표시된다. 이 이슈에서는 상태를 메모리에만 들고 저장하지 않는다(이슈 3에서 저장).

- `4. Domain/Attendance` 엔티티 추가: `ClaimedCount`, `LastClaimDate`, `CanClaim(today)`, `TryClaim(today)`, `IsClaimed(day, today)`, `IsToday(day, today)`. 생성자에서 칸 수(0~7) 검증
- `AttendanceManager`: 엔티티를 들고 `Today => DateTime.Now.Date`, `CanClaimToday`, `TryClaim()`, `event Action OnAttendanceChanged` 추가
- `2. UseCase/ClaimAttendanceUseCase` 추가: `CanExecute` / `Execute`(재화 지급 → `TryClaim`)
- `UI_AttendancePopup`: `ClaimButton`으로 수령, 이미 받았으면 버튼 비활성화와 `MessageText` "내일 다시 와 주세요"
- `UI_AttendanceSlot`: 받은 칸 `Check`/`CheckIcon`·`DoneCover`, 오늘 칸 `Highlight`·`ReadyBg`
- 관련: US-2, US-3, US-4, US-8, US-9, ADR-1, ADR-2, ADR-3, ADR-10

### 완료 조건

**EditMode 테스트**
- Given 한 번도 받지 않은 출석, When 아무 날짜로 받을 수 있는지 물으면, Then true다.
- Given 한 번도 받지 않은 출석, When 오늘 받으면, Then 받은 칸 수가 1이고 마지막으로 받은 날이 오늘이다.
- Given 오늘 1칸을 받은 출석, When 같은 날 다시 받으면, Then false를 돌려주고 받은 칸 수는 1 그대로다.
- Given 어제 받은 출석, When 오늘 받으면, Then 받은 칸 수가 하나 는다.
- Given 사흘 전에 3칸째를 받은 출석, When 오늘 받으면, Then 빠진 날과 상관없이 4칸째를 받는다.
- Given 받은 칸 수가 2인 출석, When 1·2·3일차의 상태를 물으면, Then 1·2일차는 받은 칸, 3일차는 오늘 받을 칸이다.
- Given 받은 칸 수가 0 미만이거나 7 초과인 값, When 출석을 만들면, Then 예외가 난다.

**Play로 확인**
- Given 처음 출석하는 계정, When 출석 창을 열면, Then 1일차 칸에 `Highlight`와 `ReadyBg`가 켜져 있다.
- Given 1일차가 강조된 창, When `ClaimButton`을 누르면, Then HUD 젬이 10 늘고 1일차 칸에 체크와 `DoneCover`가 켜진다.
- Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`이 비활성화되고 `MessageText`가 "내일 다시 와 주세요"다.
- Given 수령 가능한 창, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다.

---

## 이슈 3. 계정별 출석 저장

### 설명
받은 칸 수와 마지막으로 받은 날을 계정별 PlayerPrefs에 저장하고, 게임에 들어올 때 불러온다. 앱을 다시 켜도 출석 진행이 유지된다.

- `4. Domain/IAttendanceRepository`(`Save(Attendance)` / `Load()`) 추가
- `5. Repository/AttendancePlayerPrefsRepository` 추가: 키 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, InvariantCulture). 값이 없거나 잘못되면 기본 출석(0칸, 날짜 없음)
- `AttendanceManager`: Awake에서 로그인한 이메일로 저장소를 만들어 불러오고(이메일이 없으면 로그인 씬으로), `TryClaim` 성공 뒤 저장
- 관련: US-9, ADR-6

### 완료 조건

**EditMode 테스트**
- Given 받은 칸 수 3, 마지막으로 받은 날 2026-12-08인 출석, When 저장한 뒤 같은 이메일로 불러오면, Then 받은 칸 수 3, 마지막으로 받은 날 2026-12-08이다.
- Given 저장한 적 없는 이메일, When 불러오면, Then 받은 칸 수 0, 마지막으로 받은 날 없음이다.
- Given 받은 칸 수가 범위 밖이거나 날짜 문자열이 깨진 저장 값, When 불러오면, Then 기본 출석(0칸, 날짜 없음)이다.
- Given A 이메일로 저장한 출석, When B 이메일로 불러오면, Then B는 기본 출석이다.
- 테스트는 끝날 때 자신이 쓴 PlayerPrefs 키를 지운다.

**Play로 확인**
- Given 오늘 1일차를 받은 상태, When Play를 멈췄다 다시 시작해 같은 계정으로 들어가 창을 열면, Then 1일차가 체크되어 있고 `ClaimButton`이 비활성화되어 있다.
- Given A 계정으로 1일차를 받은 상태, When B 계정으로 로그인해 창을 열면, Then B는 1일차가 오늘 받을 칸이다.

---

## 이슈 4. 7일 한 바퀴 반복과 시계 되돌림 방지

### 설명
7일차를 받은 당일에는 7칸이 모두 체크된 채로 보이고, 다음 날 1일차부터 다시 받는다. 기기 시계를 마지막으로 받은 날보다 과거로 돌리면 받을 수 없다.

- `Attendance.TryClaim(today)`: 받은 칸 수가 7이고 오늘 > 마지막으로 받은 날이면 0으로 돌리고 1일차를 받음
- `Attendance.IsClaimed(day, today)` / `IsToday(day, today)`: 7칸을 다 받은 다음 날에는 모든 칸이 받지 않은 칸, 1일차가 오늘 받을 칸으로 보이게 함
- `Attendance.CanClaim(today)`: `today > LastClaimDate`일 때만 true
- 관련: US-5, US-9, ADR-4, ADR-8

### 완료 조건

**EditMode 테스트**
- Given 오늘 7일차를 받은 출석, When 같은 날 1~7일차 상태를 물으면, Then 7칸 모두 받은 칸이다.
- Given 어제 7일차를 받은 출석, When 오늘 1~7일차 상태를 물으면, Then 모든 칸이 받지 않은 칸이고 1일차가 오늘 받을 칸이다.
- Given 어제 7일차를 받은 출석, When 오늘 받으면, Then 받은 칸 수가 1이고 1일차 보상을 받는다.
- Given 2026-12-10에 받은 출석, When 2026-12-09로 받을 수 있는지 물으면, Then false다.
- Given 2026-12-10에 받은 출석, When 2026-12-09로 받으려 하면, Then false를 돌려주고 상태는 그대로다.

**Play로 확인**
- Given 7일차를 받은 다음 날로 기기 시계를 맞춘 상태, When 창을 열면, Then 체크가 모두 지워지고 1일차가 강조된다.
- Given 오늘 받은 뒤 기기 시계를 하루 전으로 돌린 상태, When 창을 열면, Then `ClaimButton`이 비활성화되어 있다.

---

## 이슈 5. 게임 진입 시 출석 창 자동 열기

### 설명
GameScene에 들어올 때(로그인, 앱 재시작, 재로그인) 오늘 받을 수 있으면 출석 창이 저절로 열린다. 같은 플레이 중에는 다시 자동으로 열리지 않는다.

- `UI_AttendancePopup.Start`에서 `AttendanceManager.CanClaimToday`를 확인해 열기
- 관련: US-6, ADR-7

### 완료 조건

**Play로 확인**
- Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열린다.
- Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then 출석 창이 열리지 않는다.
- Given 자동으로 열린 창을 받지 않고 닫은 상태, When 같은 플레이 중에 계속 진행하면, Then 창이 다시 자동으로 열리지 않는다.
- Given 받지 않고 닫은 상태, When Play를 다시 시작해 GameScene에 들어오면, Then 창이 다시 자동으로 열린다.

---

## 이슈 6. HUD 출석 버튼 RedDot

### 설명
오늘 받을 수 있으면 HUD `AttendanceButton`의 `RedDot`을 켜고, 받으면 끈다. 플레이 중에 자정을 넘기면 RedDot이 켜진다(창은 열리지 않는다).

- `UI/Attendance/UI_AttendanceButton` 추가: `OnAttendanceChanged` 구독으로 즉시 갱신, 1초마다 `CanClaimToday` 확인
- 관련: US-7, ADR-9

### 완료 조건

**Play로 확인**
- Given 오늘 아직 받지 않은 계정, When GameScene에 들어오면, Then `RedDot`이 켜져 있다.
- Given `RedDot`이 켜진 상태, When 보상을 받으면, Then `RedDot`이 바로 꺼진다.
- Given 오늘 이미 받은 상태로 플레이 중, When 기기 시계가 자정을 넘기면, Then 1초 안에 `RedDot`이 켜지고 창은 자동으로 열리지 않는다.
- Given 자정을 넘긴 뒤, When 창을 열어 `ClaimButton`을 누르면, Then 다음 칸을 받는다.

---

## 이슈 7. 수령 연출

### 설명
보상을 받는 순간 출석 창의 `Confetti`와 `FxGlow`·`FxRays`·`FxSparkle` 연출을 한 번 재생한다. 창은 열어 둔다.

- `UI_AttendancePopup`: 수령에 성공했을 때만 연출 재생
- 관련: US-2, ADR-10

### 완료 조건

**Play로 확인**
- Given 수령 가능한 창, When `ClaimButton`을 누르면, Then `Confetti`와 `Fx*` 연출이 한 번 재생되고 창은 닫히지 않는다.
- Given 오늘 이미 받은 상태, When 창을 열면, Then 연출이 재생되지 않는다.
- Given 연출이 재생된 뒤, When `CloseButton`을 누르면, Then 창이 닫힌다.
