# 피버 모드 PRD

- 원본 기능 정의: `spec-original.md`
- 확정 스펙: `spec-fixed.md`

## 1. 개요

### 목적
카피바라를 계속 누르는 행동에 보상을 준다. 수동 클릭으로 게이지를 채우면 잠깐 대미지가 두 배가 되는 피버 모드가 켜진다.

- 범위: CLAUDE.md는 피버를 "만들지 않는 것"에 두었지만, 2026-12-08 사용자 요청으로 이번 기능의 범위에 넣는다.

### 핵심 동작
- 수동 클릭 1회마다 피버 게이지가 1칸 찬다. 오리 자동 공격은 게이지를 채우지 않는다.
- 게이지가 가득 차면 피버가 시작되고 `Banner`(「FEVER MODE」)가 켜진다.
- 피버 중에는 수동 클릭과 오리 공격 모두 대미지가 두 배다. 골드와 대미지 플로터도 같이 두 배다.
- 피버 중 게이지는 남은 시간만큼 줄어들고, 피버 중 클릭은 게이지에 쌓이지 않는다.
- 피버가 끝나면 게이지가 0이 되고 `Banner`가 꺼진다.
- 피버 상태는 저장하지 않는다. GameScene에 들어올 때마다 0부터 시작한다.

### 기획 값

| 가득 차는 클릭 수 | 피버 지속 시간 | 대미지 배율 |
| --- | --- | --- |
| 50회 | 10초 | ×2 |

`Assets/07_Data/FeverSpec.asset`(`FeverSpecSO`)에 둔다.

### 성공 기준
- `spec-fixed.md`의 피버 규칙과 엣지 케이스(49→50 경계, 남은 시간 경계, 큰 `Tick`, 0·음수 `Tick`)가 EditMode 테스트로 검증된다.
- 막아야 할 악용: 오리만으로 피버가 오지 않는다. 피버 중 연타로 피버 시간이 늘거나 다음 게이지가 쌓이지 않는다. 기기 시계를 바꿔도 피버에 영향이 없다.
- 저장: 저장하지 않으므로 앱을 다시 켜거나 계정을 바꾸면 게이지 0, 피버 꺼짐으로 시작한다.

## 2. 사용자 스토리

| # | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, 누를수록 피버 게이지가 차는 것을 보고 싶다. 그래야 피버까지 얼마나 남았는지 알 수 있다. | 수동 클릭마다 `Gauge/Fill`이 클릭 수 ÷ 50만큼 차고 `Gauge/Percent`가 버림한 정수 %를 보인다(25회 → "50%"). 오리 공격으로는 변하지 않는다. |
| US-2 | 플레이어로서, 게이지가 가득 차면 피버가 시작된 것을 바로 알고 싶다. | 50번째 수동 클릭 뒤 `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀐다. |
| US-3 | 플레이어로서, 피버 중에는 더 많은 골드를 벌고 싶다. 그래야 게이지를 채운 보람이 있다. | 피버 중 수동 클릭과 오리 공격의 골드와 대미지 플로터 숫자가 두 배다. 게이지를 채운 50번째 클릭은 일반 대미지다. |
| US-4 | 플레이어로서, 피버가 언제 끝나는지 알고 싶다. | 피버 중 `Fill`과 `Percent`가 남은 시간 ÷ 10초로 100%에서 0%로 줄어든다. |
| US-5 | 플레이어로서, 피버가 끝나면 다시 게이지를 채우고 싶다. | 피버가 끝나면 `Banner`가 꺼지고, `Fill` 스프라이트가 `Main_FeverGaugeFill`로 돌아오며, 게이지는 0%다. 다음 수동 클릭부터 다시 찬다. |
| US-6 | 운영자로서, 피버가 직접 누른 만큼만 오길 원한다. 그래야 피버가 끝없이 이어지지 않는다. | 오리 공격, 피버 중 연타, 기기 시계 변경으로 피버가 시작되거나 늘어나지 않는다. |
| US-7 | 기획자로서, 코드를 고치지 않고 클릭 수, 지속 시간, 배율을 바꾸고 싶다. | `Assets/07_Data/FeverSpec.asset`의 Inspector에서 세 값을 바꿀 수 있다. 값이 잘못되면 시작할 때 무엇이 문제인지 알려 준다. |

## 3. 기술 결정

ADR 형식으로 남긴다. ADR-1은 전체 구조, ADR-2부터는 `spec-fixed.md`에서 정한 규칙과 흐름이다. 모두 **승인됨** 상태다.

### ADR-1. 피버 구조: 엔티티 + `Capybara.Hit`에서 처리(Upgrade 패턴)

- **Context**: 피버 상태(쌓인 클릭 수, 남은 시간, 피버 여부)를 어떤 모양으로 들고, 누가 바꾸고, 인게임 타격과 어디서 만날지 정해야 한다. 프로젝트에는 세 가지 선례가 있다. `Upgrade`·`Attendance`는 바뀌는 엔티티를 Manager가 드는 방식, `Currency`는 불변 값 객체, 인게임 연출은 `IFeedback`을 Capybara에 붙이는 확장점이다. 피버는 저장하지 않으므로 Repository가 없고, 인게임 타격(`Clicker`, `AutoClicker` → `Capybara.Hit`)과 맞닿는다. ingame.md는 "게임 데이터는 `Capybara.Hit`에서만 바꾼다"고 정한다.
- **Decision**: 엔티티 중심 구조로 만들고, 인게임 접점은 `Capybara.Hit` 한 곳에 둔다.
  - `4. Domain/Fever`(class 엔티티): 생성자 `Fever(int clicksToFill, float durationSeconds, double damageMultiplier)`에서 기획 값을 검증한다(클릭 수 1 이상, 시간 0 초과, 배율 1 이상, 어기면 `ArgumentOutOfRangeException`). 상태 `ChargedClicks`, `RemainingSeconds`, `IsActive`와 계산 값 `DamageMultiplier`(피버 중 배율, 아니면 1), `GaugeRatio`(충전 중 클릭 수 ÷ 가득 차는 클릭 수, 피버 중 남은 시간 ÷ 지속 시간), `GaugePercent`(`GaugeRatio × 100` 버림)를 가진다. 상태는 `TryCharge()`와 `Tick(float deltaSeconds)`로만 바꾸고, 바뀌지 않았으면 false를 돌려준다.
  - `4. Domain/FeverSpecSO`: `ClicksToFill`, `DurationSeconds`, `DamageMultiplier` 기획 값. `[SerializeField] private` 필드와 읽기 전용 프로퍼티만 둔다.
  - `3. Manager/FeverManager`(`SingletonBehaviour<FeverManager>`): `[SerializeField] FeverSpecSO`를 받아 Awake에서 `Fever`를 만든다(에셋이 없거나 값이 잘못되면 무엇이 문제인지 적어 멈춘다). `IsActive`, `DamageMultiplier`, `GaugeRatio`, `GaugePercent`를 내보내고, `Charge()`와 `Update`의 `Tick(Time.deltaTime)`에서 상태가 바뀌면 `event Action OnFeverChanged`를 낸다. 로그인 이메일을 쓰지 않는다.
  - `InGame/Capybara/Capybara.Hit`: 받은 대미지에 `FeverManager.Instance.DamageMultiplier`를 곱해 `ClickInfo`를 만들고, 골드를 더한 뒤, `ClickType.Manul`이면 `FeverManager.Instance.Charge()`를 부르고, 연출을 재생한다.
  - `UI/Fever/UI_FeverGauge`: `OnFeverChanged`를 구독해 `Fill`, `Percent`, `Fill` 스프라이트, `Banner`를 그린다.
  - 여러 도메인을 함께 바꾸는 시나리오가 없으므로 `2. UseCase`는 만들지 않는다.
- **Alternatives**:
  - 안 B. 불변 값 객체 `FeverState`(Currency 패턴) + `Hit`에서 처리: 같은 입력에 같은 출력이라 가장 순수하지만, 매 프레임 바뀌는 상태를 값 객체로 두는 선례가 없고 Manager가 `Charge`·`Tick`마다 새 값을 갈아 끼우는 코드가 반복된다.
  - 안 C. 엔티티 + `IFeedback`(`FeverChargeFeedback`)으로 충전, 클리커에서 배율: `Capybara.cs`를 고치지 않지만 "연출 쪽에서는 게임 데이터를 바꾸지 않는다"를 어기고, 배율이 `Clicker`·`AutoClicker` 두 곳에 중복되며, 충전이 연출 순서에 기대 EditMode로 확인할 수 없다.
- **Consequences**:
  - 좋아지는 것: `Upgrade`·`Attendance`와 같은 모양이라 읽기 쉽다. 배율과 충전 순서(ADR-10)가 `Hit` 한 메서드에 드러나고, 수동 클릭과 오리가 같은 자리에서 두 배가 된다(ADR-3). 규칙 전체를 `new Fever(50, 10f, 2)`로 EditMode에서 확인한다.
  - 감수하는 것: `Capybara.Hit`이 `FeverManager`를 직접 부른다. ingame.md의 "Capybara는 고치지 않는다"는 연출 추가에 대한 규칙이므로 이번 변경은 게임 데이터 변경으로 본다. `FeverManager`가 씬에 없으면 `Hit`이 실패하므로 씬 연결 이슈에서 함께 놓는다.
  - 나중에 바꿀 때: 피버 상태를 서버와 맞춰야 하면 `Fever`를 스냅샷 가능한 모양으로 바꾸거나 Repository를 더한다. 배율을 다른 효과와 합쳐야 하면 `Hit`의 곱셈 한 줄만 고친다.

### ADR-2. 게이지 충전: 수동 클릭만 1칸씩

- **Context**: 원본 정의서는 "카피바라를 누를 때마다 게이지가 찬다"고만 쓴다. 카피바라를 때리는 길은 수동 클릭(`ClickType.Manul`)과 오리 자동 공격(`ClickType.Auto`) 두 가지다.
- **Decision**: `Capybara.Hit`에서 `clickType == ClickType.Manul`일 때만 `FeverManager.Charge()`를 부른다. `Fever.TryCharge()`는 한 번에 `ChargedClicks`를 1 올린다.
- **Alternatives**:
  - 수동 클릭과 오리 둘 다 채움: 오리만으로 피버가 주기적으로 와서 게이지가 "계속 눌렀다"는 뜻을 잃는다.
  - 대미지만큼 채움: 업그레이드가 오를수록 게이지가 빨리 차서 목표치를 계속 다시 맞춰야 하고, 정의서 비고도 "몇 번 눌러야"로 횟수를 기준으로 한다.
- **Consequences**: 판정에 이미 있는 `ClickType`만 쓰므로 새 정보가 필요 없다. 오리 업그레이드는 피버 빈도에 영향을 주지 않는다. 나중에 오리도 채우게 하려면 `Hit`의 조건 한 줄만 바꾼다.

### ADR-3. 두 배 대상: 수동 클릭과 오리 공격 모두

- **Context**: 정의서는 "피버 모드 동안 대미지가 두 배"라고만 쓰고 대상을 가리지 않는다. 게이지는 수동 클릭만 채우기로 했으므로 두 배 대상을 따로 정해야 한다.
- **Decision**: `Capybara.Hit`에서 `clickType`과 상관없이 대미지에 `FeverManager.Instance.DamageMultiplier`를 곱한다. 곱한 값이 `ClickInfo.Damage`가 되어 골드(`CurrencyManager.Add`)와 대미지 플로터에 같이 쓰인다.
- **Alternatives**:
  - 수동 클릭만 두 배: 같은 피버 화면에서 숫자가 어떤 것은 두 배, 어떤 것은 그대로라 플레이어가 효과를 헷갈린다.
  - 표시만 두 배: 보이는 숫자와 얻는 골드가 달라지고, "게임 데이터는 `Hit`에서만 바꾼다"와 어긋난다.
- **Consequences**: 골드와 표시가 항상 같다. 피버 중 평균 수입이 오리 몫까지 늘어나므로 밸런스 조정은 배율이나 지속 시간으로 한다. `UpgradeManager.ClickPower`·`AutoPower`는 바꾸지 않아 업그레이드 표시와 피버가 섞이지 않는다.

### ADR-4. 피버 중 클릭: 게이지에 쌓이지 않고, 끝나면 0

- **Context**: 정의서는 "피버가 끝나면 게이지가 빈다"고만 쓴다. 피버 중에 플레이어가 계속 누르는 클릭을 어떻게 다룰지 정해야 한다.
- **Decision**: `Fever.TryCharge()`는 `IsActive`이면 아무것도 바꾸지 않고 false를 돌려준다. 피버가 시작될 때 `ChargedClicks`를 0으로 돌리고, 끝날 때 게이지는 0에서 다시 시작한다.
- **Alternatives**:
  - 피버 중에도 다음 게이지가 쌓임: 끝나는 순간 게이지가 비어 있지 않아 정의서와 어긋나고, 쉬지 않고 누르면 피버가 거의 끊기지 않는다.
  - 피버 중 클릭이 시간을 늘림: 피버가 끝나지 않는 악용이 생겨 상한 규칙이 더 필요하다.
- **Consequences**: 상태가 "충전 중 / 피버 중" 두 가지로 나뉘어 경계값 테스트가 단순하다. 피버 중 연타는 대미지 말고는 아무 효과가 없다.

### ADR-5. 기획 데이터: `FeverSpecSO` 하나에 50회·10초·×2

- **Context**: 정의서는 클릭 수와 지속 시간을 정하지 않았고, 배율은 ×2라고 썼다. CLAUDE.md는 기획 값을 `Assets/07_Data`에 두게 한다.
- **Decision**: `FeverSpecSO`(`[CreateAssetMenu]`)에 `_clicksToFill = 50`, `_durationSeconds = 10`, `_damageMultiplier = 2`를 두고 `Assets/07_Data/FeverSpec.asset`으로 만든다. 검증은 `Fever` 생성자가 하고, `FeverManager.Awake`가 에셋이 없거나 생성이 실패하면 무엇이 문제인지 적어 멈춘다. `.asset` 파일은 EditMode 테스트 통과 뒤 사용자가 Editor에서 만든다.
- **Alternatives**:
  - `FeverManager`의 Inspector 필드: 값이 씬 안에 묻혀 기획 데이터 폴더에서 보이지 않는다.
  - 코드 상수: 값을 바꿀 때마다 코드를 고치고 다시 컴파일해야 한다.
- **Consequences**: 업그레이드·출석과 같은 자리에서 기획 값을 바꾼다. SO 테스트는 `JsonUtility.FromJsonOverwrite`로 값을 넣어 확인한다. 참고로 빠르게 누를 때 시간의 절반이 피버이고 평균 수입은 약 ×1.5다.

### ADR-6. 저장: 저장하지 않음

- **Context**: 정의서에 저장 이야기가 없고, 피버는 "잠깐" 켜지는 순간 효과다. 기존 도메인은 모두 계정별 PlayerPrefs 저장소를 둔다.
- **Decision**: 피버 상태는 `FeverManager`의 메모리에만 둔다. 저장소 인터페이스, `5. Repository`, PlayerPrefs 키를 만들지 않는다. GameScene에 들어올 때마다 `new Fever(...)`로 0부터 시작한다.
- **Alternatives**:
  - 게이지만 계정별 저장(`{이메일}_Fever_Gauge`): 클릭마다 저장하거나 저장 시점을 따로 정해야 해 50번에 한 번 차는 게이지에 비해 비용이 크다.
  - 게이지와 남은 시간 모두 저장: 종료 시각을 저장하므로 `DateTime.Now`와 시계 조작 처리가 다시 생긴다.
- **Consequences**: 계정 전환, 저장 값 깨짐, 앱 종료 타이밍 문제가 모두 없다. 앱을 다시 켜면 모은 게이지를 잃는다. 나중에 저장이 필요하면 `IFeverRepository`와 구현을 더하고 Manager Awake에서 불러온다.

### ADR-7. 게이지 표시: 피버 중에는 남은 시간으로 줄어듦

- **Context**: `UI_FeverGauge`에는 `Gauge/Fill`(Filled·Horizontal)과 `Gauge/Percent`만 있고 남은 피버 시간을 보여 줄 자리가 따로 없다.
- **Decision**: `UI_FeverGauge`가 `FeverManager.GaugeRatio`를 `Fill.fillAmount`에, `GaugePercent`를 `Percent`에 `"{n}%"`로 넣는다. `GaugeRatio`는 충전 중 클릭 수 ÷ 50, 피버 중 남은 시간 ÷ 10초다. 피버 중에는 `FeverManager`가 매 프레임 `Tick` 뒤 `OnFeverChanged`를 내므로 UI는 이벤트만 받아 다시 그린다.
- **Alternatives**:
  - 피버 중에는 100%로 멈춤: 피버가 언제 끝나는지 알 수 없다.
  - 피버 중에는 게이지를 숨김: 프리팹에 있는 `Gauge`가 사라져 배치가 갑자기 바뀐다.
- **Consequences**: 한 게이지로 두 상태를 보여 주고, 계산은 Domain에 있어 UI는 그리기만 한다. 피버 중에는 이벤트가 매 프레임 나가므로 구독자는 가볍게 그려야 한다. 버림이라 피버 시작 직후 표시가 99%로 보일 수 있다.

### ADR-8. 피버 연출: `Fill` 스프라이트 교체, `Banner`는 켜고 끄기만

- **Context**: `Fill`은 `Main_FeverGaugeFill.png`를 쓰고, 함께 들어온 `FeverGaugeFill_Fever.png`는 프리팹에서 쓰이지 않는다. 정의서가 요구하는 연출은 배너가 뜨고 사라지는 것뿐이다.
- **Decision**: `UI_FeverGauge`에 `[SerializeField] private Sprite _normalFillSprite, _feverFillSprite`를 두고, `IsActive`이면 `Fill`에 `_feverFillSprite`, 아니면 `_normalFillSprite`를 넣는다. `Banner`는 `SetActive(IsActive)`만 한다.
- **Alternatives**:
  - 스프라이트 교체 + 배너 등장 Tween: 요청에 없는 연출이다.
  - 연출 없음: 준비된 스프라이트가 남고, 충전 중과 피버 중 게이지가 같은 모습이다.
- **Consequences**: 준비된 에셋으로 피버 상태가 게이지에 직접 드러난다. 두 스프라이트를 Inspector에서 연결해야 하므로 화면 연결 이슈의 Play 확인에 넣는다.

### ADR-9. 시간 기준: 게임 시간(`Time.deltaTime`)을 `Tick`으로 받음

- **Context**: 피버 시간이 무엇을 기준으로 줄어드는지 정해야 한다. 앱을 내렸다 돌아오는 경우와 기기 시계 변경이 있다. 출석은 `DateTime.Now`를 써서 시계 조작 규칙이 필요했다.
- **Decision**: `FeverManager.Update`가 `_fever.Tick(Time.deltaTime)`을 부른다. `Fever.Tick`은 피버가 아니거나 `deltaSeconds ≤ 0`이면 false를 돌려준다. 남은 시간 이상이 흐르면 그 프레임에 피버를 끝내고(`RemainingSeconds = 0`, `IsActive = false`) 남는 시간은 버린다.
- **Alternatives**:
  - 실제 시각(`DateTime.Now + 10초`): 저장하지 않는데 실제 시각을 기억할 이유가 없고, 시계 조작과 앱 복귀 처리가 따라온다.
  - `Time.unscaledDeltaTime`: 이 프로젝트에 `timeScale`을 바꾸는 곳이 없어 차이가 없고, 나중에 일시정지가 생기면 피버만 흐른다.
- **Consequences**: Domain이 시간을 몰라 EditMode에서 `Tick(9.9f)`, `Tick(0.5f)` 같은 경계값을 바로 넣는다. 앱을 내리면 피버도 멈춘다.

### ADR-10. 대미지 시점: 때린 순간의 상태로 정하고 그다음 충전

- **Context**: 49/50에서 들어온 클릭은 그 클릭으로 피버를 켠다. 이 클릭의 대미지와, 피버가 끝난 프레임에 들어온 타격의 대미지를 정해야 한다.
- **Decision**: `Capybara.Hit`은 ① `DamageMultiplier`를 곱해 대미지를 정하고 ② 골드를 더하고 ③ 수동 클릭이면 `Charge()`를 부른다. 50번째 클릭은 일반 대미지이고, 두 배는 그 뒤 입력부터다.
- **Alternatives**:
  - 50번째 클릭부터 두 배: 충전을 대미지 계산보다 앞에 둬야 해 같은 클릭 안에서 순서가 뒤바뀌고 테스트할 경계가 늘어난다.
- **Consequences**: "때린 순간의 상태"라는 규칙 하나로 피버 시작과 끝을 함께 설명한다. `Hit` 안 세 줄의 순서가 이 결정이므로, 순서를 바꾸면 이 ADR을 고친다.

## 4. Out of Scope

**인터뷰와 구조 비교에서 고르지 않은 것**
- 오리 자동 공격으로 게이지 채우기, 대미지량으로 게이지 채우기
- 수동 클릭만 두 배, 표시만 두 배
- 피버 중 다음 게이지 쌓기, 피버 중 클릭으로 시간 늘리기
- 기획 값을 Inspector 필드나 코드 상수로 두기
- 피버 저장(게이지만 저장, 남은 시간까지 저장)과 계정별 피버 진행
- 실제 시각(`DateTime.Now`)이나 `Time.unscaledDeltaTime`으로 피버 시간 계산
- 게이지를 채운 50번째 클릭부터 두 배
- 피버 중 게이지를 100%로 멈추거나 숨기기
- 값 객체 `FeverState` 구조(안 B), `IFeedback`으로 충전하는 구조(안 C)

**비슷한 기능에 흔히 붙지만 요청에 없는 것**
- `Banner` 등장 Tween, 피버 전용 사운드·BGM·카메라·화면 효과
- 피버 중 대미지 플로터 색이나 모양 바꾸기
- 피버 단계(1단계, 2단계)나 배율 중첩
- 젬·아이템·광고로 피버 즉시 켜기, 업그레이드로 피버 강화
- 피버 횟수·누적 시간 같은 통계 기록
- 일시정지 기능

**나중에 서버로 바꿀 때 할 일**
- 서버가 피버 판정이나 배율을 맡는 구조
- 피버 상태 동기화와 저장

**규칙상 하지 않는 것**
- 코드로 새 UI 만들기, `UI_FeverGauge` 외의 새 프리팹 만들기(제공 프리팹과 자식 이름만 쓴다)
- CLAUDE.md "만들지 않는 것"의 나머지 항목(동료, 상점·결제·광고, 룰렛·퀘스트, 랭킹 등)
- CLAUDE.md 범위 목록 수정(피버를 "만드는 것"으로 옮기는 일은 이 기획 문서 밖에서 사람이 한다)

## 5. 용어 정의

| 용어 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 피버 모드 | `Fever`, `FeverManager` | 게이지가 가득 차면 일정 시간 대미지가 배율만큼 커지는 상태. |
| 피버 게이지 | `UI_FeverGauge`, `Gauge` | 충전 중에는 쌓인 클릭 수, 피버 중에는 남은 시간을 보여 주는 게이지. |
| 충전 중 | `IsActive == false` | 피버가 아닌 상태. 수동 클릭이 게이지를 채운다. |
| 피버 중 | `IsActive == true` | 피버가 켜진 상태. 남은 시간이 줄어들고 대미지가 배율만큼 커진다. |
| 쌓인 클릭 수 | `ChargedClicks` | 충전 중에 쌓인 수동 클릭 수(0~49). 가득 차는 클릭 수에 닿으면 피버가 시작되고 0으로 돌아간다. |
| 충전 | `TryCharge()`, `FeverManager.Charge()` | 수동 클릭 한 번으로 게이지를 1칸 채우는 일. 피버 중에는 아무것도 하지 않는다. |
| 가득 차는 클릭 수 | `FeverSpecSO.ClicksToFill` | 피버까지 필요한 수동 클릭 수. 기획 값 50. |
| 피버 지속 시간 | `FeverSpecSO.DurationSeconds` | 피버가 켜져 있는 초. 기획 값 10. |
| 남은 시간 | `RemainingSeconds` | 피버 중 남은 초. `Tick(deltaSeconds)`로 줄어든다. |
| 대미지 배율 | `FeverSpecSO.DamageMultiplier`, `Fever.DamageMultiplier` | 피버 중 대미지에 곱하는 수. 기획 값 2. 충전 중에는 1이다. |
| 게이지 비율 | `GaugeRatio`, `GaugePercent` | `Fill`과 `Percent`에 쓰는 값. 충전 중 클릭 수 ÷ 50, 피버 중 남은 시간 ÷ 10초. 정수 %는 버림. |
| 수동 클릭 | `Clicker`, `ClickType.Manul` | 플레이어가 카피바라를 눌러 때린 타격. 게이지를 채운다. |
| 오리의 자동 공격 | `AutoClicker`, `ClickType.Auto` | 오리가 일정 간격으로 때린 타격. 게이지를 채우지 않지만 피버 중에는 두 배가 된다. |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` | 업그레이드로 정해지는 기본 대미지. 피버 배율은 `Capybara.Hit`에서 이 값에 곱한다. |
| 배너 | `Banner`, `Label` | 피버 중에 켜지는 「FEVER MODE」 표시. |
| 피버 기획 데이터 | `FeverSpecSO`, `FeverSpec.asset` | 클릭 수, 지속 시간, 배율을 담은 ScriptableObject 에셋. |
