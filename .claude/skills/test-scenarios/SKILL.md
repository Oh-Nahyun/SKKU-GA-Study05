---
name: test-scenarios
description: issues.md의 이슈 하나를 구현하기 전에 클래스·메서드·프로퍼티 시그니처를 먼저 정하고, 완료 조건에서 정상/경계/예외 테스트 시나리오를 뽑아 docs/features/{기능}/issue-{N}.md에 적는다. "/test-scenarios fever 1", "출석 이슈 2 시그니처 잡아 줘", "피버 이슈 3 테스트 시나리오 뽑아 줘"처럼 기능 이름을 먼저 써서 이슈 구현 직전에 쓴다. 구현 코드와 테스트 코드는 쓰지 않는다.
argument-hint: "[기능] <이슈 번호>  예: fever 1, attendance 2"
---

# test-scenarios

이슈 하나의 **시그니처**와 **테스트 시나리오**를 정해 `docs/features/{기능}/issue-{N}.md`에 남긴다. 다음 단계에서 이 시나리오를 실패하는 EditMode 테스트로 바꾸므로, 시나리오 한 줄이 테스트 하나가 되도록 쓴다.

입력: `$ARGUMENTS`

## 원칙

- **구현 코드와 테스트 코드는 쓰지 않는다.** `.cs` 파일을 만들거나 고치지 않는다. 시그니처는 문서 안의 코드 블록으로만 적는다(메서드 본문 없이).
- **두 곳에서 멈추고 승인을 기다린다.** ① 시그니처, ② 시나리오. 승인 전에는 다음 단계로 넘어가지 않고, 파일에도 적지 않는다.
- 이 Skill이 만드는 파일은 `docs/features/{기능}/issue-{N}.md` 하나다. 다른 문서(`issues.md`, `prd.md`)는 고치지 않는다. 고쳐야 할 것이 보이면 알리기만 한다.
- 커밋은 사람이 요청할 때만 한다.
- 사람에게 하는 말과 문서는 한국어로 쓴다.

## 0. 입력 해석

- `$ARGUMENTS`는 `<기능> <번호>` 꼴이다(예: `fever 1`). 기능 이름은 `docs/features/` 아래 폴더 이름이다. 그 폴더가 없으면 있는 기능 폴더 목록을 보여 주고 묻는다.
- 기능 이름 없이 번호만 있으면 `docs/features/` 아래 폴더를 센다. 폴더가 하나뿐일 때만 그 폴더를 쓰고, 여러 개면 어느 기능인지 묻는다. 이슈 번호로 기능을 짐작하지 않는다.
- 번호가 없거나 `issues.md`에 그 이슈가 없으면 있는 이슈 목록(번호와 제목)을 보여 주고 묻는다.
- `issue-{N}.md`가 이미 있으면 읽고, 승인된 시그니처가 있으면 4단계부터, 시나리오까지 있으면 무엇을 다시 할지 묻는다.

## 1. 시그니처 정하기

### 먼저 읽을 것

- `docs/features/{기능}/issues.md`의 이슈 N 전체, 그리고 쓰는 앞 이슈들의 `issue-{M}.md`(이미 정한 시그니처를 다시 정하지 않고 이어서 쓴다)
- `docs/features/{기능}/prd.md`의 ADR(특히 ADR-1 구조)과 용어 정의, `spec-fixed.md`
- `CLAUDE.md`의 코드 규칙, `.claude/rules/outgame.md`(아웃게임) 또는 `.claude/rules/ingame.md`(인게임)
- 지금 코드: 이 이슈가 닿는 도메인 폴더 전체와, 따를 기존 패턴
  - 엔티티: `Assets/01_Script/OutGame/Upgrade/4. Domain/Upgrade.cs`
  - 읽기 전용 노출: `IReadOnlyUpgrade` (있으면 따른다. 아직 코드에 없으면 UI나 다른 도메인에 상태를 읽기만 하게 넘길 때 `IReadOnly{엔티티}` 이름으로 제안하고, 새로 생기는 것이라고 밝힌다)
  - 기획 테이블: `UpgradeSpec`, `UpgradeSpecTableSO`, `Assets/07_Data/UpgradeSpecTable.asset`
  - 값 객체: `Currency`
  - Manager / UseCase / Repository: `UpgradeManager`, `PurchaseUpgradeUseCase`, `UpgradePlayerPrefsRepository`
- 기존 테스트 `Assets/01_Script/Tests/Editor/`: 테스트 클래스 이름, 준비 메서드(`CreateSpec()` 같은 도우미)

### 정할 것

이 이슈에서 **새로 만들거나 바꾸는** 타입만 정한다. 이미 있는 타입은 바뀌는 멤버만 적는다.

- **파일 자리**: 전체 경로. 아웃게임은 `Assets/01_Script/OutGame/{도메인}/{2. UseCase|3. Manager|4. Domain|5. Repository}/`, UI는 `Assets/01_Script/UI/{도메인}/`, 기획 에셋은 `Assets/07_Data/`
- **기획 에셋(`.asset`)은 사람이 만든다.** SO 클래스의 시그니처는 정하지만, 에셋 파일은 테스트가 통과한 뒤 사람이 Unity Editor에서 만든다. 파일 표에는 종류를 "기획 에셋 — 테스트 통과 뒤 사람이 Editor에서 만듦"으로 적고, 에셋 값이 필요한 확인은 「Play로 확인」으로 남긴다. 테스트는 에셋을 읽지 않고 `ScriptableObject.CreateInstance`나 테스트 안에서 만든 값으로 준비한다.
- **타입**: 종류(class / readonly struct / interface / enum / ScriptableObject / SingletonBehaviour), 이름, 상속·구현, 한 줄 설명(클래스 위 한국어 주석과 같은 말)
- **멤버**: 생성자, 메서드, 프로퍼티, 이벤트, `[SerializeField] private` 필드, const의 이름·매개변수·반환 타입. 접근 제한자를 적는다.
- **실패하는 경우**: 멤버마다 어떤 입력·상태에서 무엇을 돌려주거나 어떤 예외를 던지는지.
  - 생성자의 잘못된 값 → `ArgumentNullException` / `ArgumentException` / `ArgumentOutOfRangeException` (어느 매개변수인지)
  - 상태 변경 → `Try...`가 `false`를 돌려주고 상태는 그대로
  - 저장소 `Load`의 없는 값·깨진 값 → 예외 없이 기본값
  - Manager의 잘못된 기획 테이블 → `InvalidOperationException`(무엇이 문제인지 메시지에)
- **이 이슈에서 만들지 않는 것**: 뒤 이슈에서 만들 멤버는 넣지 않는다. 판단이 애매하면 "이슈 M에서"라고 표시해 보여 준다.

### 따를 규칙

- 이름: 타입·메서드·프로퍼티·이벤트 PascalCase, private 필드 `_camelCase`, 매개변수 camelCase, const PascalCase, 인터페이스 `I` + PascalCase.
- public 필드를 쓰지 않는다. 인스펙터 값은 `[SerializeField] private`.
- 엔티티는 생성자에서 검증하고 상태는 `Try...`로만 바꾼다. 값 객체는 `readonly struct`, 계산은 새 값을 돌려준다. Domain은 SO 말고는 UnityEngine을 참조하지 않는다.
- 판정에 시각이 필요하면 `DateTime.Now`를 Domain 안에서 읽지 않고 매개변수(`DateTime today`)로 받는다.
- Manager는 UI를 모르고 `event Action`으로 알린다. 저장소는 인터페이스 필드로 들고 Awake에서 구현체를 만든다.
- prd.md ADR과 용어 정의에 적힌 이름이 있으면 그 이름을 그대로 쓴다. 다르게 하고 싶으면 이유와 함께 제안한다.

## 2. 시그니처 승인 — 멈춤 ①

채팅에 다음을 보여 준다.

1. 파일 목록 표: 경로 | 종류 | 새로 / 변경
2. 타입마다 시그니처 코드 블록(본문 없이, `;`로 끝냄)과 실패하는 경우 표
3. 판단이 필요했던 곳: 기존 패턴과 다르게 정한 것, prd.md와 이름이 다른 것, 뒤 이슈로 미룬 것, `IReadOnly{엔티티}`처럼 새로 생기는 개념

그리고 "이 시그니처로 갈지" 묻는다. 고칠 곳을 들으면 고쳐서 다시 보여 준다. 승인 전에는 파일을 만들지 않는다.

## 3. 시그니처 적기

승인되면 `docs/features/{기능}/issue-{N}.md`를 만들고 위쪽에 적는다. 모양은 아래 "issue-{N}.md 모양"을 따른다.

## 4. 테스트 시나리오 뽑기

승인된 시그니처의 멤버마다 시나리오를 뽑는다. EditMode에서 확인할 수 있는 것(Domain, Repository, MonoBehaviour 없이 만드는 UseCase)만 대상이다.

- **정상**: 의도한 대로 쓸 때의 결과. 대표 값 하나 이상.
- **경계**: 범위의 끝과 그 바로 바깥(0, 최대값, 최대값+1), 같은 날/다음 날/과거 날짜, 빈 값, 반복의 처음과 끝.
- **예외**: 생성자의 잘못된 값, `Try...`가 false인 경우와 그 뒤 상태 유지, 저장소의 없는 값·깨진 값.

형식은 한 줄에 하나다.

```
- [ ] [정상] 대상 — 조건이면 기대 동작이다
- [ ] [경계] 대상 — 조건이면 기대 동작이다
- [ ] [예외] 대상 — 조건이면 기대 동작이다
```

- **대상**은 `타입.멤버` 또는 `타입 생성자`로 쓴다. 예: `Attendance.TryClaim`, `Attendance 생성자`.
- **조건**에는 구체 값을 넣는다(받은 칸 수 2, `2026-12-10`, 금액 0).
- **기대 동작**은 assert로 확인할 수 있는 결과 하나다(반환값, 바뀐 상태, 예외 타입). 결과가 둘이면 둘 다 적되 같은 동작의 결과일 때만 한 줄에 둔다.
- 시나리오 한 줄이 테스트 메서드 하나가 된다. 같은 것을 두 번 확인하지 않는다.
- 테스트 코드, 테스트 메서드 이름, Assert 문은 쓰지 않는다.

## 5. 시나리오 적기

`issue-{N}.md` 아래쪽에 정상 / 경계 / 예외 순으로 적는다.

## 6. 완료 조건과 대조

`issues.md` 이슈 N의 완료 조건을 하나씩 시나리오와 맞춘다.

- **EditMode 테스트** 완료 조건마다 그것을 확인하는 시나리오가 하나 이상 있어야 한다. 없으면 시나리오를 더한다. 대조 결과를 `완료 조건 | 시나리오` 표로 남긴다.
- 완료 조건에 없지만 시그니처에서 나온 시나리오(검증, 경계)는 그대로 둔다. 표에는 "시그니처에서"라고 적는다.
- **Play로 확인** 완료 조건은 시나리오로 만들지 않는다. `issue-{N}.md`의 「Play로 확인」 칸에 Given-When-Then 그대로 체크 박스로 옮겨 적는다.
- 완료 조건이 시그니처와 맞지 않으면(이름이 다르거나 시그니처로 확인할 수 없음) 시나리오를 억지로 맞추지 말고 판단이 필요한 곳으로 알린다.

## 7. 시나리오 승인 — 멈춤 ②

채팅에 시나리오 개수(정상/경계/예외), 대조 표, 더한 시나리오, Play로 확인 목록을 보여 주고 "이 시나리오로 갈지" 묻는다. 고칠 곳을 들으면 `issue-{N}.md`를 고치고 다시 보여 준다.

승인 전에는 실패하는 테스트 작성(다음 단계)으로 넘어가지 않는다. 승인되면 다음 할 일이 "시나리오를 실패하는 EditMode 테스트로 바꾸기"라는 것만 알리고 끝낸다.

## issue-{N}.md 모양

````markdown
# 이슈 {N}. {제목}

- 이슈: `issues.md` 이슈 {N}
- 관련: US-n, ADR-n
- 상태: 시그니처 승인됨 / 시나리오 승인됨

## 시그니처

### 파일
| 경로 | 종류 | 새로 / 변경 |
| --- | --- | --- |

### {타입 이름}
{한 줄 설명}

```csharp
public class Attendance
{
    public const int DaysPerCycle = 7;
    public int ClaimedCount { get; }
    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);
    public bool CanClaim(DateTime today);
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | claimedCount < 0 또는 > 7 | ArgumentOutOfRangeException(claimedCount) |
| TryClaim | CanClaim(today)가 false | false, 상태 그대로 |

## 테스트 시나리오

### 정상
- [ ] [정상] …

### 경계
- [ ] [경계] …

### 예외
- [ ] [예외] …

### 완료 조건 대조
| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |

## Play로 확인
- [ ] Given …, When …, Then ….
````

(위 코드 블록의 `Attendance`는 모양을 보여 주는 예시다. 실제 멤버는 1단계에서 정한다.)
