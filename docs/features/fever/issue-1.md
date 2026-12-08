# 이슈 1. 수동 클릭으로 게이지 채우기와 피버 시작

- 이슈: `issues.md` 이슈 1
- 관련: US-1, US-2, US-6, US-7, ADR-1, ADR-2, ADR-4, ADR-5, ADR-6, ADR-7, ADR-8
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Fever/4. Domain/FeverSpecSO.cs` | ScriptableObject (기획 데이터) | 새로 |
| `Assets/01_Script/OutGame/Fever/4. Domain/Fever.cs` | class (엔티티) | 새로 |
| `Assets/01_Script/OutGame/Fever/3. Manager/FeverManager.cs` | SingletonBehaviour | 새로 |
| `Assets/01_Script/InGame/Capybara/Capybara.cs` | MonoBehaviour (`Hit`만) | 변경 |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | MonoBehaviour | 새로 |
| `Assets/07_Data/FeverSpec.asset` | 기획 에셋 — 테스트 통과 뒤 사람이 Editor에서 만듦 (50 / 10 / 2) | 새로 |
| `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` | 테스트 | 새로 |
| `Assets/01_Script/Tests/Editor/Fever/FeverSpecSOTests.cs` | 테스트 | 새로 |

저장하지 않으므로(ADR-6) `5. Repository`와 저장소 인터페이스가 없고, 여러 도메인을 함께 바꾸는 시나리오가 없어 `2. UseCase`도 없다(ADR-1).

### FeverSpecSO
피버의 가득 차는 클릭 수, 지속 시간, 대미지 배율 기획 값을 담는 에셋.

```csharp
[CreateAssetMenu(fileName = "FeverSpec", menuName = "Data/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private int _clicksToFill = 50;
    [SerializeField] private float _durationSeconds = 10f;
    [SerializeField] private double _damageMultiplier = 2;

    public int ClicksToFill { get; }          // => _clicksToFill
    public float DurationSeconds { get; }     // => _durationSeconds
    public double DamageMultiplier { get; }   // => _damageMultiplier
}
```

SO 자체는 검증하지 않는다(`UpgradeSpecTableSO`, `AttendanceRewardTableSO`와 같다). 검증은 `Fever` 생성자가 하고, `FeverManager.Awake`가 그 결과를 오류로 알린다(ADR-5).

### Fever
쌓인 클릭 수와 남은 피버 시간을 들고, 수동 클릭 충전으로 피버를 시작하며 게이지 비율을 계산하는 피버 엔티티.

```csharp
public class Fever
{
    private readonly int _clicksToFill;
    private readonly float _durationSeconds;
    private readonly double _damageMultiplier;   // 이슈 2의 DamageMultiplier가 쓴다

    public int ChargedClicks { get; private set; }
    public float RemainingSeconds { get; private set; }
    public bool IsActive { get; private set; }
    public float GaugeRatio { get; }     // 충전 중 ChargedClicks / clicksToFill, 피버 중 RemainingSeconds / durationSeconds
    public int GaugePercent { get; }     // GaugeRatio × 100 버림 (0 ~ 100)

    public Fever(int clicksToFill, float durationSeconds, double damageMultiplier);
    public bool TryCharge();
}
```

- 새로 만들면 `ChargedClicks = 0`, `RemainingSeconds = 0`, `IsActive = false`다. 저장하지 않으므로 상태를 받는 생성자 매개변수가 없다(ADR-6).
- `TryCharge()`: 피버 중이 아니면 `ChargedClicks`를 1 올리고 true. 올린 값이 `clicksToFill`에 닿으면 그 자리에서 피버를 시작한다(`IsActive = true`, `RemainingSeconds = durationSeconds`, `ChargedClicks = 0`) (ADR-2, ADR-4).
- `GaugePercent`는 버림한 정수 %다. 부동소수 오차로 정확한 값이 한 칸 내려가지 않아야 한다(예: 29/50은 58).

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | clicksToFill < 1 | `ArgumentOutOfRangeException`(clicksToFill) |
| 생성자 | durationSeconds ≤ 0 | `ArgumentOutOfRangeException`(durationSeconds) |
| 생성자 | damageMultiplier < 1 | `ArgumentOutOfRangeException`(damageMultiplier) |
| TryCharge | `IsActive`가 true (피버 중) | false, `ChargedClicks`·`RemainingSeconds`·`IsActive` 그대로 |

이슈 2에서: `Fever.DamageMultiplier`. 이슈 3에서: `Fever.Tick(float deltaSeconds)`(피버 끝).

### FeverManager
피버 기획 값으로 피버를 만들어 들고, 수동 클릭 충전을 받아 피버 상태가 바뀌면 알리는 피버 매니저.

```csharp
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _feverSpec;
    private Fever _fever;

    public bool IsActive { get; }       // => _fever.IsActive
    public float GaugeRatio { get; }    // => _fever.GaugeRatio
    public int GaugePercent { get; }    // => _fever.GaugePercent
    public event Action OnFeverChanged;

    protected override void Awake();    // base.Awake() → 중복이면 중단 → _feverSpec 검사 → new Fever(...)
    public void Charge();               // _fever.TryCharge()가 true면 OnFeverChanged
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Awake | `_feverSpec`이 연결되지 않음 | `InvalidOperationException`("FeverSpecSO가 연결되지 않았습니다." 같은 메시지) |
| Awake | 기획 값이 규칙을 어김(`Fever` 생성자의 `ArgumentOutOfRangeException`) | `InvalidOperationException`, 메시지에 어느 값이 왜 문제인지 |
| Charge | 피버 중이라 `TryCharge`가 false | 이벤트를 내지 않는다 |

로그인 이메일을 쓰지 않는다(ADR-1, ADR-6). 씬 배치는 GameScene `--- Manager ---` 아래, Inspector에서 `FeverSpec.asset`을 연결한다.

### Capybara (변경)
클릭을 하면 카피바라 맞고 싶다.

```csharp
public void Hit(double damage, Vector2 hitPosition, ClickType clickType);   // 골드를 더한 뒤 clickType == ClickType.Manul이면 FeverManager.Instance.Charge()
```

- 순서: ① `ClickInfo` 만들기 ② 골드 더하기 ③ 수동 클릭이면 `Charge()` ④ 연출 재생 (ADR-10의 순서. 배율 곱하기는 이슈 2에서 ①에 더한다).
- 오리(`ClickType.Auto`)는 충전하지 않는다(ADR-2).

### UI_FeverGauge
피버 매니저의 게이지 비율, 정수 %, 피버 여부를 `Fill`, `Percent`, `Fill` 스프라이트, `Banner`에 그리는 UI.

```csharp
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;                 // Gauge/Fill
    [SerializeField] private TextMeshProUGUI _percent;    // Gauge/Percent
    [SerializeField] private GameObject _banner;          // Banner
    [SerializeField] private Sprite _normalFillSprite;    // Main_FeverGaugeFill
    [SerializeField] private Sprite _feverFillSprite;     // FeverGaugeFill_Fever

    private void Start();       // OnFeverChanged 구독 → Refresh()
    private void OnDestroy();   // 구독 해제
    private void Refresh();     // fillAmount = GaugeRatio, "{GaugePercent}%", IsActive면 _feverFillSprite 아니면 _normalFillSprite, _banner.SetActive(IsActive)
}
```

### 정한 것
- `GaugeRatio`는 `Fill.fillAmount`(float)와 `durationSeconds`(float)에 맞춰 `float`, `GaugePercent`는 `int`로 둔다.
- `Fever`의 기획 값 세 개는 private 필드로만 두고 프로퍼티로 내보내지 않는다(이 이슈에서 읽는 곳이 없다).
- `FeverManager.Charge()`는 `void`다. 충전 성공 여부는 이벤트로만 알린다(`Capybara.Hit`이 결과를 쓰지 않는다).
- `Awake`의 "멈춘다"는 `AttendanceManager`와 같이 `InvalidOperationException`을 던져 Console에 오류를 남기는 것으로 한다.
- 피버가 끝나는 일은 이 이슈에 없다(이슈 3). 대미지 배율도 이 이슈에서는 쓰지 않는다(이슈 2).

## 테스트 시나리오

### 정상
- [x] [정상] Fever 생성자 — 기획 값 50·10·2로 새로 만들면 쌓인 클릭 수 0, 남은 시간 0, 피버 아님, 게이지 비율 0, 게이지 % 0이다
- [x] [정상] Fever.TryCharge — 새 피버(50·10·2)에서 한 번 충전하면 true를 돌려주고 쌓인 클릭 수가 1이다
- [x] [정상] Fever.GaugeRatio/GaugePercent — 쌓인 클릭 수가 25인 피버(50·10·2)이면 게이지 비율 0.5, 게이지 % 50이다
- [x] [정상] FeverSpecSO — 클릭 수 50, 지속 시간 10, 배율 2를 넣으면 세 프로퍼티가 50, 10, 2를 돌려준다
- [x] [정상] FeverSpecSO — 클릭 수 5, 지속 시간 3, 배율 1.5를 넣으면 세 프로퍼티가 5, 3, 1.5를 돌려준다

### 경계
- [x] [경계] Fever.TryCharge — 새 피버(50·10·2)에서 49번 충전하면 피버가 아니고 쌓인 클릭 수가 49다
- [x] [경계] Fever.TryCharge — 쌓인 클릭 수가 49인 피버(50·10·2)에서 한 번 더 충전하면 true를 돌려주고 피버가 시작되며 남은 시간 10, 쌓인 클릭 수 0, 게이지 비율 1이다
- [x] [경계] Fever.GaugePercent — 쌓인 클릭 수가 49인 피버(50·10·2)에서 한 번 더 충전해 피버가 막 시작되면 게이지 %가 100이다
- [x] [경계] Fever.GaugePercent — 쌓인 클릭 수가 1인 피버(50·10·2)이면 게이지 %가 2다
- [x] [경계] Fever.GaugePercent — 가득 차는 클릭 수 3인 피버에서 쌓인 클릭 수가 1이면 게이지 %가 33이다(버림)
- [x] [경계] Fever.GaugePercent — 쌓인 클릭 수가 29인 피버(50·10·2)이면 게이지 %가 58이다(부동소수 오차로 57이 되지 않는다)
- [x] [경계] Fever.TryCharge — 가득 차는 클릭 수 1인 피버에서 한 번 충전하면 true를 돌려주고 피버가 시작된다
- [x] [경계] Fever 생성자 — 배율이 정확히 1이면 예외 없이 만들어지고 피버가 아니다

### 예외
- [x] [예외] Fever.TryCharge — 피버 중인 피버(50·10·2)에서 충전하면 false를 돌려주고 쌓인 클릭 수 0, 남은 시간 10이 그대로다
- [x] [예외] Fever 생성자 — 클릭 수가 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Fever 생성자 — 클릭 수가 음수 1이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Fever 생성자 — 지속 시간이 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Fever 생성자 — 지속 시간이 음수 1이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Fever 생성자 — 배율이 0.99이면 ArgumentOutOfRangeException을 던진다

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 기획 값 50회·10초·×2로 새로 만든 피버, When 상태를 읽으면, Then 쌓인 클릭 수 0, 피버 아님, 게이지 비율 0, 게이지 % 0이다. | [정상] Fever 생성자 50·10·2 |
| Given 새 피버, When 49번 충전하면, Then 피버가 아니고 쌓인 클릭 수가 49다. | [경계] 49번 충전 |
| Given 쌓인 클릭 수가 49인 피버, When 한 번 더 충전하면, Then true를 돌려주고 피버가 시작되며 남은 시간이 10초, 쌓인 클릭 수가 0, 게이지 비율이 1이다. | [경계] 49에서 한 번 더 충전 |
| Given 피버 중인 피버, When 충전하면, Then false를 돌려주고 쌓인 클릭 수와 남은 시간이 그대로다. | [예외] 피버 중 충전 |
| Given 쌓인 클릭 수가 25인 피버, When 게이지를 읽으면, Then 게이지 비율 0.5, 게이지 % 50이다. | [정상] 쌓인 클릭 수 25 |
| Given 쌓인 클릭 수가 1인 피버, When 게이지 %를 읽으면, Then 2다(버림). | [경계] 쌓인 클릭 수 1 |
| Given 클릭 수 0, 지속 시간 0, 배율 1 미만 가운데 하나인 기획 값, When 피버를 만들면, Then `ArgumentOutOfRangeException`이 난다. | [예외] 클릭 수 0, [예외] 지속 시간 0, [예외] 배율 0.99 |
| Given 클릭 수 50, 지속 시간 10, 배율 2를 넣은 `FeverSpecSO`, When 세 프로퍼티를 읽으면, Then 넣은 값이 그대로 나온다. | [정상] FeverSpecSO 50·10·2 |
| 시그니처에서 | [정상] 첫 충전, [정상] FeverSpecSO 5·3·1.5(기본값과 다른 값), [경계] 피버 시작 직후 100%, [경계] 클릭 수 3에서 33%(버림), [경계] 29회 58%, [경계] 클릭 수 1, [경계] 배율 1, [예외] 클릭 수 음수 1, [예외] 지속 시간 음수 1 |

`FeverSpecSO`는 필드 기본값이 50·10·2라서 50·10·2를 넣는 시나리오만으로는 값이 실제로 들어갔는지 알 수 없다. 그래서 기본값과 다른 5·3·1.5 시나리오를 더했다. 테스트는 `ScriptableObject.CreateInstance`와 `JsonUtility.FromJsonOverwrite`로 값을 넣고 `.asset`을 읽지 않는다.

## Play로 확인
- [ ] Given GameScene에 로그인해 들어온 상태, When 화면을 보면, Then `Gauge/Fill`이 비어 있고 `Percent`가 "0%", `Banner`가 꺼져 있다.
- [ ] Given 게이지가 0%인 상태, When 카피바라를 25번 누르면, Then `Fill`이 절반 차고 `Percent`가 "50%"다.
- [ ] Given 오리가 자동 공격하는 상태, When 카피바라를 누르지 않고 기다리면, Then 게이지가 변하지 않는다.
- [ ] Given 49번 누른 상태, When 한 번 더 누르면, Then `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌며 `Percent`가 "100%"다.
- [ ] Given 피버가 시작된 상태, When 카피바라를 계속 누르면, Then 게이지가 변하지 않는다.
- [ ] Given `FeverSpec.asset`의 클릭 수를 Inspector에서 5로 바꾼 상태, When 5번 누르면, Then 피버가 시작된다.
- [ ] Given `FeverManager`에 `FeverSpec.asset`을 연결하지 않았거나 값이 규칙을 어기는 상태, When Play를 시작하면, Then Console에 무엇이 문제인지 적힌 오류가 난다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 99개 통과 |
| 시나리오 | OK | 19개(정상 5, 경계 8, 예외 6), 이미 동작 0 |
| Red | OK | 새 19개: 구현 없음 19 |
| Green | OK | 1번째 시도, 실패 19 → 0 |
| 검증 | OK | EditMode 충족 8 / Play 미확인 7 |
| Refactor | OK | 고칠 것 없음(0/0) |
| 커밋 | OK | 이 커밋 |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given GameScene에 로그인해 들어온 상태, When 화면을 보면, Then `Gauge/Fill`이 비어 있고 `Percent`가 "0%", `Banner`가 꺼져 있다.
  - [ ] Given 게이지가 0%인 상태, When 카피바라를 25번 누르면, Then `Fill`이 절반 차고 `Percent`가 "50%"다.
  - [ ] Given 오리가 자동 공격하는 상태, When 카피바라를 누르지 않고 기다리면, Then 게이지가 변하지 않는다.
  - [ ] Given 49번 누른 상태, When 한 번 더 누르면, Then `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌며 `Percent`가 "100%"다.
  - [ ] Given 피버가 시작된 상태, When 카피바라를 계속 누르면, Then 게이지가 변하지 않는다.
  - [ ] Given `FeverSpec.asset`의 클릭 수를 Inspector에서 5로 바꾼 상태, When 5번 누르면, Then 피버가 시작된다.
  - [ ] Given `FeverManager`에 `FeverSpec.asset`을 연결하지 않았거나 값이 규칙을 어기는 상태, When Play를 시작하면, Then Console에 무엇이 문제인지 적힌 오류가 난다.
- 화면 연결: 아직 `NotImplementedException`인 stub — `FeverManager.IsActive`, `GaugeRatio`, `GaugePercent`, `Awake`, `Charge`, `UI_FeverGauge.Start`, `OnDestroy`, `Refresh`. `Capybara.Hit`에서 수동 클릭이면 `FeverManager.Instance.Charge()`를 부르는 연결. `FeverManager`를 GameScene `--- Manager ---` 아래에 배치, `UI_FeverGauge`에 두 스프라이트 연결
- 기획 에셋 만들기: `Assets/07_Data/FeverSpec.asset`(50 / 10 / 2)
- 검증이 제안한 시나리오
  - [경계] Fever.TryCharge — 가득 차는 클릭 수 1인 피버가 피버 중일 때 충전하면 false를 돌려주고 쌓인 클릭 수 0, 남은 시간 10이 그대로다
  - [경계] Fever 생성자 — 가득 차는 클릭 수가 정확히 1이고 지속 시간이 0.01초이면 예외 없이 만들어진다
- Refactor가 알리기만 한 것
  - `Fever._damageMultiplier`는 아직 읽는 곳이 없다(이슈 2의 `DamageMultiplier`가 쓴다)
  - 퍼센트 환산의 100은 `UpgradeManager`와 같게 상수로 빼지 않았다
