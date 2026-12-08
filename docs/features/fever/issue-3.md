# 이슈 3. 피버 시간 흐름과 끝

- 이슈: `issues.md` 이슈 3
- 관련: US-4, US-5, US-6, ADR-4, ADR-7, ADR-9
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 모드에서 스스로 승인)

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |
| `Assets/01_Script/OutGame/Fever/4. Domain/Fever.cs` | class (엔티티, `Tick`만) | 변경 |
| `Assets/01_Script/OutGame/Fever/3. Manager/FeverManager.cs` | SingletonBehaviour (`Update`만) | 변경 |
| `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` | 테스트 | 변경 |

새 기획 에셋은 없다. 지속 시간 기획 값은 이슈 1의 `FeverSpecSO.DurationSeconds`와 `Assets/07_Data/FeverSpec.asset`(10)을 그대로 쓴다. `UI_FeverGauge`는 바꾸지 않는다(이슈 1에서 정한 `Refresh`가 `OnFeverChanged`를 받아 다시 그린다).

### Fever (변경)
쌓인 클릭 수와 남은 피버 시간을 들고, 수동 클릭 충전으로 피버를 시작하며 게이지 비율을 계산하는 피버 엔티티.

```csharp
public class Fever
{
    // 이슈 1·2에서 정한 멤버는 그대로 둔다
    public bool Tick(float deltaSeconds);
}
```

- 피버 중이고 `deltaSeconds > 0`이면 `RemainingSeconds`를 `deltaSeconds`만큼 줄이고 true를 돌려준다.
- `deltaSeconds`가 `RemainingSeconds` 이상이면 그 호출에서 피버를 끝낸다(`RemainingSeconds = 0`, `IsActive = false`). 남는 시간은 버린다. `ChargedClicks`는 피버 시작 때 0이 되었으므로 그대로 0이다(ADR-4, ADR-9).
- 피버가 끝나면 `GaugeRatio`·`GaugePercent`는 충전 중 계산(0)으로, `DamageMultiplier`는 1로 돌아온다(이슈 1·2의 계산 값을 그대로 쓴다).

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Tick | `IsActive`가 false (충전 중, 새 피버, 끝난 피버) | false, `ChargedClicks`·`RemainingSeconds`·`IsActive` 그대로 |
| Tick | `deltaSeconds ≤ 0` (0, 음수) | false, 상태 그대로 |

### FeverManager (변경)
피버 기획 값으로 피버를 만들어 들고, 수동 클릭 충전을 받아 피버 상태가 바뀌면 알리는 피버 매니저.

```csharp
public class FeverManager : SingletonBehaviour<FeverManager>
{
    private void Update();   // _fever.Tick(Time.deltaTime)이 true면 OnFeverChanged
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| Update | `Tick`이 false (충전 중, 0초 프레임) | 이벤트를 내지 않는다 |

### 정한 것
- `Fever.Tick(float deltaSeconds)` 이름·매개변수·`bool` 반환은 prd.md ADR-1·ADR-9를 그대로 따른다. 피버를 끝낸 호출도 상태가 바뀌었으므로 true다.
- `FeverManager.Update`는 MonoBehaviour라 EditMode 시나리오로 만들지 않고 「Play로 확인」으로 남긴다.
- `RemainingSeconds`가 `float`라 `10f - 9.9f`는 정확히 0.1이 아니다. 「약 0.1초」 시나리오는 허용 오차 0.001로 비교한다.

## 테스트 시나리오

### 정상
- [x] [정상] Fever.Tick — 막 시작된 피버(50·10·2, 남은 10초)에서 Tick(9.9f)이면 true를 돌려주고 아직 피버이며 남은 시간이 약 0.1초(오차 0.001)다
- [x] [정상] Fever.Tick — 막 시작된 피버(50·10·2)에서 Tick(1f)이면 남은 시간 9, 게이지 비율 0.9, 게이지 % 90이다
- [x] [정상] Fever.TryCharge — Tick(10f)으로 피버가 끝난 피버(50·10·2)에서 한 번 충전하면 true를 돌려주고 쌓인 클릭 수 1, 게이지 비율 0.02다

### 경계
- [x] [경계] Fever.Tick — 막 시작된 피버(50·10·2)에서 Tick(10f)이면 true를 돌려주고 피버가 끝나며 남은 시간 0, 게이지 비율 0, 배율 1이다
- [x] [경계] Fever.Tick — Tick(9.95f)으로 남은 시간이 0.05초인 피버(50·10·2)에서 Tick(0.5f)이면 피버가 끝나고 남은 시간이 0이다(음수가 아니다)
- [x] [경계] Fever.GaugePercent — Tick(0.01f)으로 남은 시간이 9.99초인 피버(50·10·2)이면 게이지 %가 99다(버림)
- [x] [경계] Fever.Tick — Tick(10f)으로 피버가 끝난 피버(50·10·2)에서 다시 Tick(1f)이면 false를 돌려주고 피버가 아니며 남은 시간 0 그대로다
- [x] [경계] Fever.TryCharge — Tick(10f)으로 피버가 끝난 피버(50·10·2)에서 50번 충전하면 다시 피버가 시작되고 남은 시간이 10이다

### 예외
- [x] [예외] Fever.Tick — 쌓인 클릭 수가 10인 충전 중 피버(50·10·2)에서 Tick(1f)이면 false를 돌려주고 쌓인 클릭 수가 10 그대로다
- [x] [예외] Fever.Tick — 막 시작된 피버(50·10·2)에서 Tick(0f)이면 false를 돌려주고 남은 시간이 10 그대로다
- [x] [예외] Fever.Tick — 막 시작된 피버(50·10·2)에서 Tick(-1f)이면 false를 돌려주고 남은 시간이 10 그대로다

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 피버가 막 시작된 피버(남은 10초), When `Tick(9.9f)`을 하면, Then true를 돌려주고 아직 피버이며 남은 시간이 약 0.1초다. | [정상] Tick(9.9f) |
| Given 피버가 막 시작된 피버, When `Tick(10f)`을 하면, Then 피버가 끝나고 남은 시간 0, 게이지 비율 0, 배율 1이다. | [경계] Tick(10f) |
| Given 남은 시간이 0.05초인 피버, When `Tick(0.5f)`을 하면, Then 피버가 끝나고 남은 시간이 0이다(음수가 아니다). | [경계] 남은 0.05초에서 Tick(0.5f) |
| Given 쌓인 클릭 수가 10인 충전 중 피버, When `Tick(1f)`을 하면, Then false를 돌려주고 쌓인 클릭 수가 10 그대로다. | [예외] 충전 중 Tick(1f) |
| Given 피버 중인 피버, When `Tick(0f)` 또는 `Tick(-1f)`을 하면, Then false를 돌려주고 남은 시간이 그대로다. | [예외] Tick(0f), [예외] Tick(-1f) |
| Given 피버가 끝난 피버, When 한 번 충전하면, Then 쌓인 클릭 수가 1이고 게이지 비율이 0.02다. | [정상] 끝난 뒤 한 번 충전 |
| Given 남은 시간이 9.99초인 피버, When 게이지 %를 읽으면, Then 99다(버림). | [경계] 남은 9.99초 게이지 % 99 |
| 시그니처에서 | [정상] Tick(1f) 뒤 남은 9·게이지 0.9·90%, [경계] 끝난 피버에서 다시 Tick, [경계] 끝난 뒤 50번 충전해 다시 피버 |

모든 시나리오가 `Tick`으로 상태를 만들거나 `Tick`을 부르므로, 지금 코드(`Tick` 없음)로 이미 동작하는 시나리오는 없다.

## Play로 확인
- [ ] Given 피버가 시작된 상태, When 아무것도 누르지 않고 기다리면, Then `Fill`과 `Percent`가 10초에 걸쳐 100%에서 0%로 줄어든다.
- [ ] Given 피버 중인 상태, When 10초가 지나면, Then `Banner`가 꺼지고 `Fill` 스프라이트가 `Main_FeverGaugeFill`로 돌아오며 `Percent`가 "0%"다.
- [ ] Given 피버가 끝난 상태, When 카피바라를 한 번 누르면, Then 게이지가 다시 차기 시작하고("2%") 대미지는 일반 값이다.
- [ ] Given 피버 중인 상태, When 카피바라를 계속 누르면, Then 피버가 10초보다 길어지지 않는다.
- [ ] Given `FeverSpec.asset`의 지속 시간을 Inspector에서 3으로 바꾼 상태, When 피버가 시작되면, Then 3초 뒤에 끝난다.

## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 126개 통과 |
| 시나리오 | OK | 11개(정상 3, 경계 5, 예외 3), 이미 동작 0 |
| Red | OK | 새 11개: 구현 없음 11 |
| Green | OK | 1번째 시도, 실패 11 → 0 |
| 검증 | OK | EditMode 충족 7 / Play 미확인 5 |
| Refactor | OK | 고칠 것 없음(0/0) |
| 커밋 | OK | 이 커밋 |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given 피버가 시작된 상태, When 아무것도 누르지 않고 기다리면, Then `Fill`과 `Percent`가 10초에 걸쳐 100%에서 0%로 줄어든다.
  - [ ] Given 피버 중인 상태, When 10초가 지나면, Then `Banner`가 꺼지고 `Fill` 스프라이트가 `Main_FeverGaugeFill`로 돌아오며 `Percent`가 "0%"다.
  - [ ] Given 피버가 끝난 상태, When 카피바라를 한 번 누르면, Then 게이지가 다시 차기 시작하고("2%") 대미지는 일반 값이다.
  - [ ] Given 피버 중인 상태, When 카피바라를 계속 누르면, Then 피버가 10초보다 길어지지 않는다.
  - [ ] Given `FeverSpec.asset`의 지속 시간을 Inspector에서 3으로 바꾼 상태, When 피버가 시작되면, Then 3초 뒤에 끝난다.
- 화면 연결: 아직 `NotImplementedException`인 stub — `FeverManager.Update`, `Awake`, `Charge`, `IsActive`, `GaugeRatio`, `GaugePercent`, `DamageMultiplier`. `FeverManager`를 씬에 놓기 전에 구현해야 한다(지금 놓으면 `Update`가 매 프레임 예외를 낸다)
- 기획 에셋 만들기: 없음(이슈 1의 `FeverSpec.asset`을 쓴다)
- 검증이 제안한 시나리오
  - [경계] Fever.Tick — 막 시작된 피버에서 `Tick(float.NaN)`이면 false를 돌려주고 남은 시간이 10 그대로다(지금은 남은 시간이 NaN이 될 수 있다)
  - [경계] Fever.Tick — 막 시작된 피버에서 `Tick(10.0001f)`이면 피버가 끝나고 남은 시간 0이다
  - [경계] Fever.GaugePercent — 막 시작된 피버에서 `Tick(9.99f)`이면 게이지 %가 0이고 피버는 아직 중이다
- Refactor가 알리기만 한 것: 없음(`Fever.Tick`은 다섯 가지 점검에서 고칠 것이 없었다)
