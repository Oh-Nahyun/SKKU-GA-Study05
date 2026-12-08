# 이슈 2. 피버 중 두 배 대미지

- 이슈: `issues.md` 이슈 2
- 관련: US-3, ADR-3, ADR-10
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Fever/4. Domain/Fever.cs` | class (엔티티, `DamageMultiplier`만) | 변경 |
| `Assets/01_Script/OutGame/Fever/3. Manager/FeverManager.cs` | SingletonBehaviour (`DamageMultiplier`만) | 변경 |
| `Assets/01_Script/InGame/Capybara/Capybara.cs` | MonoBehaviour (`Hit`만) | 변경 |
| `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` | 테스트 | 변경 |

새 기획 에셋은 없다. 배율 기획 값은 이슈 1의 `FeverSpecSO.DamageMultiplier`와 `Assets/07_Data/FeverSpec.asset`(2)을 그대로 쓴다.

### Fever (변경)
쌓인 클릭 수와 남은 피버 시간을 들고, 수동 클릭 충전으로 피버를 시작하며 게이지 비율을 계산하는 피버 엔티티.

```csharp
public class Fever
{
    // 이슈 1에서 정한 멤버는 그대로 둔다
    public double DamageMultiplier { get; }   // IsActive면 _damageMultiplier, 아니면 1
}
```

- 계산 값이라 상태를 바꾸지 않는다. 충전 중(쌓인 클릭 수 49 포함)에는 1이고, `TryCharge()`가 피버를 시작한 뒤부터 기획 배율이다(ADR-10).
- 반환 타입은 생성자 매개변수 `damageMultiplier`와 `Capybara.Hit`의 `double damage`에 맞춰 `double`이다.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| DamageMultiplier | 없음(읽기 전용 계산 값) | 피버 중이 아니면 1 |

### FeverManager (변경)
피버 기획 값으로 피버를 만들어 들고, 수동 클릭 충전을 받아 피버 상태가 바뀌면 알리는 피버 매니저.

```csharp
public class FeverManager : SingletonBehaviour<FeverManager>
{
    public double DamageMultiplier { get; }   // => _fever.DamageMultiplier
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| DamageMultiplier | 없음(Awake에서 `_fever`가 만들어진 뒤 읽는다) | `_fever.DamageMultiplier` |

### Capybara (변경)
클릭을 하면 카피바라 맞고 싶다.

```csharp
public void Hit(double damage, Vector2 hitPosition, ClickType clickType);   // damage × FeverManager.Instance.DamageMultiplier로 ClickInfo를 만든다
```

- 순서: ① `damage × FeverManager.Instance.DamageMultiplier`로 `ClickInfo` 만들기 ② 골드 더하기(`clickInfo.Damage`) ③ `ClickType.Manul`이면 `FeverManager.Instance.Charge()` ④ 연출 재생 (ADR-10).
- `clickType`과 상관없이 곱한다. 수동 클릭과 오리 모두 두 배다(ADR-3).
- `UpgradeManager.ClickPower`·`AutoPower`는 바꾸지 않는다(ADR-3).

### 정한 것
- `Fever.DamageMultiplier`, `FeverManager.DamageMultiplier` 이름과 `double` 타입은 prd.md ADR-1·용어 정의를 그대로 따른다.
- `Capybara.Hit`은 MonoBehaviour라 EditMode 시나리오로 만들지 않고 「Play로 확인」으로 남긴다.
- 피버가 끝난 뒤 배율이 1로 돌아오는 것은 `Tick`이 필요하므로 이슈 3에서 확인한다.

## 테스트 시나리오

### 정상
- [x] [정상] Fever.DamageMultiplier — 기획 값 50·10·2로 새로 만든 피버이면 1이다
- [x] [정상] Fever.DamageMultiplier — 배율 2로 만든 피버(50·10·2)를 50번 충전해 피버 중이면 2다
- [x] [정상] Fever.DamageMultiplier — 배율 3으로 만든 피버(50·10·3)를 50번 충전해 피버 중이면 3이다

### 경계
- [x] [경계] Fever.DamageMultiplier — 쌓인 클릭 수가 49인 피버(50·10·2)이면 1이다(50번째 클릭은 일반 대미지)
- [x] [경계] Fever.DamageMultiplier — 배율이 정확히 1인 피버(50·10·1)를 50번 충전해 피버 중이면 1이다
- [x] [경계] Fever.DamageMultiplier — 배율 1.5로 만든 피버(50·10·1.5)를 50번 충전해 피버 중이면 1.5다
- [x] [경계] Fever.DamageMultiplier — 가득 차는 클릭 수 1인 피버(1·10·2)를 한 번 충전하면 2다

### 예외
- [x] [예외] Fever.DamageMultiplier — 피버 중인 피버(50·10·2)에서 충전해 TryCharge가 false이면 배율이 2 그대로다

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 새로 만든 피버, When 배율을 읽으면, Then 1이다. | [정상] 새 피버 배율 1 |
| Given 쌓인 클릭 수가 49인 피버, When 배율을 읽으면, Then 1이다(50번째 클릭은 일반 대미지). | [경계] 쌓인 클릭 수 49 배율 1 |
| Given 배율 ×2로 만든 피버가 피버 중인 상태, When 배율을 읽으면, Then 2다. | [정상] 배율 2 피버 중 |
| Given 배율 ×3으로 만든 피버가 피버 중인 상태, When 배율을 읽으면, Then 3이다. | [정상] 배율 3 피버 중 |
| 시그니처에서 | [경계] 배율 정확히 1, [경계] 배율 1.5(정수가 아닌 값), [경계] 클릭 수 1에서 바로 피버, [예외] 피버 중 충전 실패 뒤 배율 유지 |

## Play로 확인
- [ ] Given 충전 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 10 늘고 대미지 플로터가 10이다.
- [ ] Given 49번 누른 상태, When 50번째로 누르면, Then 그 클릭의 골드와 대미지 플로터는 일반 값(10)이다.
- [ ] Given 피버 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 20 늘고 대미지 플로터가 20이다.
- [ ] Given 피버 중인 상태, When 오리가 공격하면, Then 그 공격의 골드와 대미지 플로터가 자동 파워의 두 배다.
- [ ] Given 피버 중인 상태, When 클릭 파워 업그레이드를 사고 누르면, Then 오른 파워의 두 배가 들어간다.
- [ ] Given 피버 중인 상태, When 업그레이드 항목을 보면, Then 표시된 클릭 파워·자동 파워는 두 배가 아닌 원래 값이다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 118개 통과 |
| 시나리오 | OK | 8개(정상 3, 경계 4, 예외 1), 이미 동작 0 |
| Red | OK | 새 8개: 구현 없음 8 |
| Green | OK | 1번째 시도, 실패 8 → 0 |
| 검증 | OK | EditMode 충족 4 / Play 미확인 6 |
| Refactor | OK | 고칠 것 없음(0/0) |
| 커밋 | OK | 이 커밋 |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given 충전 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 10 늘고 대미지 플로터가 10이다.
  - [ ] Given 49번 누른 상태, When 50번째로 누르면, Then 그 클릭의 골드와 대미지 플로터는 일반 값(10)이다.
  - [ ] Given 피버 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 20 늘고 대미지 플로터가 20이다.
  - [ ] Given 피버 중인 상태, When 오리가 공격하면, Then 그 공격의 골드와 대미지 플로터가 자동 파워의 두 배다.
  - [ ] Given 피버 중인 상태, When 클릭 파워 업그레이드를 사고 누르면, Then 오른 파워의 두 배가 들어간다.
  - [ ] Given 피버 중인 상태, When 업그레이드 항목을 보면, Then 표시된 클릭 파워·자동 파워는 두 배가 아닌 원래 값이다.
- 화면 연결: 아직 `NotImplementedException`인 stub — `FeverManager.DamageMultiplier`, `IsActive`, `GaugeRatio`, `GaugePercent`, `Awake`, `Charge`. `Capybara.Hit`을 ① 배율 곱하기 ② 골드 더하기 ③ 수동 클릭이면 `Charge()` ④ 연출 순서로 바꾸기
- 기획 에셋 만들기: 없음(이슈 1의 `FeverSpec.asset`을 쓴다)
- 검증이 제안한 시나리오: 없음
- Refactor가 알리기만 한 것
  - `Fever.DamageMultiplier`의 1은 일반 대미지 배율이라 상수로 빼지 않았다
