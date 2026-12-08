# 피버 모드 이슈 분해

`prd.md`(ADR-1 엔티티 + `Capybara.Hit`에서 처리)를 기준으로 수직 슬라이스로 나눈다.

- 이슈 하나를 끝내면 화면에서 보여 줄 수 있는 동작이 하나 생긴다.
- 앞 이슈의 결과를 다음 이슈가 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then으로 적었다. **EditMode 테스트**는 `Assets/01_Script/Tests/Editor/Fever/`에서 자동으로 확인하고, **Play로 확인**은 Unity Editor에서 GameScene을 플레이해 눈으로 확인한다.
- 피버는 저장하지 않으므로(ADR-6) 저장 이슈가 없다.

| # | 제목 | 화면에서 보여 줄 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 수동 클릭으로 게이지 채우기와 피버 시작 | 누를 때마다 게이지가 차고, 50번째에 `Banner`가 켜진다 | — |
| 2 | 피버 중 두 배 대미지 | 피버 중에는 골드와 대미지 플로터가 두 배다 | 1 |
| 3 | 피버 시간 흐름과 끝 | 피버 중 게이지가 10초에 걸쳐 줄고, 끝나면 `Banner`가 꺼진다 | 1 |

---

## 이슈 1. 수동 클릭으로 게이지 채우기와 피버 시작

### 설명
카피바라를 직접 누를 때마다 피버 게이지가 1칸 찬다. 오리 공격으로는 차지 않는다. 50번째 클릭에서 피버가 시작되어 `Banner`가 켜지고 `Fill` 스프라이트가 바뀐다. 이 이슈에서는 대미지가 아직 두 배가 아니고(이슈 2), 피버가 끝나지 않는다(이슈 3).

- 선행 조건: `UI_FeverGauge` 프리팹이 GameScene HUD 아래에 놓여 있다(이미 놓여 있음). `Main_FeverGaugeFill`, `FeverGaugeFill_Fever` 스프라이트가 있다.
- `OutGame/Fever/4. Domain/FeverSpecSO` 추가: `ClicksToFill`, `DurationSeconds`, `DamageMultiplier` 기획 값(`[SerializeField] private` 필드와 읽기 전용 프로퍼티, `[CreateAssetMenu]`)
- `OutGame/Fever/4. Domain/Fever` 엔티티 추가: 생성자 `Fever(int clicksToFill, float durationSeconds, double damageMultiplier)`에서 기획 값 검증, `ChargedClicks`, `RemainingSeconds`, `IsActive`, `GaugeRatio`, `GaugePercent`, `TryCharge()`
- `Assets/07_Data/FeverSpec.asset`: 테스트 통과 뒤 사람이 Unity Editor에서 만든다. 값은 50 / 10 / 2
- `OutGame/Fever/3. Manager/FeverManager` 추가(`SingletonBehaviour<FeverManager>`): `[SerializeField] FeverSpecSO`를 받아 Awake에서 `Fever`를 만들고, 에셋이 없거나 값이 잘못되면 무엇이 문제인지 적어 멈춘다. `IsActive`, `GaugeRatio`, `GaugePercent`, `Charge()`, `event Action OnFeverChanged`. GameScene `--- Manager ---` 아래에 배치
- `InGame/Capybara/Capybara.Hit`: 골드를 더한 뒤 `ClickType.Manul`이면 `FeverManager.Instance.Charge()`를 부른다
- `UI/Fever/UI_FeverGauge` 추가: `OnFeverChanged`를 Start에서 구독, OnDestroy에서 해제. `Fill.fillAmount`, `Percent`("{n}%"), `Fill` 스프라이트(`_normalFillSprite`, `_feverFillSprite`), `Banner.SetActive(IsActive)`
- 관련: US-1, US-2, US-6, US-7, ADR-1, ADR-2, ADR-4, ADR-5, ADR-6, ADR-7, ADR-8

### 완료 조건

**EditMode 테스트**
- Given 기획 값 50회·10초·×2로 새로 만든 피버, When 상태를 읽으면, Then 쌓인 클릭 수 0, 피버 아님, 게이지 비율 0, 게이지 % 0이다.
- Given 새 피버, When 49번 충전하면, Then 피버가 아니고 쌓인 클릭 수가 49다.
- Given 쌓인 클릭 수가 49인 피버, When 한 번 더 충전하면, Then true를 돌려주고 피버가 시작되며 남은 시간이 10초, 쌓인 클릭 수가 0, 게이지 비율이 1이다.
- Given 피버 중인 피버, When 충전하면, Then false를 돌려주고 쌓인 클릭 수와 남은 시간이 그대로다.
- Given 쌓인 클릭 수가 25인 피버, When 게이지를 읽으면, Then 게이지 비율 0.5, 게이지 % 50이다.
- Given 쌓인 클릭 수가 1인 피버, When 게이지 %를 읽으면, Then 2다(버림).
- Given 클릭 수 0, 지속 시간 0, 배율 1 미만 가운데 하나인 기획 값, When 피버를 만들면, Then `ArgumentOutOfRangeException`이 난다.
- Given 클릭 수 50, 지속 시간 10, 배율 2를 넣은 `FeverSpecSO`, When 세 프로퍼티를 읽으면, Then 넣은 값이 그대로 나온다.

**Play로 확인**
- Given GameScene에 로그인해 들어온 상태, When 화면을 보면, Then `Gauge/Fill`이 비어 있고 `Percent`가 "0%", `Banner`가 꺼져 있다.
- Given 게이지가 0%인 상태, When 카피바라를 25번 누르면, Then `Fill`이 절반 차고 `Percent`가 "50%"다.
- Given 오리가 자동 공격하는 상태, When 카피바라를 누르지 않고 기다리면, Then 게이지가 변하지 않는다.
- Given 49번 누른 상태, When 한 번 더 누르면, Then `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌며 `Percent`가 "100%"다.
- Given 피버가 시작된 상태, When 카피바라를 계속 누르면, Then 게이지가 변하지 않는다.
- Given `FeverSpec.asset`의 클릭 수를 Inspector에서 5로 바꾼 상태, When 5번 누르면, Then 피버가 시작된다.
- Given `FeverManager`에 `FeverSpec.asset`을 연결하지 않았거나 값이 규칙을 어기는 상태, When Play를 시작하면, Then Console에 무엇이 문제인지 적힌 오류가 난다.

---

## 이슈 2. 피버 중 두 배 대미지

### 설명
피버 중에는 수동 클릭과 오리 공격 모두 대미지가 배율만큼 커지고, 골드와 대미지 플로터도 같이 커진다. 대미지는 때린 순간의 상태로 정하므로 게이지를 채운 50번째 클릭은 일반 대미지다.

- `Fever.DamageMultiplier` 추가: 피버 중 기획 배율, 아니면 1
- `FeverManager.DamageMultiplier` 추가
- `Capybara.Hit`: ① 대미지에 `FeverManager.Instance.DamageMultiplier`를 곱해 `ClickInfo`를 만들고 ② 골드를 더하고 ③ 수동 클릭이면 `Charge()`를 부른 뒤 ④ 연출을 재생하는 순서로 바꾼다
- `UpgradeManager.ClickPower`·`AutoPower`는 바꾸지 않는다
- 관련: US-3, ADR-3, ADR-10

### 완료 조건

**EditMode 테스트**
- Given 새로 만든 피버, When 배율을 읽으면, Then 1이다.
- Given 쌓인 클릭 수가 49인 피버, When 배율을 읽으면, Then 1이다(50번째 클릭은 일반 대미지).
- Given 배율 ×2로 만든 피버가 피버 중인 상태, When 배율을 읽으면, Then 2다.
- Given 배율 ×3으로 만든 피버가 피버 중인 상태, When 배율을 읽으면, Then 3이다.

**Play로 확인**
- Given 충전 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 10 늘고 대미지 플로터가 10이다.
- Given 49번 누른 상태, When 50번째로 누르면, Then 그 클릭의 골드와 대미지 플로터는 일반 값(10)이다.
- Given 피버 중이고 클릭 파워가 10인 상태, When 카피바라를 누르면, Then 골드가 20 늘고 대미지 플로터가 20이다.
- Given 피버 중인 상태, When 오리가 공격하면, Then 그 공격의 골드와 대미지 플로터가 자동 파워의 두 배다.
- Given 피버 중인 상태, When 클릭 파워 업그레이드를 사고 누르면, Then 오른 파워의 두 배가 들어간다.
- Given 피버 중인 상태, When 업그레이드 항목을 보면, Then 표시된 클릭 파워·자동 파워는 두 배가 아닌 원래 값이다.

---

## 이슈 3. 피버 시간 흐름과 끝

### 설명
피버 중에는 게임 시간으로 남은 시간이 줄고, 게이지가 남은 시간 ÷ 10초로 100%에서 0%로 줄어든다. 남은 시간이 0이 되면 피버가 끝나 `Banner`가 꺼지고 `Fill` 스프라이트가 돌아오며, 다음 수동 클릭부터 게이지가 다시 찬다.

- `Fever.Tick(float deltaSeconds)` 추가: 피버가 아니거나 `deltaSeconds ≤ 0`이면 false. 남은 시간 이상이 흐르면 그 프레임에 피버를 끝내고(`RemainingSeconds = 0`, `IsActive = false`) 남는 시간은 버린다
- `FeverManager.Update`: `_fever.Tick(Time.deltaTime)`이 true면 `OnFeverChanged`를 낸다
- `UI_FeverGauge`: 바뀐 것 없이 이벤트만 받아 다시 그리는지 확인한다(이슈 1에서 만든 그리기를 그대로 쓴다)
- 관련: US-4, US-5, US-6, ADR-4, ADR-7, ADR-9

### 완료 조건

**EditMode 테스트**
- Given 피버가 막 시작된 피버(남은 10초), When `Tick(9.9f)`을 하면, Then true를 돌려주고 아직 피버이며 남은 시간이 약 0.1초다.
- Given 피버가 막 시작된 피버, When `Tick(10f)`을 하면, Then 피버가 끝나고 남은 시간 0, 게이지 비율 0, 배율 1이다.
- Given 남은 시간이 0.05초인 피버, When `Tick(0.5f)`을 하면, Then 피버가 끝나고 남은 시간이 0이다(음수가 아니다).
- Given 쌓인 클릭 수가 10인 충전 중 피버, When `Tick(1f)`을 하면, Then false를 돌려주고 쌓인 클릭 수가 10 그대로다.
- Given 피버 중인 피버, When `Tick(0f)` 또는 `Tick(-1f)`을 하면, Then false를 돌려주고 남은 시간이 그대로다.
- Given 피버가 끝난 피버, When 한 번 충전하면, Then 쌓인 클릭 수가 1이고 게이지 비율이 0.02다.
- Given 남은 시간이 9.99초인 피버, When 게이지 %를 읽으면, Then 99다(버림).

**Play로 확인**
- Given 피버가 시작된 상태, When 아무것도 누르지 않고 기다리면, Then `Fill`과 `Percent`가 10초에 걸쳐 100%에서 0%로 줄어든다.
- Given 피버 중인 상태, When 10초가 지나면, Then `Banner`가 꺼지고 `Fill` 스프라이트가 `Main_FeverGaugeFill`로 돌아오며 `Percent`가 "0%"다.
- Given 피버가 끝난 상태, When 카피바라를 한 번 누르면, Then 게이지가 다시 차기 시작하고("2%") 대미지는 일반 값이다.
- Given 피버 중인 상태, When 카피바라를 계속 누르면, Then 피버가 10초보다 길어지지 않는다.
- Given `FeverSpec.asset`의 지속 시간을 Inspector에서 3으로 바꾼 상태, When 피버가 시작되면, Then 3초 뒤에 끝난다.
