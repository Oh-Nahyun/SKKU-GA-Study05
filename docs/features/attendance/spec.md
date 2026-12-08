# 출석체크 확정 스펙

`spec-original.md`의 기능 정의를 바탕으로 출석 규칙, 데이터, 저장, 화면 흐름, 엣지 케이스를 확정한 스펙이다.

## 출석 규칙

| 항목 | 결정 |
| --- | --- |
| 진행 방식 | 누적 출석. 빠진 날이 있어도 받은 다음 칸을 받는다. |
| 하루 기준 | 기기 로컬 시간 자정(00:00)에 다음 날이 된다. |
| 받을 수 있는 조건 | 한 번도 받지 않았거나, **오늘 > 마지막으로 받은 날**일 때만 받는다. |
| 하루 횟수 | 하루에 한 칸만 받는다. |
| 한 바퀴 이후 | 7일차를 받은 당일에는 7칸이 모두 체크된 채로 보인다. 다음 날 받은 칸 수가 0으로 돌아가 1일차부터 다시 받는다. 보상은 첫 바퀴와 같다. |

- 규칙은 Domain에 두고, "오늘 날짜"를 매개변수로 받는다(예: `CanClaim(DateTime today)`). 테스트에서 날짜를 넣을 수 있고, 나중에 서버 시간으로 바꾸기 쉽다.

## 보상 데이터

`Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 7줄로 둔다. 줄마다 `CurrencyType`과 금액을 넣는다.

| 칸 | 1일차 | 2일차 | 3일차 | 4일차 | 5일차 | 6일차 | 7일차 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 재화 | 젬 | 젬 | 골드 | 젬 | 젬 | 젬 | 젬 |
| 금액 | 10 | 20 | 1,000 | 50 | 100 | 500 | 1,000 |

- Manager는 Awake에서 테이블을 검증한다. 테이블이 정확히 7줄이 아니거나, 빈 줄이 있거나, 금액이 0 이하이면 무엇이 문제인지 적어 멈춘다.
- 참고: 한 바퀴의 젬 합계(1,680)가 황금 카피바라를 최대 레벨까지 올리는 비용(약 1,133)보다 많다. 조정할 때는 테이블 값만 바꾼다.

## 저장

- 저장하는 값은 **받은 칸 수(0~7)**와 **마지막으로 받은 날짜** 두 개다.
- 저장소 인터페이스는 `IAttendanceRepository`(Domain), 구현은 `AttendancePlayerPrefsRepository`(Repository)다.
- 키는 계정마다 따로 둔다.
  - `{이메일}_Attendance_ClaimedCount`
  - `{이메일}_Attendance_LastClaimDate` (`yyyy-MM-dd`, InvariantCulture)
- 저장된 값이 없거나 잘못됐으면 기본값(0칸, 날짜 없음)을 돌려준다.
- 수령은 `ClaimAttendanceUseCase` 한 곳에서 처리한다. **재화를 먼저 지급하고 그다음 출석 상태를 저장한다.** 그 사이에 앱이 꺼지면 같은 칸을 한 번 더 받을 수 있지만, 플레이어가 보상을 잃지는 않는다.
- 나중에 게임 서버 저장으로 바꿀 때는 Repository 구현만 교체한다.

## 화면 흐름

### 창 열기
- HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다. `CloseButton`으로 닫는다.
- GameScene이 시작될 때(로그인 후 게임 진입, 앱 재시작, 재로그인 포함) 받을 수 있는 상태면 창을 자동으로 연다. 판단은 팝업 UI의 `Start`에서 Manager에 묻는다.
- 같은 플레이 중에는 다시 자동으로 열지 않는다.

### 알림
- 받을 수 있으면 `AttendanceButton`의 `RedDot`을 켜고, 받으면 끈다.
- RedDot은 UI가 1초마다 확인한다. 플레이 중에 자정을 넘기면 RedDot만 켜지고 창은 열리지 않는다.

### 칸 표시
| 칸 상태 | 표시 |
| --- | --- |
| 받은 칸 | `Check`/`CheckIcon`과 `DoneCover`를 켠다. |
| 오늘 받을 칸 | `Highlight`와 `ReadyBg`를 켠다. |
| 아직 아닌 칸 | 기본 모습. |

- 칸의 `Day`와 `Amount`, `Coin` 아이콘은 보상 테이블로 채운다.

### 수령
1. `ClaimButton`을 누르면 `ClaimAttendanceUseCase.Execute`를 부른다.
2. 받은 칸에 체크가 켜지고 `Confetti`와 `Fx*` 연출을 한 번 재생한다.
3. `ClaimButton`을 비활성화하고 `MessageText`를 "내일 다시 와 주세요"로 바꾼다.
4. 창은 열어 둔다. 플레이어가 `CloseButton`으로 닫는다.
5. HUD 재화는 `OnCurrencyChanged`, RedDot과 칸은 `OnAttendanceChanged`로 갱신된다.

- 이미 받은 날 창을 열면 `ClaimButton`이 비활성화된 채로 같은 문구가 보인다.

## 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 시계를 과거로 돌림 | 오늘 ≤ 마지막으로 받은 날이므로 받을 수 없다. 실제 날짜가 마지막으로 받은 날을 넘어야 다시 받는다. |
| 시계를 미래로 돌림 | 정상적인 다음 날과 구분할 수 없어 범위 밖으로 둔다. 서버 시간으로 바꿀 때 해결한다. |
| 플레이 중에 자정을 넘김 | Manager는 "오늘"을 저장하지 않고 물어볼 때마다 `DateTime.Now.Date`로 계산한다. 창을 열 때 칸을 새로 그리고, 수령할 때 UseCase가 `CanExecute`를 다시 확인한다. |
| 창이 열린 채로 자정을 넘김 | 화면은 창을 다시 열 때 갱신된다. 그 상태에서 버튼을 누르면 오늘 기준으로 처리한 뒤 창을 다시 그린다. |
| `ClaimButton` 연타 | 첫 수령에서 상태가 바뀌어 `CanExecute`가 false가 되고 버튼도 비활성화된다. |
| 받지 않고 창을 닫음 | 다음 GameScene 진입 때 다시 자동으로 열린다. |
| 저장 값이 없거나 깨짐 | 0칸, 날짜 없음으로 시작한다. |
| 한 기기에서 다른 계정으로 로그인 | 키에 이메일이 붙어 있어 계정마다 따로 진행된다. |

## 파일 구성

`.claude/rules/outgame.md`의 계층 구조를 따른다.

```
Assets/01_Script/OutGame/Attendance/
  2. UseCase/    ClaimAttendanceUseCase           CanExecute / Execute (재화 지급 → 출석 저장)
  3. Manager/    AttendanceManager                SingletonBehaviour, event Action OnAttendanceChanged
  4. Domain/     Attendance                       받은 칸 수·마지막 날짜, CanClaim(today), TryClaim(today)
                 AttendanceReward                 칸 하나의 보상 기획 값
                 AttendanceRewardTableSO          7칸 보상 테이블
                 IAttendanceRepository            Save / Load
  5. Repository/ AttendancePlayerPrefsRepository  이메일을 붙인 PlayerPrefs 키
Assets/01_Script/UI/Attendance/
  UI_AttendancePopup                              창, 자동 열기, 수령 버튼
  UI_AttendanceSlot                               칸 하나의 표시
  UI_AttendanceButton                             HUD 버튼과 RedDot
Assets/07_Data/AttendanceRewardTable.asset
Assets/01_Script/Tests/Editor/Attendance/AttendanceTests
```

## 테스트 (EditMode)

- 처음 받음(날짜 없음) → 받을 수 있고, 1일차를 받는다.
- 같은 날 다시 받음 → 받을 수 없다.
- 다음 날 → 다음 칸을 받는다.
- 며칠 건너뜀 → 빠진 날과 상관없이 다음 칸을 받는다.
- 과거 날짜(시계 되돌림) → 받을 수 없다.
- 7일차를 받은 당일 → 7칸이 모두 받은 상태다.
- 7일차를 받은 다음 날 → 1일차를 받는다.
- 잘못된 상태(칸 수 범위 밖)로는 만들 수 없다.
