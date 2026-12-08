---
name: tdd-red
description: test-scenarios로 승인된 docs/features/{기능}/issue-{N}.md의 시그니처와 테스트 시나리오를 읽어, 시그니처대로 NotImplementedException만 던지는 stub과 실패하는 NUnit EditMode 테스트를 만든다. "/tdd-red fever 1", "출석 이슈 2 실패하는 테스트 만들어 줘", "피버 이슈 1 레드 단계 해 줘"처럼 기능 이름을 먼저 써서 시나리오 승인 뒤, 구현 전에 쓴다. 구현은 하지 않는다.
argument-hint: "[기능] <이슈 번호>  예: fever 1, attendance 2"
---

# tdd-red

승인된 테스트 시나리오를 **실패하는 테스트**로 바꾼다. 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)를 만들고, 모든 새 테스트가 「구현이 없어서」(`NotImplementedException`) 실패하는 것을 확인한 뒤 멈춘다. 구현(Green)은 다음 단계다.

입력: `$ARGUMENTS`

## 원칙

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 검증 한 줄, 기본값 반환 한 줄도 넣지 않는다.
- **씬, 프리팹, 에셋(`.asset`)은 만들지 않는다.** `.meta`는 Unity가 만든다.
- **기존 코드는 고치지 않는다.** 시그니처에 "변경"으로 적힌 기존 타입만, 적힌 멤버를 stub으로 더한다. 기존 멤버의 본문은 건드리지 않는다.
- **문서는 고치지 않는다.** `issue-{N}.md`, `issues.md`, `prd.md`에서 고칠 곳이 보이면 알리기만 한다.
- 커밋은 사람이 요청할 때만 한다. 요청하면 `test:` 커밋(테스트와 stub 함께)으로 `main`에 푸시한다.
- 사람에게 하는 말과 주석은 한국어로 쓴다.

## 0. 입력 해석

- `$ARGUMENTS`는 `<기능> <번호>` 꼴이다(예: `fever 1`). 기능 이름은 `docs/features/` 아래 폴더 이름이다. 그 폴더가 없으면 있는 기능 폴더 목록을 보여 주고 묻는다.
- 기능 이름 없이 번호만 있으면 `docs/features/` 아래 폴더를 센다. 폴더가 하나뿐일 때만 그 폴더를 쓰고, 여러 개면 어느 기능인지 묻는다. `issue-{N}.md`가 한 폴더에만 있더라도 번호로 기능을 짐작하지 않는다.
- **멈출 조건**: `issue-{N}.md`가 없거나, 상태가 "시나리오 승인됨"이 아니거나, 시나리오가 비어 있으면 아무것도 만들지 않고 `/test-scenarios {기능} {N}`을 먼저 하라고 알린다.

## 1. 읽기

- `docs/features/{기능}/issue-{N}.md`: 파일 표, 타입별 시그니처 코드 블록, 실패하는 경우 표, 시나리오(정상/경계/예외), 완료 조건 대조
- 앞 이슈의 `issue-{M}.md`: 이미 있는 타입과 멤버(다시 만들지 않는다)
- `CLAUDE.md` 코드 규칙, `.claude/rules/outgame.md` 또는 `.claude/rules/ingame.md`
- 기존 테스트 `Assets/01_Script/Tests/Editor/**/*Tests.cs`: 이름, 주석, 준비 도우미 모양을 그대로 따른다
  - 값 객체·예외: `Currency/CurrencyTests.cs`
  - `[Serializable]` 기획 값 준비: `Upgrade/UpgradeTests.cs`의 `CreateSpec()` (`JsonUtility.FromJson`으로 private 직렬화 필드 채우기)

### 테스트 파일 자리

- `issue-{N}.md`에 테스트 파일이 적혀 있으면 그 자리를 쓴다.
- 적혀 있지 않으면 `Assets/01_Script/Tests/Editor/{도메인}/{대상 타입}Tests.cs`를 쓴다(예: `Tests/Editor/Attendance/AttendanceRewardTests.cs`). 대상 타입 하나에 테스트 클래스 하나다. 정한 자리를 결과 보고에 적고, `issue-{N}.md`에 적어 두면 좋겠다고 알린다.

## 2. stub 만들기

시그니처의 파일 표에서 **코드 파일**(`.cs`)을 모두 만든다. 기획 에셋 줄은 건너뛴다.

- 자리, 타입 종류, 이름, 상속·구현, 멤버, 접근 제한자, 특성(`[Serializable]`, `[CreateAssetMenu]`, `[SerializeField]`, `[Min]`)은 시그니처와 **글자 하나까지 같게** 쓴다.
- 클래스 위에 시그니처의 한 줄 설명을 한국어 주석으로 단다(CLAUDE.md 규칙).
- 본문 규칙:

| 멤버 | stub 본문 |
| --- | --- |
| 메서드(반환 있음·없음), 생성자 | `throw new NotImplementedException();` |
| 프로퍼티 | `public int ClaimedCount => throw new NotImplementedException();` (set이 있으면 get·set 모두 throw) |
| Unity 메서드(`Awake`, `Start`, `OnDestroy`) | `throw new NotImplementedException();` (아직 씬에 붙지 않으므로 영향 없다) |
| `protected override void Awake()` | `base.Awake()`도 부르지 않고 throw만 둔다 |
| 이벤트 | `public event Action OnAttendanceChanged;` 선언만 |
| `[SerializeField] private` 필드 | 선언만, 초기값은 시그니처에 적힌 것만 |
| `const` | 시그니처에 적힌 값 그대로 (컴파일에 값이 필요하다. 구현이 아니라 명세다) |
| interface, enum | 시그니처 그대로 (본문이 없다) |

- `using System;`(NotImplementedException)과 시그니처 타입에 필요한 using만 더한다.
- stub 메서드 안에 단계 주석은 달지 않는다. 구현 때 단다.

## 3. 시나리오 → NUnit 테스트

시나리오 한 줄이 `[Test]` 메서드 하나다. 정상 → 경계 → 예외 순서로 쓴다.

### 메서드 이름

시나리오 `- [ ] [종류] 대상 — 조건이면 기대 동작이다`에서 **「조건이면 기대 동작이다」** 부분을 밑줄로 잇는다.

- 띄어쓰기 → `_`. 예: `금액이 0이면 ToCurrency는 ArgumentOutOfRangeException을 던진다` → `금액이_0이면_ToCurrency는_ArgumentOutOfRangeException을_던진다`
- 식별자에 못 쓰는 글자(`.`, `-`, `·`, `(`, `)`, `,`, `/`, `~`, `≤`, `>`, `'`)는 빼거나 `_`로 바꾼다. 날짜 `2026-12-10`은 `2026_12_10`, `≤ 0`은 `0_이하`처럼 말로 바꾼다.
- 숫자로 시작하면 앞에 대상 이름을 붙인다.
- 한 클래스 안에서 이름이 겹치면 대상 멤버 이름을 앞에 붙여 구별한다.
- 이름이 시나리오와 달라졌으면 결과 보고에 적는다.

### 본문

기존 테스트와 같은 주석과 모양을 쓴다.

```csharp
[Test]
public void 받은_칸_수가_2이면_3일차는_오늘_받을_칸이다()
{
    // 준비: 받은 칸 수가 2인 출석을 만든다.
    …

    // 실행: 3일차의 상태를 묻는다.
    …

    // 확인: 오늘 받을 칸이어야 한다.
    Assert.That(…);
}

[Test]
public void 금액이_0이면_ToCurrency는_ArgumentOutOfRangeException을_던진다()
{
    // 준비: 금액이 0인 보상으로 재화를 읽는 일을 정한다.
    AttendanceReward reward = CreateReward(CurrencyType.Gem, 0);
    TestDelegate read = () => reward.ToCurrency();

    // 실행과 확인: 금액 범위 예외가 나야 한다.
    Assert.Throws<ArgumentOutOfRangeException>(read);
}
```

- 클래스 위에 "무엇을 확인하는 테스트인지" 한 줄 주석을 단다. 클래스 이름은 `{대상 타입}Tests`다.
- 주석은 `// 준비:`, `// 실행:`, `// 확인:`이다. 예외 시나리오는 `// 실행과 확인:`으로 합치고 `Assert.Throws<예외 타입>`을 쓴다.
- 확인은 시나리오의 기대 동작 하나만 한다. `Assert.That(실제, Is.EqualTo(기대))` 모양을 쓴다. 소수는 `.Within(Tolerance)`.
- 시나리오의 구체 값을 그대로 쓴다. 두 번 이상 쓰는 값은 `private const`로 뺀다.
- **준비 도우미**: 같은 준비가 반복되면 `private static` 도우미(`CreateReward`, `CreateTable`)로 뺀다.
  - `[Serializable]` 기획 값은 `JsonUtility.FromJson`으로 직렬화 필드 이름(`_currencyType`, `_amount`)을 채운다. 숫자는 `FormattableString.Invariant`.
  - ScriptableObject는 `ScriptableObject.CreateInstance<T>()`로 만들고, 목록 필드는 `JsonUtility.FromJsonOverwrite`로 채운다. `[TearDown]`에서 `Object.DestroyImmediate`로 지운다.
  - **에셋 파일(`Assets/07_Data/*.asset`)을 읽지 않는다.** 에셋은 테스트가 통과한 뒤 사람이 만든다.
- **PlayerPrefs**를 쓰는 테스트는 테스트 전용 이메일(`test-{클래스 이름}@example.com`)을 쓰고, `[TearDown]`에서 그 키를 `PlayerPrefs.DeleteKey`로 지운다. `PlayerPrefs.DeleteAll`은 쓰지 않는다.
- **시각**은 `DateTime.Now`를 쓰지 않고 `new DateTime(2026, 12, 10)`처럼 고정 날짜를 넣는다.
- MonoBehaviour(Manager, UI)는 시나리오 대상이 아니다. 시나리오에 있으면 멈추고 알린다.
- 테스트 안에 구현 로직(기대값을 계산하는 코드)을 쓰지 않는다. 기대값은 시나리오에 적힌 숫자다.

## 4. 돌려서 Red 확인

### 서식과 컴파일

1. 서식: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`. 실패하면 그 줄만 Edit 도구로 고친다(Windows에서 `sed -i`는 줄 끝을 바꾼다).
2. 컴파일: `unity recompile --json --no-banner --non-interactive`. 결과의 `errors`가 비어 있어야 한다.
   - 컴파일 오류가 stub과 시그니처가 다른 탓이면 stub을 시그니처에 맞춘다. 테스트의 오타·타입 실수면 테스트를 고친다.
   - 시그니처대로는 테스트를 컴파일할 수 없으면(멤버가 빠짐, 접근 제한자가 private) **멈추고** 시그니처를 고쳐야 한다고 알린다. 스스로 시그니처를 바꾸지 않는다.

### EditMode 테스트

`unity command test run --mode editor --result-only --no-banner --non-interactive --timeout 600`

결과(`fullName`, `status`, `message`)를 새 테스트와 기존 테스트로 나눠 본다.

| 결과 | 판정 | 할 일 |
| --- | --- | --- |
| 새 테스트 실패, 메시지에 `NotImplementedException` | **올바른 Red** | 그대로 둔다 |
| 새 테스트 실패, 다른 이유(`NullReferenceException`, 준비 도우미 오류, 잘못된 Assert) | 테스트 잘못 | 테스트를 고치고 다시 돌린다 |
| 새 예외 테스트가 `Assert.Throws<기대 예외>`에서 `NotImplementedException`을 받아 실패 | **올바른 Red** | 그대로 둔다 |
| 새 테스트가 처음부터 통과 | 확인 필요 | 고치지 말고 왜 통과하는지 알린다(이미 있는 코드가 동작함, stub이 우연히 맞음, 시나리오가 아무것도 확인하지 않음) |
| 기존 테스트 실패 | 회귀 | stub이나 테스트가 기존 코드와 부딪힌 것이다. 원인을 찾아 새 파일 쪽을 고친다. 기존 테스트와 기존 코드는 고치지 않는다 |
| 테스트를 돌리지 못함(Unity 미연결, 시간 초과) | 미확인 | 결과를 지어내지 않고 「실행 못 함」으로 알린다 |

- 새 테스트 이름이 결과 목록에 모두 있는지 센다. 빠졌으면 `[Test]` 누락이나 컴파일 문제다.

### Stop 훅

`.claude/hooks/domain-tests.sh`는 `4. Domain` 파일이 바뀐 채 응답을 끝내면 EditMode 테스트를 돌리고, 실패가 있으면 멈추게 한다. Red 단계에서는 새 테스트가 **일부러** 실패하므로 훅이 실패를 알려 온다. 그 목록이 위에서 확인한 Red 목록과 같으면 「예상한 Red」라고 알리고 끝낸다. **훅 때문에 stub을 구현하거나 테스트를 고치지 않는다.** 목록에 기존 테스트나 예상하지 못한 실패가 있으면 그것만 다룬다.

## 5. 결과 보고

첫 줄은 이 모양이다.

```
새 테스트 {n}개 중 {f}개 실패, 기존 테스트 {m}개 통과
```

그 아래에 짧게 적는다.

- 만든 파일: stub 파일 목록, 테스트 파일 목록
- 실패 이유: 모두 `NotImplementedException`인지. 아니면 어느 테스트가 왜
- 처음부터 통과한 테스트와 그 이유(있을 때)
- 시나리오와 이름이 달라진 테스트, 정한 테스트 파일 자리(있을 때)
- 서식·컴파일·테스트 중 확인하지 못한 것(있을 때)
- 다음 할 일: stub을 구현해 테스트를 통과시키기(Green)
