# 이슈 1. 출석 창 열기와 7칸 보상 표시

- 이슈: `issues.md` 이슈 1
- 관련: US-1, US-10, ADR-5
- 상태: 시그니처 승인됨 / 시나리오 승인됨

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Attendance/4. Domain/AttendanceReward.cs` | [Serializable] class (기획 값 한 줄) | 새로 |
| `Assets/01_Script/OutGame/Attendance/4. Domain/AttendanceRewardTableSO.cs` | ScriptableObject | 새로 |
| `Assets/01_Script/OutGame/Attendance/3. Manager/AttendanceManager.cs` | SingletonBehaviour | 새로 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 새로 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | MonoBehaviour | 새로 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | MonoBehaviour (이슈 1은 클릭만, RedDot은 이슈 6) | 새로 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 기획 에셋 — 테스트 통과 뒤 사람이 Editor에서 만듦 | 새로 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTests.cs` | 테스트 | 새로 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableSOTests.cs` | 테스트 | 새로 |

### AttendanceReward
출석 칸 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.

```csharp
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [Min(0)]
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType { get; }   // => _currencyType
    public double Amount { get; }               // => _amount
    public Currency ToCurrency();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| ToCurrency | 금액 ≤ 0 | `ArgumentOutOfRangeException`(amount) |
| ToCurrency | 금액이 NaN·무한대, 또는 정의되지 않은 재화 종류 | `ArgumentOutOfRangeException` (`Currency` 생성자가 던짐) |

### AttendanceRewardTableSO
출석 7칸의 보상 기획 값 목록을 담는 테이블 에셋.

```csharp
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DaysPerCycle = 7;
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards { get; }   // => _rewards
}
```

SO 자체는 검증하지 않는다(`UpgradeSpecTableSO`와 같다). `DaysPerCycle`은 이슈 2의 `Attendance`가 그대로 쓴다.

### AttendanceManager
출석 보상 테이블을 들고 일차별 보상을 알려 주는 출석 매니저.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake();          // base.Awake() → 중복이면 중단 → ValidateRewardTable()
    public Currency GetReward(int day);        // day: 1 ~ DaysPerCycle
    private void ValidateRewardTable();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Awake(ValidateRewardTable) | 테이블 미연결 / 줄 수 ≠ 7 / 빈 줄 / 금액 ≤ 0인 줄 | `InvalidOperationException`, 메시지에 몇 일차 줄이 왜 문제인지 |
| GetReward | day < 1 또는 day > 7 | `ArgumentOutOfRangeException`(day) |

### UI_AttendancePopup
출석 창을 열고 닫으며 7칸에 보상을 그리는 UI.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    [FormerlySerializedAs("_window")]
    [SerializeField] private GameObject _popupRoot;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;   // Slot1 ~ Slot7 순서
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private void Start();       // 닫기 버튼 구독, 처음에는 닫힌 상태
    private void OnDestroy();   // 닫기 버튼 구독 해제
    public void Open();         // 칸을 다시 그리고 _popupRoot를 켠다
    public void Close();
    private Sprite GetIcon(CurrencyType type);
    private static string GetCurrencyName(CurrencyType type);   // 재화 표시(아이콘·이름)는 팝업 한 곳에서 정한다
}
```

`_popupRoot`에는 팝업 루트(`UI_AttendancePopup`)를 연결한다(리팩터링에서 `_window`에서 이름을 바꿨고, `FormerlySerializedAs`로 씬 연결은 그대로다). 루트에 반투명 배경 Image가 있어 `Window`만 끄면 배경이 남기 때문이다. `Start`는 루트를 끄기 전에 실행되므로 이슈 5의 자동 열기 판단에 문제가 없다(Play 확인 중 변경).

### UI_AttendanceSlot
출석 칸 하나에 일차, 재화 아이콘, 금액을 그리는 UI.

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;

    public void SetReward(int day, Currency reward, Sprite icon, string currencyName);   // _dayText = "{day}일차\n+{금액} {currencyName}"
}
```

프리팹의 `Day` 텍스트는 Overflow가 Linked로 `Amount`와 묶여 있어, 둘째 줄(금액)이 `Amount` 자리에 보인다. 그래서 `Amount`는 코드에서 직접 쓰지 않는다(Play 확인 중 변경).

### UI_AttendanceButton
HUD 출석 버튼을 누르면 출석 창을 연다.

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start();       // _button.onClick → _popup.Open
    private void OnDestroy();
}
```

### 정한 것
- 금액 검증은 `AttendanceReward.ToCurrency()`에서 한다(`[Serializable]`이라 생성자로 막을 수 없다).
- ~~`Day` 텍스트에는 `"N일차"`만 넣고, 금액은 `Amount`에 넣는다.~~ → 프리팹 방식을 따라 `Day`에 `"N일차\n+금액 재화 이름"` 두 줄을 넣는다(Play 확인 중 변경, 사람이 결정).
- 루비 보상은 검증에서 막지 않는다. 아이콘은 골드·젬만 둔다.
- 씬 배치(`AttendanceManager`를 `--- Manager ---` 아래)와 Inspector 연결은 Editor에서 한다.

## 테스트 시나리오

### 정상
- [x] [정상] AttendanceReward.ToCurrency — 젬 10인 보상이면 젬 10인 재화를 돌려준다
- [x] [정상] AttendanceReward.ToCurrency — 골드 1000인 보상이면 골드 1000인 재화를 돌려준다
- [x] [정상] AttendanceRewardTableSO.Rewards — 보상 7줄을 넣으면 넣은 순서대로 7줄을 돌려준다

### 경계
- [x] [경계] AttendanceReward.ToCurrency — 금액이 1인 보상이면 금액 1인 재화를 돌려준다
- [x] [경계] AttendanceReward.ToCurrency — 금액이 0.5인 보상이면 금액 0.5인 재화를 돌려준다
- [x] [경계] AttendanceRewardTableSO.Rewards — 아무 줄도 넣지 않으면 빈 목록을 돌려준다

### 예외
- [x] [예외] AttendanceReward.ToCurrency — 금액이 0인 보상이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 음수 10인 보상이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 재화 종류가 Count인 보상이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 무한대인 보상이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 NaN인 보상이면 ArgumentOutOfRangeException을 던진다

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 재화 종류와 0보다 큰 금액으로 만든 보상, When 그 보상의 재화를 읽으면, Then 같은 종류와 금액의 `Currency`가 나온다. | [정상] 젬 10, [정상] 골드 1000, [경계] 금액 1 |
| Given 금액이 0 이하인 보상 값, When 보상을 만들면, Then 예외가 난다. | [예외] 금액 0, [예외] 금액 음수 10 (보상을 만들 때가 아니라 재화를 읽을 때 예외 — 「정한 것」 참고) |
| 시그니처에서 | [정상] 보상 7줄 순서, [경계] 빈 목록, [예외] 재화 종류 Count, [경계] 금액 0.5, [예외] 금액 무한대, [예외] 금액 NaN (ac-verifier 제안으로 추가) |

## Play로 확인
- [x] Given GameScene에 로그인해 들어온 상태, When HUD `AttendanceButton`을 누르면, Then `UI_AttendancePopup`이 열린다.
- [x] Given 출석 창이 열린 상태, When 칸을 보면, Then 1~7일차에 차례로 젬 10, 젬 20, 골드 1,000, 젬 50, 젬 100, 젬 500, 젬 1,000이 재화 아이콘과 함께 보인다.
- [x] Given 출석 창이 열린 상태, When `CloseButton`을 누르면, Then 창이 닫힌다.
- [x] Given 보상 테이블의 금액을 Inspector에서 바꾼 상태, When 창을 열면, Then 바뀐 금액이 보인다.
- [x] Given 보상 테이블이 7줄이 아니거나 빈 줄 또는 0 이하 금액이 있는 상태, When Play를 시작하면, Then Console에 무엇이 문제인지 적힌 오류가 난다.

### 확인 기록 (2026-12-08, Unity Editor Play, 테스트 계정)
- 버튼과 닫기는 EventSystem의 클릭 이벤트로 눌렀다. 도구의 가짜 마우스 입력(`simulate_pointer`)은 UI 모듈에 닿지 않아 쓰지 않았다.
- 1,000은 프로젝트의 큰 숫자 표기(`NumberExtension`)로 `+1.00K 골드`, `+1.00K 젬`으로 보인다(HUD와 같은 규칙).
- 1일차 체크, 2일차 강조는 프리팹의 기본 모습이다. 칸 상태 표시는 이슈 2에서 다룬다.
- 금액 변경은 Play 중 에셋 1일차 금액을 77로 바꿔 `+77 젬`이 보이는 것을 확인하고 10으로 되돌렸다.
- 테이블 오류: 테이블을 연결하지 않고 Play를 시작했을 때 Console에 `AttendanceRewardTableSO가 연결되지 않았습니다.`가 났다. 줄 수와 금액 오류는 Play 중 메모리 테이블(6줄, 2일차 금액 0)로 같은 검사를 돌려 `줄 수가 7줄이 아닙니다(지금 6줄) / 2일차: 출석 보상 금액은 0보다 커야 합니다.`를 확인했다.

### 리팩터링 뒤 확인 (2026-12-08, `/tdd-refactor 1`)
- `_window` → `_popupRoot`, 재화 이름을 `UI_AttendanceSlot`에서 `UI_AttendancePopup`으로 옮김, `AttendanceManager` 주석을 실제 동작(오류를 남김)에 맞춤. EditMode 40/40 통과.
- Play에서 버튼으로 열기, 7칸(`+10 젬` … `+1.00K 젬`, 3일차만 골드 아이콘), 닫기가 리팩터링 전과 같음을 확인했다.

### 추가 확인 기록 (2026-12-08, ac-verifier 제안)
- 시나리오 3개(금액 0.5, 무한대, NaN)를 더했다. 기존 구현(`AttendanceReward.ToCurrency`의 `!(_amount > 0)`, `Currency` 생성자의 NaN·무한대 검사)이 이미 처리해 테스트가 처음부터 통과했다. Red는 거치지 않았고 Green에서 고친 코드는 없다. EditMode 40/40 통과.
- 실제 `AttendanceRewardTable.asset`을 바꾼 채 Play를 시작해 로그인 → GameScene으로 들어가 Console을 확인했다. 확인 뒤 에셋은 백업으로 되돌렸다(git 차이 없음).
  - 6줄 + 2일차 금액 0: `출석 보상 테이블이 잘못됐습니다. 줄 수가 7줄이 아닙니다(지금 6줄) / 2일차: 출석 보상 금액은 0보다 커야 합니다.`
  - 7줄 중 5일차를 빈 줄(골드, 금액 0)로: `출석 보상 테이블이 잘못됐습니다. 5일차: 출석 보상 금액은 0보다 커야 합니다.`
- `[Serializable]` 목록은 Inspector에서 null 줄을 만들 수 없어, Inspector의 「빈 줄」은 기본값(골드, 0) 줄로 나타난다. 코드의 null 검사는 그대로 둔다.
