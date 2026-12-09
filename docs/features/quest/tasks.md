# 퀘스트 태스크

- 확정 스펙: `spec-fixed.md`
- 구조: `adr.md`

한 동작을 화면에서 저장까지 관통하는 수직 슬라이스 3개로 나눴다. 번호는 만드는 순서다. 태스크마다 앞 태스크의 결과만 쓰고, 끝나면 Play에서 눈으로 확인할 수 있는 동작이 하나씩 생긴다.

| # | 제목 | 화면에서 보여 줄 동작 | 쓰는 앞 태스크 |
| --- | --- | --- | --- |
| 1 | 퀘스트 창과 진행도 | HUD 버튼으로 창을 열면 퀘스트 6개가 보이고, 카피바라를 누르거나 업그레이드를 사면 진행도가 오른다. 목표를 채우면 받기 모습과 `RedDot`이 켜진다. | — |
| 2 | 보상 받기 | `ClaimButton`·`ClaimAllButton`으로 보상을 받으면 HUD 재화가 오르고 항목이 완료 모습이 된다. 창을 다시 열면 받기 가능 → 진행 중 → 완료 순으로 정렬된다. | 1 |
| 3 | 저장과 자정 초기화 | 앱을 껐다 켜도 진행도와 받은 상태가 이어지고, 계정마다 따로 보인다. `ResetText`가 자정까지 남은 시간을 세고, 자정이 지나면 모두 진행 중 0으로 돌아간다. | 1, 2 |

---

## 태스크 1. 퀘스트 창과 진행도

### 설명
HUD 버튼으로 퀘스트 창을 열고, 플레이하면 진행도가 실시간으로 오르는 데까지 만든다. 상태는 메모리에만 두고 저장하지 않는다(앱을 다시 켜면 0부터). 보상 받기는 다음 태스크에서 한다.
- 선행 조건
  - 제공 프리팹 `UI_QuestPopup`, `UI_QuestItem`, `UI_QuestButton`. `UI_QuestPopup`은 씬에 놓여 있다. `UI_QuestButton`은 HUD에, `UI_QuestItem` 6개는 `QuestList/Content` 아래에 Editor에서 놓는다.
  - `Assets/07_Data/QuestSpecTable.asset`: EditMode 테스트가 통과한 뒤 사람이 Editor에서 스펙 표의 6줄로 만든다.
- 만들거나 고치는 것
  - `OutGame/Quest/4. Domain`
    - `QuestGoalType`, `QuestState`, `QuestSpec`, `QuestSpecTableSO`
    - `Quest`: `Progress`, `State`, `TryAddProgress`. 받음(`IsClaimed`)은 태스크 2에서 더한다.
    - `DailyQuests`: `Quest` 목록, `Report(type, amount)`, `HasClaimable`. 기준 날짜는 태스크 3에서 더한다.
  - `OutGame/Quest/3. Manager/QuestManager`
    - Awake에서 `DailyQuests`를 만든다. 테이블 검증(빈 테이블, Id 빔·중복·형식, 이름 빔, 목표·보상 1 미만)은 `DailyQuests`를 만들 때 Domain이 한다.
    - `Report`를 받아 `OnQuestChanged`를 낸다.
    - 씬의 `--- Manager ---` 아래에 놓는다.
  - 진행 보고
    - `InGame/Capybara/Capybara.Hit`: 직접 누르면 `Report(CapybaraTap, 1)`. 골드를 더한 직후 `Report(GoldEarned, clickInfo.Damage)`.
    - `OutGame/Upgrade/2. UseCase/PurchaseUpgradeUseCase.Execute`: `TryLevelUp` 성공 뒤 `Report(UpgradeLevelUp, 1)`.
  - `UI/Quest`
    - `UI_QuestButton`: 창 열기, `RedDot`
    - `UI_QuestPopup`: 열기·닫기, 항목 6개 Bind(테이블 순서)
    - `UI_QuestItem`: `NameText`, `ProgressBar`, `ProgressText`, `RewardIcon`, `RewardText`, 진행 중·받기 가능 두 상태의 모습
- 관련: ADR-1, ADR-2, ADR-4, ADR-5, ADR-8

### 완료 조건

**EditMode 테스트**
- Given 목표 100인 카피바라 누르기 퀘스트의 진행도 0, When 1을 99번 보고, Then 진행도는 99이고 상태는 진행 중이다.
- Given 같은 퀘스트의 진행도 99, When 1을 보고, Then 진행도는 100이고 상태는 받기 가능이다.
- Given 목표 1,000인 골드 모으기 퀘스트의 진행도 900, When 350을 보고, Then 진행도는 1,000에서 멈춘다.
- Given 받기 가능인 퀘스트, When 1을 더 보고, Then `TryAddProgress`는 false이고 진행도는 그대로다.
- Given 진행 중인 퀘스트, When 0, -5, NaN을 각각 보고, Then 모두 false이고 진행도는 그대로다.
- Given 스펙 표 6줄로 만든 `DailyQuests`, When `Report(UpgradeLevelUp, 1)`, Then `upgrade_5`와 `upgrade_20`만 1이 되고 나머지 4개는 0이다.
- Given 모든 퀘스트가 진행 중인 `DailyQuests`, When `tap_100`을 100까지 보고, Then `HasClaimable`이 false에서 true로 바뀐다.
- Given 테이블에 Id가 `Tap-100`(대문자·하이픈)인 줄, 같은 Id 두 줄, 목표 0인 줄이 있음, When 검증, Then 세 문제를 모두 적은 예외가 난다.

**Play로 확인**
- Given 게임 씬 진입, When `UI_QuestButton`을 누름, Then `UI_QuestPopup`이 열리고 6개 항목이 1~6번 순서로 이름, "0 / 목표", 보상 아이콘과 "+금액"을 보여 준다. `CloseButton`으로 닫힌다.
- Given 창이 열린 상태, When 카피바라를 직접 10번 누름, Then `tap_100`, `tap_1000`의 `ProgressText`가 "10 / 100", "10 / 1,000"으로 바로 바뀐다.
- Given 창이 열린 상태에서 오리가 공격 중, When 카피바라를 누르지 않고 기다림, Then 누르기 퀘스트는 그대로이고 골드 모으기 퀘스트만 오른다.
- Given 업그레이드 하나를 살 골드가 있음, When 업그레이드를 1번 삼, Then `upgrade_5`가 "1 / 5", `upgrade_20`이 "1 / 20"이 된다.
- Given 창이 닫힌 상태에서 `tap_100`이 99, When 카피바라를 한 번 더 누름, Then `RedDot`이 켜지고, 창을 열면 그 항목은 받기 가능 모습(`Quest_RowBg_Claimable`, `Quest_Btn_Claim`, "받기", `Quest_ProgressFill_Full`)이다.
- Given `gold_50000`이 진행 중, When 골드를 12,345 벌음, Then `ProgressText`는 "12,345 / 50,000"으로 쉼표와 함께 보인다.

---

## 태스크 2. 보상 받기

### 설명
받기 가능한 퀘스트의 보상을 개별 버튼과 "모두 받기"로 받는다. 받은 퀘스트는 완료가 되고, 창을 열 때 상태 순서로 정렬한다. 상태는 아직 메모리에만 있다.
- 만들거나 고치는 것
  - `OutGame/Quest/4. Domain`
    - `Quest`: `IsClaimed`, `TryClaim`, 완료 상태
    - `DailyQuests`: `TryClaim(id)`, `GetDisplayOrder()`(받기 가능 → 진행 중 → 완료, 같은 상태는 테이블 순서)
  - `OutGame/Quest/3. Manager/QuestManager`: `TryClaim(id)`, `GetDisplayOrder()`, 받기 가능 Id 목록
  - `OutGame/Quest/2. UseCase`
    - `ClaimQuestUseCase`: 재화를 먼저 지급하고 받음 처리
    - `ClaimAllQuestsUseCase`: 받기 가능 Id를 복사한 뒤 `ClaimQuestUseCase`를 반복
  - `UI/Quest`
    - `UI_QuestItem`: 완료 모습, `ClaimButton` 동작
    - `UI_QuestPopup`: 열 때 정렬(`SetSiblingIndex`), 열려 있는 동안 자리 고정, `ClaimAllButton` 활성/회색
- 관련: ADR-4, ADR-7, ADR-8

### 완료 조건

**EditMode 테스트**
- Given 진행 중인 퀘스트, When `TryClaim`, Then false이고 받음은 그대로 false다.
- Given 받기 가능인 퀘스트, When `TryClaim`, Then true이고 상태는 완료다.
- Given 완료된 퀘스트, When `TryClaim`을 한 번 더, Then false다(중복 지급 방지).
- Given 완료된 퀘스트, When 진행을 보고, Then false이고 진행도는 그대로다.
- Given `tap_100` 완료, `gold_1000` 받기 가능, 나머지 진행 중인 `DailyQuests`, When `GetDisplayOrder()`, Then 순서는 `gold_1000`, `tap_1000`, `gold_50000`, `upgrade_5`, `upgrade_20`, `tap_100`이다.
- Given 받기 가능한 퀘스트 하나만 받은 `DailyQuests`, When `HasClaimable`, Then false다.

**Play로 확인**
- Given `tap_100`이 받기 가능(보상 골드 200), When 그 항목의 `ClaimButton`을 누름, Then HUD 골드가 200 오르고, 항목이 완료 모습(`Quest_RowBg_Complete`, `Quest_Btn_Complete`, "완료", `Quest_ProgressFill_Complete`, `Quest_IconFrame_Complete`)으로 바뀌며 자리는 그대로다.
- Given 완료된 항목, When `ClaimButton`을 여러 번 누름, Then 재화가 더 오르지 않는다.
- Given 받기 가능한 항목을 빠르게 연타, When 결과를 확인, Then 보상은 한 번만 들어온다.
- Given `tap_100`(골드 200)과 `gold_1000`(젬 10)이 받기 가능, When `ClaimAllButton`을 누름, Then 골드 200과 젬 10이 들어오고 두 항목이 완료가 되며, `RedDot`이 꺼지고 `ClaimAllButton`이 회색이 된다.
- Given 받기 가능한 퀘스트가 없음, When 창을 엶, Then `ClaimAllButton`은 회색이고 눌리지 않는다.
- Given 1번 완료, 3번 받기 가능, 나머지 진행 중, When 창을 닫았다 다시 엶, Then 3번이 맨 위, 1번이 맨 아래에 있다.
- Given 창이 열린 채 맨 위 항목을 받음, When 결과를 봄, Then 그 항목은 완료 모습이 되지만 맨 위 자리에 그대로 있다.
- Given 퀘스트 보상 골드 200을 받음, When `gold_1000`의 진행도를 봄, Then 보상 골드만큼 오르지 않았다.

---

## 태스크 3. 저장과 자정 초기화

### 설명
진행 상태를 계정별로 저장해 앱을 다시 켜도 이어지게 하고, 기기 로컬 자정에 모든 퀘스트를 초기화한다. `ResetText`가 다음 자정까지 남은 시간을 센다.
- 만들거나 고치는 것
  - `OutGame/Quest/4. Domain`
    - `DailyQuests`: 기준 날짜 `Date`, `TryResetIfNewDay(today)`(오늘이 기준 날짜보다 뒤일 때만 초기화)
    - `IQuestRepository`: `Save(DailyQuests)`, `Load(IReadOnlyList<QuestSpec>)`
  - `OutGame/Quest/5. Repository/QuestPlayerPrefsRepository`
    - 키: `{이메일}_Quest_Date`, `{이메일}_Quest_{Id}_Progress`, `{이메일}_Quest_{Id}_Claimed`
    - 값이 없거나 깨지면 기본값을 돌려준다.
  - `OutGame/Quest/3. Manager/QuestManager`
    - Awake에서 로그인 이메일로 불러오고 `TryResetIfNewDay`를 부른다.
    - `Update`에서 날짜가 바뀐 프레임에 초기화한다.
    - `Report`·`TryClaim` 전에도 날짜를 확인한다.
    - 바뀔 때마다 저장하고, `TimeUntilReset`을 내보낸다.
  - `UI/Quest/UI_QuestPopup`: `ResetText`를 1초마다 "초기화까지 HH:MM:SS"로 갱신한다.
- 관련: ADR-3, ADR-6

### 완료 조건

**EditMode 테스트**
- Given 기준 날짜 `2026-12-08`이고 `tap_100` 진행도 50·`gold_1000` 받음인 `DailyQuests`, When `TryResetIfNewDay(2026-12-08 23:59)`, Then false이고 아무것도 바뀌지 않는다.
- Given 같은 상태, When `TryResetIfNewDay(2026-12-09 00:00)`, Then true이고 모든 퀘스트가 진행도 0·받음 false, 기준 날짜는 `2026-12-09`다.
- Given 같은 상태, When `TryResetIfNewDay(2026-12-12)`(며칠 뒤), Then true이고 모두 초기화된다.
- Given 기준 날짜 `2026-12-08`, When `TryResetIfNewDay(2026-12-07)`(시계를 되돌림), Then false이고 아무것도 바뀌지 않는다.
- Given 계정 A로 `tap_100` 진행도 37.5·`gold_1000` 받음·날짜 `2026-12-08`을 저장, When 계정 A로 불러옴, Then 값이 모두 같다.
- Given 계정 A로 저장, When 계정 B로 불러옴, Then 날짜 없음(`DateTime.MinValue`)에 모두 0인 기본 상태다.
- Given 날짜 키가 `abc`, When 불러옴, Then 날짜 없음(`DateTime.MinValue`)에 모두 0인 기본 상태다.
- Given 날짜 없음(`DateTime.MinValue`)인 `DailyQuests`, When `TryResetIfNewDay(오늘)`, Then true이고 기준 날짜가 오늘이 된다.
- Given `tap_100`의 진행도 키만 `-3`(또는 숫자가 아님), When 불러옴, Then `tap_100`만 0·받음 false이고 나머지는 저장한 값이다.
- Given `tap_100`이 받음 1인데 진행도 50(목표 미달), When 불러옴, Then `tap_100`은 0·받음 false다.
- 모든 저장소 테스트는 끝날 때 자기가 쓴 키를 지운다.

**Play로 확인**
- Given 계정 A로 `tap_100`을 60까지 올리고 `gold_1000`을 받음, When Play를 멈췄다 다시 시작해 계정 A로 들어감, Then "60 / 100"과 `gold_1000` 완료가 그대로다.
- Given 계정 A의 진행이 있음, When 같은 기기에서 계정 B로 로그인, Then 계정 B는 모두 "0 / 목표"이고 계정 A의 진행이 보이지 않는다.
- Given 창을 엶, When 1초 이상 지켜봄, Then `ResetText`가 "초기화까지 HH:MM:SS"로 1초마다 줄어든다.
- Given 받지 않은 보상이 있는 채로 Play를 멈춤, When 기기 시계를 다음 날로 바꾸고 다시 시작, Then 모든 항목이 진행 중 "0 / 목표"이고 `RedDot`이 꺼져 있다.
- Given 기기 시계를 23:59:50으로 맞추고 창을 연 채 받기 가능한 퀘스트가 있음, When 자정을 넘김, Then 그 자리에서 모든 항목이 "0 / 목표"로 바뀌고, `RedDot`이 꺼지며, `ResetText`는 24:00:00 근처부터 다시 센다.
- Given 다음 날로 진행한 뒤, When 기기 시계를 전날로 되돌리고 다시 시작, Then 초기화되지 않고 진행이 그대로다.
