# 퀘스트 ADR

- 확정 스펙: `spec-fixed.md`
- 원본 기능 정의: `spec-original.md`
- 상태: **승인됨**

`spec-fixed.md`의 기획을 이 코드베이스에서 어떤 구조로 만들지 정한 기록이다. 구조는 `.claude/rules/outgame.md`의 다섯 계층(UI / UseCase / Manager / Domain / Repository)과 기존 도메인(출석, 업그레이드, 재화, 피버)의 선례를 따른다. 결정마다 **맥락**, **결정**, **장단점**을 적고, 결정에는 고르지 않은 안과 고르지 않은 이유도 함께 적는다.

## 기존 패턴과 다른 곳

아래 여섯 곳은 기존 패턴과 달라서 인터뷰로 하나씩 정했다. 나머지는 기존 선례를 그대로 따른다(HUD 버튼이 Inspector로 팝업을 받아 `Open`을 부르는 것, 항목을 미리 놓고 배열로 받는 것, double을 `"R"` 문자열로 저장하는 것, `Capybara.Hit`에서 아웃게임 Manager를 부르는 것).

| # | 달라지는 곳 | 기존 패턴 | 정한 것 | ADR |
| --- | --- | --- | --- | --- |
| 1 | 여러 엔티티를 묶는 엔티티 | 업그레이드: Manager가 `Dictionary<UpgradeType, Upgrade>`를 듦 | 묶음 엔티티 `DailyQuests`(기준 날짜 + `Quest` 6개)를 새로 둔다 | ADR-1 |
| 2 | 항목을 구분하는 이름 | 업그레이드: enum `UpgradeType` | 문자열 `Id`. 영어 소문자·숫자·밑줄만 쓴다 | ADR-5 |
| 3 | 저장소 인터페이스 | 출석 `Load()` / 업그레이드 `Load(UpgradeType)` | `Save(DailyQuests)` / `Load(IReadOnlyList<QuestSpec> specs)` | ADR-6 |
| 4 | 기존 UseCase가 새 도메인에 닿음 | `PurchaseUpgradeUseCase`는 재화·업그레이드만 다룸 | 레벨이 오른 뒤 `QuestManager.Report`를 부른다 | ADR-2 |
| 5 | UseCase가 UseCase를 부름 | UseCase끼리 부르지 않음 | `ClaimAllQuestsUseCase`가 `ClaimQuestUseCase`를 반복해서 부른다. 같은 도메인의 더 작은 시나리오를 재사용할 때만 허용한다 | ADR-7 |
| 6 | 자정 감지 | 출석: UI가 1초마다 읽고, 읽을 때 오늘 날짜로 계산 | 피버처럼 `QuestManager.Update`가 날짜가 바뀐 것을 보고 초기화한다 | ADR-3 |

## 한눈에 보기

```
Assets/01_Script/OutGame/Quest/
├─ 2. UseCase/
│  ├─ ClaimQuestUseCase.cs          퀘스트 하나의 보상 지급 → 받음 처리
│  └─ ClaimAllQuestsUseCase.cs      받기 가능한 퀘스트를 모두 ClaimQuestUseCase로 받음
├─ 3. Manager/
│  └─ QuestManager.cs               DailyQuests를 들고, 진행 보고·자정 초기화·저장·변경 알림
├─ 4. Domain/
│  ├─ QuestGoalType.cs              CapybaraTap / GoldEarned / UpgradeLevelUp
│  ├─ QuestState.cs                 InProgress / Claimable / Completed
│  ├─ QuestSpec.cs                  기획 한 줄(Id, 이름, 목표 종류, 목표 수치, 보상)
│  ├─ QuestSpecTableSO.cs           기획 6줄
│  ├─ Quest.cs                      엔티티: 기획 + 진행도 + 받음
│  ├─ DailyQuests.cs                엔티티: 기준 날짜 + Quest 목록, 하루 규칙
│  └─ IQuestRepository.cs
└─ 5. Repository/
   └─ QuestPlayerPrefsRepository.cs 계정별 PlayerPrefs 저장

Assets/01_Script/UI/Quest/
├─ UI_QuestButton.cs                RedDot, 창 열기
├─ UI_QuestPopup.cs                 ResetText, 정렬, ClaimAllButton, CloseButton
└─ UI_QuestItem.cs                  항목 하나의 상태별 모습, ClaimButton

Assets/07_Data/QuestSpecTable.asset

고치는 기존 파일
- InGame/Capybara/Capybara.cs            Hit에서 진행 보고(누르기, 번 골드)
- OutGame/Upgrade/2. UseCase/PurchaseUpgradeUseCase.cs   레벨이 오른 뒤 진행 보고
```

---

## ADR-1. 전체 구조: 하루 단위 엔티티 `DailyQuests` + Manager + UseCase + Repository (출석 패턴)

### 맥락
- 퀘스트는 기획 데이터(6줄), 날마다 바뀌는 상태(진행도, 받음), 기준 날짜, 보상 지급, 계정별 저장을 모두 가진다. 지금 있는 도메인 가운데 출석이 이 모양에 가장 가깝다.
- 정의서 비고는 "퀘스트 데이터와 진행 로직을 분리하여 확장성을 확보한다"를 요구한다.
- 확정 스펙의 규칙(자정 초기화, 시계를 되돌리면 무시, 목표에서 멈춤, 중복 지급 방지)은 날짜에 따라 결과가 달라진다. 그래서 EditMode에서 날짜를 넣어 확인할 수 있어야 한다.

### 결정
출석(`Attendance` + `AttendanceManager` + `ClaimAttendanceUseCase` + `AttendancePlayerPrefsRepository`)과 같은 구조로 만든다.

- **Domain**
  - `Quest`(엔티티): `QuestSpec`과 바뀌는 상태 `Progress`, `IsClaimed`를 들고 `State`를 계산한다. 상태는 `TryAddProgress(double amount)`와 `TryClaim()`으로만 바꾼다.
  - `DailyQuests`(엔티티): 기준 날짜 `Date`와 `Quest` 목록을 든다. 하루 단위 규칙을 모두 여기에 둔다. 메서드는 `today`를 매개변수로 받는다(예: `TryResetIfNewDay(DateTime today)`, `Report(QuestGoalType type, double amount)`, `TryClaim(string questId)`, `HasClaimable`, `GetDisplayOrder()`).
- **Manager**: `QuestManager`(`SingletonBehaviour<QuestManager>`)
  - `DailyQuests`를 들고 기획 테이블을 검증한다.
  - 진행 보고를 받고(ADR-2), 자정을 감지하며(ADR-3), 바뀔 때마다 저장하고 `event Action OnQuestChanged`로 알린다.
  - UI 타입과 TMPro는 모른다.
- **UseCase**: 보상 지급(재화)과 받음 처리(퀘스트)는 두 도메인을 함께 바꾸므로 UseCase에 둔다(ADR-7).
- **Repository**: `IQuestRepository`(Domain)를 `QuestPlayerPrefsRepository`가 구현한다(ADR-6).
- **UI**: 제공 프리팹 3종에 스크립트 하나씩 붙인다(ADR-8).

**고르지 않은 안**
- **B. 업그레이드 패턴 그대로**: Manager가 `Dictionary<Id, Quest>`와 기준 날짜를 따로 들고, 초기화·보고·정렬을 Manager가 6개를 돌며 처리한다. 기존 모양에 가장 가깝다. 하지만 6개를 함께 봐야 하는 규칙(한꺼번에 초기화, 정렬, 받을 것이 있는지)이 MonoBehaviour로 가서 EditMode로 확인할 수 없다. outgame.md의 "규칙은 Domain에만"과도 어긋난다.
- **C. 퀘스트마다 날짜를 들기**: `Quest`가 저마다 기준 날짜를 들고 `Quest.TryResetIfNewDay(today)`로 스스로 초기화한다. Manager는 Dictionary만 든다. 하지만 날짜가 6개로 갈라져, 저장 값이 어긋나면 다른 날의 상태가 섞일 수 있다. 스펙의 "모두 한꺼번에"와 맞지 않는다.

### 장단점
- **좋아지는 것**
  - 출석과 모양이 같아 새 개념 없이 읽힌다.
  - 하루 규칙 전체를 `DailyQuests.CreateNew(...)`(새 하루)나 `DailyQuests.Restore(...)`(저장된 하루)에 날짜를 넣어 EditMode에서 확인한다.
  - 기획 데이터(SO)와 진행 로직(엔티티)이 나뉘어 정의서 비고를 만족한다.
- **감수하는 것**
  - `Quest`와 `DailyQuests` 두 엔티티가 생긴다. 출석보다 Domain 파일이 많다.
- **나중에 바꿀 때**
  - 서버가 하루 판정을 맡게 되면 Manager가 `today`를 서버 시간으로 넘기기만 하면 된다.
  - 무작위 목록이나 요일별 목록으로 넓히려면 `DailyQuests`를 만드는 곳만 바꾼다.

---

## ADR-2. 진행도 입력: 행동이 일어나는 곳에서 `QuestManager.Report`를 직접 부른다

### 맥락
- 목표 세 가지의 출처가 다르다.
  - 카피바라 누르기와 번 골드는 `Capybara.Hit`에서 일어난다.
  - 업그레이드 레벨 상승은 `PurchaseUpgradeUseCase`에서 일어난다.
- 스펙은 "직접 누른 것만", "때려서 번 골드만(보상 골드 제외)", "피버 중 포함"을 요구한다.
- 지금 쓸 수 있는 이벤트로는 이 조건을 가릴 수 없다.
  - `CurrencyManager.OnCurrencyChanged`는 인자가 없다. 보상으로 들어온 골드와 때려서 번 골드를 구분하지 못한다.
  - 카피바라 타격에는 이벤트가 없다.
- outgame.md는 "인게임은 Manager의 공개 메서드로만 아웃게임에 닿는다"고 정한다. 피버도 `Capybara.Hit`에서 `FeverManager.Instance.Charge()`를 부르는 방식으로 만들었다(피버 PRD ADR-1).

### 결정
`QuestManager.Report(QuestGoalType type, double amount)` 하나를 입구로 두고, 출처에서 직접 부른다.

| 출처 | 부르는 곳 | 보고 |
| --- | --- | --- |
| 직접 누르기 | `Capybara.Hit`, `clickType == ClickType.Manul`일 때 | `Report(CapybaraTap, 1)` |
| 번 골드 | `Capybara.Hit`, 골드를 더한 직후(직접·자동 모두) | `Report(GoldEarned, clickInfo.Damage)` (피버 배율이 곱해진 값) |
| 업그레이드 | `PurchaseUpgradeUseCase.Execute`, `TryLevelUp`이 성공한 뒤 | `Report(UpgradeLevelUp, 1)` |

- 퀘스트 보상과 출석 보상은 `Report`를 부르지 않는다. 그래서 "보상 골드는 세지 않는다"가 따로 막지 않아도 지켜진다.
- `Report`는 그 목표 종류의 진행 중 퀘스트에만 더한다. 목표에서 멈추는 것(ADR-4)은 Domain이 맡는다.

**고르지 않은 안**
- **B. `QuestManager`가 다른 Manager의 이벤트를 구독**: `UpgradeManager.OnUpgradeChanged`를 구독하고, `CurrencyManager`에는 "번 골드" 이벤트를 새로 만든다. 정의서의 "이벤트 기반"에 문자 그대로 맞는다. 하지만 Manager끼리 서로 구독하는 선례가 없다. 또 `CurrencyManager`가 골드의 출처(타격/보상)를 알아야 해서 재화 도메인에 퀘스트 사정이 새어 들어간다.
- **C. 정적 이벤트 버스(`QuestEvents.Raise(...)`)**: 출처는 이벤트만 내고 퀘스트는 구독만 한다. 결합은 가장 느슨하다. 하지만 프로젝트에 없는 새 개념이 생긴다. 구독 순서와 해제를 따로 관리해야 하고, 목표가 3종뿐인 지금은 과하다.

### 장단점
- **좋아지는 것**
  - 무엇을 세는지가 부르는 자리 세 곳에 그대로 드러난다(누르기 조건, 피버 배율이 곱해진 골드, 성공한 업그레이드만).
  - 피버와 같은 접점(`Capybara.Hit`)을 써서 일관된다.
- **감수하는 것**
  - `Capybara.cs`와 `PurchaseUpgradeUseCase.cs`가 `QuestManager`를 알게 된다. ingame.md의 "Capybara는 고치지 않는다"는 연출을 더할 때의 규칙이므로, 이번 변경은 피버와 같이 게임 데이터 변경으로 본다.
  - `QuestManager`가 씬에 없으면 `Hit`이 실패한다. 씬 연결 때 함께 놓는다.
  - 정의서의 "이벤트 기반 갱신"은 화면 쪽(`OnQuestChanged`를 구독해 Refresh)에서 지킨다. 진행 입력 쪽은 직접 호출이다.
- **나중에 바꿀 때**
  - 목표 종류를 더하면(예: 피버 발동) 그 출처에서 `Report`를 한 줄 부르고 `QuestGoalType`에 값을 하나 더한다.
  - 출처가 많아지면 C안(이벤트 버스)으로 옮긴다.

### 업그레이드 진행을 누가 보고할지
- **결정**: `PurchaseUpgradeUseCase.Execute`가 `TryLevelUp` 성공 뒤 보고한다. 기존 UseCase가 재화·업그레이드·퀘스트 세 도메인을 다루게 된다. UseCase는 "여러 도메인이 함께 움직이는 한 시나리오"이므로 "업그레이드를 사면 퀘스트 진행이 오른다"도 그 시나리오의 일부로 본다. "행동이 일어난 곳이 알린다"는 규칙이 `Capybara.Hit`과 하나로 맞는다.
- **고르지 않은 안**
  - `QuestManager`가 `UpgradeManager.OnUpgradeChanged`를 구독: 업그레이드 코드를 고치지 않는다. 하지만 Manager끼리 같은 층에서 구독하는 일이 처음 생기고, Awake·Start 순서와 해제를 Manager가 챙겨야 한다.
  - `UI_UpgradeItem`이 구매 성공 뒤 보고: UI가 "무엇을 세는지"라는 규칙을 들게 된다. 다른 곳에서 업그레이드를 사면 진행이 빠진다.
- **장단점**: 세는 시점이 구매 성공 직후로 분명하다. 대신 기존 `PurchaseUpgradeUseCase`를 고치므로, 기존 테스트가 있으면 `QuestManager`가 없을 때의 동작을 구현 단계에서 정한다.

---

## ADR-3. 하루 판정과 초기화: Domain이 `today`를 받고, Manager가 날짜가 바뀐 것을 감지한다

### 맥락
- 스펙의 하루 규칙은 다음과 같다.
  - 기기 로컬 자정에 초기화한다.
  - 앱을 끈 채로 자정이 지나면 들어오는 순간 초기화한다.
  - 플레이 중 자정을 넘기면 그 순간 초기화한다.
  - 시계를 과거로 되돌리면 초기화하지 않고, 미래로 돌리면 초기화한다.
- 출석은 `Attendance.CanClaim(DateTime today)`처럼 날짜를 매개변수로 받아 테스트한다. 다만 출석은 "플레이 중 자정"을 UI가 1초마다 확인하는 방식이었다. 퀘스트는 자정에 **상태 자체**가 바뀌어야 하므로 UI가 아니라 Manager가 알아야 한다.

### 결정
- `DailyQuests.TryResetIfNewDay(DateTime today)`
  - `today.Date > Date`일 때만 모든 `Quest`의 진행도를 0으로, 받음을 false로 돌린다. 그리고 `Date = today.Date`로 바꾸고 true를 돌려준다.
  - 같은 날이거나 과거 날짜(시계를 되돌림)면 아무것도 바꾸지 않고 false를 돌려준다.
- `QuestManager`가 이 메서드를 부르는 때는 두 가지다.
  - **불러온 직후(Awake)**: 앱을 끈 채로 지난 자정을 처리한다.
  - **`Update`에서 날짜가 바뀐 프레임**: 플레이 중 자정을 처리한다. `TryResetIfNewDay`는 날짜 비교 한 번이라 매 프레임 부른다. 마지막으로 본 날짜를 Manager에 따로 두지 않는다(`DailyQuests.Date`와 같은 정보라서).
- true면 저장하고 `OnQuestChanged`를 낸다. 그러면 창이 열려 있어도 그 자리에서 0으로 바뀌고 `RedDot`이 꺼진다.
- `Report`와 `TryClaim`도 먼저 `TryResetIfNewDay`를 거친다. 자정 직후의 클릭이 어제 퀘스트에 더해지지 않게 하기 위해서다.
- 받기 UseCase는 보상을 지급하기 전에 `QuestManager.RefreshDay()`로 날짜부터 맞춘다(ADR-7). `TryClaim` 안의 확인만으로는 보상이 이미 지급된 뒤라 늦기 때문이다.
- `ResetText`에 쓸 남은 시간은 `QuestManager.TimeUntilReset`(다음 자정 − 지금)으로 내보낸다. UI는 1초마다 읽는다.

- `RedDot`은 `OnQuestChanged`로만 갱신한다. 출석처럼 1초마다 확인하지 않는다. `ResetText`의 1초 갱신은 화면 표시이므로 UI(`UI_QuestPopup.Update`)가 한다.

**고르지 않은 안**
- **B. 출석 패턴: 읽을 때 오늘 날짜로 계산**: 상태는 그대로 두고, 진행도·상태·받을 것이 있는지를 읽을 때마다 `today`를 넣어 "어제 것이면 0으로 보이게" 계산한다. 실제 초기화는 다음 보고나 받기 때 한다. UI가 1초마다 다시 읽는다. Manager에 `Update`가 필요 없다. 하지만 퀘스트 상태를 읽는 곳(항목 6개, `RedDot`, `ClaimAllButton`, 정렬)이 많아서, 모든 읽기에 `today`를 넘기고 "저장된 값"과 "보이는 값"을 따로 다뤄야 한다. 출석은 7칸짜리 계산 하나라 가벼웠지만 퀘스트에서는 실수할 곳이 많다.
- **C. 읽는 순간 초기화**: Manager의 읽기 프로퍼티가 불릴 때 날짜를 확인하고 그 자리에서 초기화·저장한다. 값을 읽기만 했는데 저장과 이벤트가 일어나는 숨은 부작용이 생기고, Refresh 중에 이벤트를 다시 받아 Refresh가 겹칠 수 있다.

### 장단점
- **좋아지는 것**
  - 자정 넘김, 과거·미래 시계, 앱을 끈 채 자정 지남을 모두 `DailyQuests`에 날짜를 넣어 EditMode로 확인한다.
  - 창이 닫혀 있어도 정확히 자정에 초기화된다.
- **감수하는 것**
  - `QuestManager.Update`가 매 프레임 날짜를 비교한다(비용은 작다). 출석과 자정 처리 방식이 달라지지만, Manager가 `Update`에서 상태를 바꾸는 선례(피버)가 있다.
  - 시계를 미래로 돌린 뒤 되돌리면, 미래 날짜가 기준이 되어 실제 날짜가 그날에 닿을 때까지 초기화되지 않는다. 출석과 같은 한계다(서버 시간 판정은 범위 밖).
- **나중에 바꿀 때**
  - Manager가 `today`를 서버 시간으로 바꿔 넘기면 Domain은 그대로다.

---

## ADR-4. 상태 모델: 진행도와 받음만 들고, 세 상태는 계산한다

### 맥락
- 스펙의 상태는 진행 중 → 받기 가능 → 완료 세 단계다.
- 목표를 채운 뒤에는 진행도가 멈춰야 한다. 보상은 한 번만 지급해야 한다(연타 포함).
- 상태를 따로 저장하면 진행도와 상태가 서로 어긋날 수 있다(예: 진행도 100/100인데 상태는 진행 중).

### 결정
- `Quest`는 `double Progress`와 `bool IsClaimed`만 들고, `State`는 계산한다.
  - `IsClaimed` → `Completed`
  - `Progress >= Target` → `Claimable`
  - 그 밖 → `InProgress`
- `TryAddProgress(double amount)`
  - `InProgress`가 아니거나 `amount <= 0`(NaN 포함)이면 false를 돌려준다.
  - 그 밖이면 `Progress = Math.Min(Progress + amount, Target)`으로 목표에서 멈춘다.
- `TryClaim()`: `Claimable`일 때만 `IsClaimed = true`로 바꾸고 true를 돌려준다. 이미 받았으면 false다. 연타해도 두 번째부터는 실패한다.
- 진행도는 `double`로 든다. 번 골드는 피버와 업그레이드 배율 때문에 소수가 될 수 있고, `Currency`도 `double`을 쓴다. 화면에는 버림한 정수를 쉼표와 함께 표시한다(ADR-8).

**고르지 않은 안**
- **B. `QuestState`를 저장 값으로 들고 진행도와 함께 바꿈**: 정의서의 네 상태 표를 그대로 옮기기 쉽다. 하지만 두 값이 어긋나는 경우를 막는 검증이 늘고, 저장 값도 늘어난다.
- **C. 진행도를 목표에서 멈추지 않고 계속 쌓고 표시만 자름**: 저장 값이 커지기만 하고 쓸 데가 없다. "목표에서 멈춘다"는 스펙과도 다르다.

### 장단점
- **좋아지는 것**
  - 어긋난 상태가 생길 수 없다.
  - 중복 지급 방지가 `TryClaim` 한 곳에서 끝난다.
  - 상태 전이를 모두 EditMode로 확인한다.
- **감수하는 것**
  - `State`를 읽을 때마다 계산한다(6개뿐이라 비용은 없다).
- **나중에 바꿀 때**
  - "수락 가능" 상태를 되살리려면 `IsAccepted`를 더하고 `State` 계산에 한 단계를 넣는다.

---

## ADR-5. 기획 데이터: `QuestSpecTableSO` 한 에셋에 6줄, 줄마다 고정 문자열 Id

### 맥락
- 스펙은 "목록을 바꾸고 싶으면 기획 데이터만 고친다", "목표 수치와 보상 금액은 1 이상"을 요구한다.
- 출석(`AttendanceRewardTableSO`)과 업그레이드(`UpgradeSpecTableSO`)는 SO 한 에셋에 줄을 두고, Manager가 Awake에서 검증한다.
- 저장(ADR-6)은 퀘스트마다 값을 남겨야 한다. 줄 순서를 키로 쓰면, 기획에서 줄 순서를 바꾸는 순간 다른 퀘스트의 진행도가 섞인다.

### 결정
- `QuestSpec`(직렬화 한 줄): `Id`(string, 예: `tap_100`), `Name`, `GoalType`(`QuestGoalType`), `Target`(double), `RewardType`(`CurrencyType`), `RewardAmount`(double). `[SerializeField] private` 필드와 읽기 전용 프로퍼티만 둔다. 값을 넣는 생성자도 두지 않는다(테스트는 `QuestSpecFactory`가 리플렉션으로 만든다). `ToReward()`로 `Currency`를 만든다.
- `QuestSpecTableSO`: `QuestSpec` 목록. 에셋은 `Assets/07_Data/QuestSpecTable.asset`이고, 값은 스펙 표의 6줄이다.
- 검증은 Domain 한 곳(`DailyQuests.CreateNew`·`Restore`)에서 한다. `QuestManager.Awake`는 테이블이 연결됐는지만 보고, 줄 내용은 불러올 때 Domain이 검증한다. 문제가 있으면 무엇인지 모두 모아 예외로 멈춘다.
  - 테이블이 비었거나 연결되지 않음
  - Id가 비었거나 겹침
  - Id에 영어 소문자, 숫자, 밑줄(`a-z`, `0-9`, `_`) 말고 다른 글자가 있음. Id가 저장 키에 그대로 들어가기 때문이다.
  - 이름이 빔
  - 목표 수치나 보상 금액이 1 미만
- 화면 순서의 "기획 데이터 순서(1~6번)"는 테이블의 줄 순서다.
- Id 예시: `tap_100`, `tap_1000`, `gold_1000`, `gold_50000`, `upgrade_5`, `upgrade_20`

**고르지 않은 안**
- **B. enum `QuestId`(업그레이드 패턴)**: `QuestId { Tap100, Tap1000, ... }`를 코드에 두고 기획 줄에서 고른다. 오타가 날 수 없다. 하지만 퀘스트를 하나 더할 때마다 enum을 고치는 코드 수정이 필요해서 "기획 데이터만 고친다"는 스펙과 어긋난다. 업그레이드는 종류마다 효과 계산식이 코드에 있어 enum이 맞지만, 퀘스트는 줄마다 데이터만 다르다.
- **C. 목표 종류 + 목표 수치를 이름으로 사용(`CapybaraTap_100`)**: Id 칸이 없어 입력이 적다. 하지만 목표 수치를 고치는 순간 이름이 바뀌어 그날 진행도가 사라진다. 같은 목표 종류와 수치를 가진 퀘스트를 두 개 둘 수도 없다.
- 그 밖에 검토한 것: 퀘스트마다 SO 에셋 하나(순서를 정할 곳과 Id 중복 검사가 어려움), 줄 번호를 키로 사용(줄 순서를 바꾸면 진행도가 다른 퀘스트로 옮겨 감).

### 장단점
- **좋아지는 것**
  - 기획 값을 한 에셋에서 고친다.
  - 순서를 바꿔도 저장이 깨지지 않는다.
  - 잘못된 값은 시작할 때 Console에서 바로 보인다.
- **감수하는 것**
  - 기획자가 Id를 직접 넣고, 한 번 정한 Id를 바꾸지 않아야 한다. Id를 바꾸면 그 퀘스트의 오늘 진행도가 사라진다. 하루 단위라 피해는 하루치다.
- **나중에 바꿀 때**
  - 무작위·요일별 목록은 이 테이블을 후보 목록으로 쓰고, 고르는 규칙만 더한다.
  - 에셋은 테스트 통과 후 사람이 Editor에서 만든다.

---

## ADR-6. 저장: 계정별 PlayerPrefs, 기준 날짜 키 하나 + 퀘스트마다 키 두 개

### 맥락
- 스펙은 다음을 요구한다.
  - 계정마다 따로 저장하고, 앱을 다시 켜도 이어진다.
  - 저장된 날짜가 오늘이 아니면 초기화된 상태로 보인다.
  - 값이 없거나 깨지면 오늘 처음 시작하는 상태로 본다.
- 기존 저장소는 모두 `{이메일}_도메인_항목` 키 하나에 값 하나다(예: `{이메일}_Attendance_ClaimedCount`). 목록을 한 키에 담은 선례는 없다.
- 번 골드 진행도는 클릭마다 바뀐다. `CurrencyManager`도 `Add`마다 저장하므로, 저장 빈도는 지금과 같은 수준이다.

### 결정
- `IQuestRepository`(Domain): `Save(DailyQuests quests)`, `DailyQuests Load(IReadOnlyList<QuestSpec> specs)`.
  - 출석 패턴(저장소가 엔티티를 만들어 돌려줌)에 기획 줄 목록만 넘기는 모양이다. `Save`와 `Load` 두 개만 약속하는 outgame.md 규칙을 지킨다.
  - SO 대신 줄 목록을 받으므로, 저장소 테스트에서 SO 에셋 없이 줄 목록만 만들어 넣을 수 있다.
- `QuestPlayerPrefsRepository(string email)`(Repository)의 키는 다음과 같다.

| 키 | 값 |
| --- | --- |
| `{이메일}_Quest_Date` | 기준 날짜 `yyyy-MM-dd`(InvariantCulture) |
| `{이메일}_Quest_{Id}_Progress` | 진행도. double을 `"R"` 형식 문자열로 저장 |
| `{이메일}_Quest_{Id}_Claimed` | 받음 0/1 |

- 불러오기 규칙
  - 날짜 키가 없거나 읽히지 않으면 **날짜 없음(`DateTime.MinValue`)에 모두 0**인 `DailyQuests`를 돌려준다. 저장소는 시계를 읽지 않는다. 불러온 직후 Manager의 `TryResetIfNewDay(오늘)`가 날짜를 오늘로 정하므로, 화면에는 오늘 처음 시작하는 상태로 보인다.
  - 퀘스트별 값이 없거나 깨졌으면(음수, NaN, 숫자 아님) 그 퀘스트만 0과 false로 둔다.
  - 진행도가 목표보다 크면 목표로 맞춘다.
  - 받음이 1인데 진행도가 목표보다 작으면 그 퀘스트를 0과 false로 둔다.
  - 테이블에서 빠진 Id의 키는 읽지 않는다.
- 날짜 비교와 초기화는 Repository가 하지 않는다. 불러온 뒤 Manager가 `TryResetIfNewDay`를 부른다(ADR-3).
- Manager는 상태가 바뀔 때마다(진행 보고, 받음, 초기화) 저장한다.

**고르지 않은 안 (인터페이스)**
- **B. 업그레이드 패턴(퀘스트마다 저장)**: `Save(Quest)` / `Load(string id)`에 날짜용 `SaveDate` / `LoadDate`를 더한다. 바뀐 퀘스트만 저장한다. 하지만 메서드가 네 개가 되어 `Save`·`Load`만 약속하는 규칙을 어긴다. 날짜만 저장되고 진행도는 저장되지 않는 중간 상태도 생길 수 있다.
- **C. 저장용 값 객체 `QuestSaveData`**: 저장소는 날짜와 Id별 값만 돌려주고 Manager가 기획 데이터와 합친다. 저장 전용 타입이 새로 생기고, 합치는 코드가 Manager(MonoBehaviour)에 들어가 EditMode로 확인하기 어렵다.

**고르지 않은 안 (키 형식)**
- **B. `JsonUtility`로 한 키에 통째로 저장**: 키가 하나라 저장과 삭제가 단순하다. 하지만 한 글자만 깨져도 모든 퀘스트가 초기화된다. 기존 저장소와 형식이 달라 서버 저장으로 옮길 때도 따로 다뤄야 한다.
- **C. 구분자 문자열(`tap_100:37:0|...`)로 한 키에 저장**: B와 같은 단점에 더해 파싱 코드를 손으로 써야 한다.

### 장단점
- **좋아지는 것**
  - 기존 저장소와 같은 모양이다.
  - 한 퀘스트의 값이 깨져도 그 퀘스트만 초기화된다.
  - EditMode 테스트가 키 단위로 저장·불러오기를 확인하고 끝날 때 자기 키를 지운다.
- **감수하는 것**
  - 키가 1 + 6×2 = 13개다.
  - `Save(DailyQuests)`는 클릭마다 키 13개를 모두 다시 쓴다. PlayerPrefs는 메모리에 쓰고 디스크에는 나중에 한 번에 쓰므로 체감 비용은 작다(재화도 클릭마다 저장한다). 문제가 되면 구현 안에서 바뀐 퀘스트의 키만 쓰게 바꾼다. 인터페이스는 그대로다.
  - 테이블에서 빠진 Id의 키는 지우지 않고 남는다(값은 작고 다시 읽지 않는다).
- **나중에 바꿀 때**
  - 게임 서버 저장으로 바꾸면 `IQuestRepository` 구현만 교체한다.
  - 저장 빈도가 문제가 되면 Manager가 일정 간격이나 앱 일시정지 때만 저장하게 바꾼다.

---

## ADR-7. 보상 받기: UseCase에서 재화를 먼저 지급하고, 그다음 받음 처리

### 맥락
- 받기는 재화(`CurrencyManager`)와 퀘스트(`QuestManager`) 두 도메인을 함께 바꾼다. outgame.md는 여러 도메인을 바꾸는 일을 UseCase로 하게 한다.
- 스펙은 다음을 요구한다.
  - 받는 순간 앱이 꺼지면 보상을 잃지 않는 쪽을 우선한다(출석과 같음).
  - 연타해도 한 번만 지급한다.
  - "모두 받기"는 받기 가능한 퀘스트를 모두 받는다.

### 결정
- `ClaimQuestUseCase`
  - `CanExecute(string questId)`: 그 퀘스트가 `Claimable`인지 `QuestManager`에 묻는다.
  - `Execute(string questId)`: 먼저 `QuestManager.RefreshDay()`로 자정이 지났는지 확인한다(지났으면 초기화). 그다음 `CanExecute`를 다시 확인하고, **`CurrencyManager.Add(보상)`을 먼저** 한 뒤 `QuestManager.TryClaim(questId)`로 받음을 저장한다. 날짜를 먼저 맞추지 않으면, 자정이 바뀐 프레임에 누른 받기가 어제 퀘스트의 보상을 지급할 수 있다.
- `ClaimAllQuestsUseCase`
  - `CanExecute()`: `QuestManager.HasClaimable`이다.
  - `Execute()`: 먼저 `QuestManager.RefreshDay()`로 날짜를 맞춘다. 그다음 받기 가능한 Id 목록을 복사한 뒤, 하나씩 `ClaimQuestUseCase.Execute`를 부른다.
- 퀘스트 보상 골드는 `Report`를 부르지 않는다(ADR-2). 그래서 "골드 모으기"에 더해지지 않는다.
- 연타 방지는 `Quest.TryClaim`과 `CanExecute` 재확인이 맡는다. 같은 프레임에 두 번 눌러도 두 번째는 `Claimable`이 아니어서 지급 전에 멈춘다.

- **UseCase가 UseCase를 부르는 것**은 이 프로젝트에서 처음이다. **같은 도메인의 더 작은 시나리오를 재사용할 때만** 허용한다. "퀘스트 하나 받기"와 "모두 받기"는 버튼이 다른 별개의 시나리오이므로, 클래스마다 `CanExecute` / `Execute` 한 쌍이라는 기존 모양을 지킨다. outgame.md 자체는 고치지 않는다.

**고르지 않은 안 (모두 받기의 모양)**
- **B. UseCase 하나에 메서드 네 개**: `ClaimQuestUseCase`에 `CanExecute(id)` / `Execute(id)` / `CanExecuteAll()` / `ExecuteAll()`을 둔다. UseCase끼리 부르지 않는다. 하지만 한 클래스가 두 시나리오를 맡고 `CanExecute` / `Execute` 한 쌍이라는 모양이 깨진다.
- **C. UseCase 두 개, 각자 따로 구현**: 모두 받기가 "재화 지급 → 받음 처리" 순서를 직접 반복한다. 같은 순서가 두 곳에 생겨 한쪽만 고치면 두 버튼의 결과가 달라진다.

**고르지 않은 안 (받는 순서)**
- **B. 받음을 먼저 저장하고 재화를 지급**: 중복 지급은 완전히 막힌다. 하지만 그 사이에 앱이 꺼지면 보상 없이 완료가 된다. 스펙의 "보상을 잃지 않는 쪽"과 반대다.
- **C. `QuestManager`가 직접 `CurrencyManager.Add`를 부름**: UseCase 파일이 없어진다. 하지만 Manager가 다른 도메인을 바꾸게 되어 outgame.md의 계층 규칙을 어긴다.

### 장단점
- **좋아지는 것**
  - 출석 수령(`ClaimAttendanceUseCase`)과 같은 순서와 모양이다.
  - 모두 받기가 개별 받기를 재사용해, 두 버튼의 결과가 항상 같다.
- **감수하는 것**
  - 재화 저장과 받음 저장 사이에 앱이 꺼지면 같은 보상을 한 번 더 받을 수 있다(스펙에서 받아들인 위험).
  - 모두 받기는 퀘스트 수만큼 저장과 `OnQuestChanged`·`OnCurrencyChanged`를 낸다(최대 6번).
- **나중에 바꿀 때**
  - 서버가 지급을 맡으면 `Execute` 안을 서버 요청 하나로 바꾸고, 응답으로 두 Manager를 갱신한다.

---

## ADR-8. 화면: 프리팹 3종에 UI 스크립트 하나씩, 정렬은 창을 열 때 Domain에 묻는다

### 맥락
- 제공 프리팹은 `UI_QuestButton`(`RedDot`), `UI_QuestPopup`(`ResetText`, `QuestList`, `ClaimAllButton`, `CloseButton`), `UI_QuestItem`(`NameText`, `ProgressBar`, `ProgressText`, `RewardIcon`, `RewardText`, `ClaimButton`)이다. CLAUDE.md는 코드로 UI를 만들지 못하게 한다.
- 스펙의 화면 규칙은 다음과 같다.
  - 창을 열 때 받기 가능 → 진행 중 → 완료 순으로 정렬하고, 열려 있는 동안에는 자리를 고정한다.
  - 진행도를 바로 갱신한다.
  - 상태마다 스프라이트를 바꾼다.
  - 받을 것이 없으면 모두 받기를 회색으로 둔다.
- 출석 UI는 `UI_AttendanceButton` / `UI_AttendancePopup` / `UI_AttendanceSlot` 세 스크립트로 나뉘어 있다.

### 결정
- **`UI_QuestButton`**
  - `OnQuestChanged`를 구독해 `RedDot`을 `QuestManager.HasClaimable`로 켜고 끈다.
  - 누르면 `UI_QuestPopup.Open()`을 부른다.
- **`UI_QuestPopup`**
  - `Open()`
    - `UI_QuestItem` 6개는 Editor에서 `QuestList/Content` 아래에 미리 놓아 두고 Inspector 목록으로 받는다. 코드로 항목을 만들지 않는다.
    - `QuestManager.GetDisplayOrder()`(Domain `DailyQuests.GetDisplayOrder()`: 상태 우선순위, 그다음 테이블 순서)로 받은 Id 순서대로 항목에 `Bind`하고 `SetSiblingIndex`로 자리를 정한다.
  - 창이 열려 있는 동안 `OnQuestChanged`를 받으면 항목의 모습만 Refresh하고 순서는 바꾸지 않는다. 창이 닫혀 있으면 Refresh하지 않는다. `Open`이 창을 먼저 켠 뒤 다시 그린다.
  - `Update`에서 1초마다 `QuestManager.TimeUntilReset`으로 `ResetText`("초기화까지 HH:MM:SS")를 갱신한다.
  - `ClaimAllButton.interactable = ClaimAllQuestsUseCase.CanExecute()`로 두고, 누르면 `Execute()`를 부른다.
  - `CloseButton`을 누르면 닫는다.
- **`UI_QuestItem`**
  - `Bind(string questId)`로 자기 퀘스트를 정한다. `Refresh()`에서 `State`에 따라 상태별 스프라이트 세 벌(Inspector 참조)과 라벨("진행 중"/"받기"/"완료")을 바꾼다.
  - `ProgressText`는 `Math.Floor(Progress)`와 `Target`을 `"N0"`으로 표시한다(예: "12,345 / 50,000").
  - `ClaimButton`은 `Claimable`일 때만 `ClaimQuestUseCase.Execute(questId)`를 부른다.
- 구독은 `Start`, 해제는 `OnDestroy`에서 한다(CLAUDE.md).

**고르지 않은 안**
- **B. 정렬을 UI에서 직접 계산**: 파일 하나가 단순해진다. 하지만 정렬 규칙이 스펙에 적힌 규칙인데 EditMode로 확인할 수 없다. "UI는 규칙을 들고 있지 않는다"도 어긴다.
- **C. 팝업 하나가 항목까지 모두 그림(`UI_QuestItem` 스크립트 없음)**: 스크립트 수는 줄어든다. 하지만 팝업이 항목 6개의 자식을 모두 알아야 하고, 출석 UI의 나눔과도 다르다.

### 장단점
- **좋아지는 것**
  - 프리팹 하나에 스크립트 하나라 자식 이름과 책임이 바로 대응한다.
  - 정렬 규칙을 EditMode로 확인한다.
  - 열려 있는 동안 자리 고정이 "Open 때만 정렬"로 자연스럽게 지켜진다.
- **감수하는 것**
  - 상태별 스프라이트(배경, 버튼, 진행 막대 배경·채움, 아이콘 틀)를 항목마다 Inspector에서 연결해야 한다. 프리팹에서 한 번 연결해 두면 인스턴스가 공유한다.
  - 기획에서 퀘스트 수를 바꾸면 `Content` 아래 항목 수도 Editor에서 맞춰야 한다. 개수가 맞지 않으면 팝업이 시작할 때 Console에 오류를 남긴다.
- **나중에 바꿀 때**
  - 퀘스트 수가 많아져 스크롤이 길어지면 항목 재사용을 검토한다(오브젝트 풀링은 지금 범위 밖).

---

## 이 ADR로 확인할 수 있는 것 (EditMode)

| 대상 | 확인할 경계 |
| --- | --- |
| `Quest` | 0에서 목표 직전·정확히 목표·목표 초과 보고 / 0·음수·NaN 보고 거부 / 받기 가능에서만 받기 성공, 두 번째 받기 실패 / 완료 뒤 보고 무시 |
| `DailyQuests` | 같은 날·다음 날·며칠 뒤·과거 날짜로 초기화 여부 / 목표 종류별 보고가 그 종류에만 더해짐 / `HasClaimable` / 표시 순서(상태 우선순위, 같은 상태는 테이블 순서) |
| `QuestPlayerPrefsRepository` | 저장 뒤 불러오기 일치 / 계정 A·B 분리 / 키 없음·날짜 깨짐·진행도 깨짐·받음인데 미달 → 기본값 / 테스트 끝에 자기 키 삭제 |
| 테이블 검증 | Id 빔·중복·형식 위반(대문자, 공백, 하이픈), 이름 빔, 목표·보상 1 미만 |

Play로만 확인하는 것: `Capybara.Hit`과 업그레이드 구매에서 진행이 오르는지, 자정 넘김 때 창이 그 자리에서 바뀌는지, `RedDot`, 정렬과 자리 고정, `ResetText`, 상태별 스프라이트.
