---
paths:
  - "Assets/01_Script/OutGame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

## 아웃게임 구조

모든 아웃게임 기능(재화, 업그레이드, 앞으로 만들 계정·출석 등)이 같은 구조를 따른다.

### 폴더

- 도메인마다 `Assets/01_Script/OutGame/<도메인>/` 폴더를 하나 두고, 그 안을 계층 번호 폴더 `2. UseCase`, `3. Manager`, `4. Domain`, `5. Repository`로 나눈다. 필요 없는 계층 폴더는 만들지 않는다.
- 1계층 화면은 `Assets/01_Script/UI/<도메인>/`에 둔다. 클래스 이름은 `UI_` 로 시작한다.
- 여러 도메인을 한꺼번에 저장하는 것처럼 도메인에 속하지 않는 코드만 `OutGame` 바로 아래에 둔다.

### 다섯 계층

1. **Presentation(UI)**: 값을 그리고 입력을 받는다. 규칙과 계산은 들고 있지 않고, 아래 계층에 묻거나 맡긴다. 이벤트 구독은 Start에서, 해제는 OnDestroy에서 한다.
2. **UseCase**: "재화로 업그레이드를 산다"처럼 여러 도메인이 함께 움직이는 한 시나리오다. `CanExecute`로 가능한지 묻고 `Execute`로 실행한다. 상태는 들고 있지 않는다.
3. **Manager**: 한 도메인의 데이터를 들고 있는 `SingletonBehaviour<T>`다. 불러오기와 저장 시점을 정하고, 바뀌면 `event Action`으로 알린다. UI 타입과 TMPro를 모른다.
4. **Domain**: 값 객체, 엔티티, 기획 데이터, 저장소 인터페이스를 둔다. 게임 규칙(비용 공식, 검증, 계산)은 여기에만 둔다.
5. **Repository**: Domain의 저장소 인터페이스를 구현해 실제로 저장하고 불러온다(PlayerPrefs, 서버 등). 저장 형식과 키는 이 계층만 안다.

### 참조 방향

- 위에서 아래로만 참조한다: UI → UseCase → Manager → Domain. Repository는 Domain의 인터페이스를 구현하므로 Domain을 향한다(Domain ← Repository).
- 아래 계층은 위 계층을 부르지 않는다. 변화는 Manager의 이벤트로만 위에 알린다.
- 예외 1: UI는 값을 읽거나 이벤트를 구독할 때 Manager를 바로 쓴다. 상태를 바꾸는 일, 특히 여러 도메인을 바꾸는 일은 UseCase를 거친다.
- 예외 2: Manager는 저장소를 인터페이스 필드로 들고, 구현체는 Awake에서 직접 만들어 넣는다(예: `_repository = new PlayerPrebsRepository()`).
- 예외 3: 인게임은 Manager의 공개 메서드와 프로퍼티로만 아웃게임에 닿는다(아래 "인게임과의 접점").

### 구성 요소

- **값 객체**(4. Domain, 예: `Currency`): `readonly struct`로 만들고, 만든 뒤 바뀌지 않으며 모든 값이 같으면 같다. 잘못된 값은 생성자에서 예외로 막고, 계산은 새 값을 돌려준다. UnityEngine을 참조하지 않고 숫자에서 저절로 바뀌지 않는다.
- **엔티티**(4. Domain, 예: `Upgrade`): 기획 데이터와 바뀌는 상태(레벨 등)를 함께 들고, 식별자(종류)로 같음을 따진다. 생성자에서 기획 값과 상태를 검증하고, 상태는 `Try...` 메서드로만 바꾸며 실패하면 false를 돌려준다.
- **기획 데이터**(4. Domain, 예: `UpgradeSpec`, `UpgradeSpecTableSO`): Inspector에서 넣는 `[SerializeField] private` 필드와 읽기 전용 프로퍼티로만 이뤄진다. 플레이 중에 바뀌는 값은 넣지 않는다. ScriptableObject를 쓰므로 UnityEngine 참조를 허용한다.
- **저장소**(인터페이스는 4. Domain, 구현은 5. Repository): 인터페이스는 도메인 타입으로 `Save`와 `Load`만 약속한다. 구현은 바뀌는 상태만 저장하고, 저장된 값이 없거나 잘못됐으면 기본값을 돌려준다.
- **유스케이스**(2. UseCase, 예: `PurchaseUpgradeUseCase`): `Execute` 안에서도 `CanExecute`를 다시 확인한다. 비용을 먼저 빼고 성공했을 때만 상태를 바꾼다.

### 인게임과의 접점

- 인게임은 재화와 파워를 Manager로만 읽고 쓴다. 타격은 `CurrencyManager.Add`로 골드를 더하고, 클릭 대미지는 `UpgradeManager.ClickPower`, 오리 대미지는 `UpgradeManager.AutoPower`로 읽는다.
- 파워처럼 다른 값에서 계산되는 값은 저장하지 않고 읽을 때마다 Manager가 계산한다.
