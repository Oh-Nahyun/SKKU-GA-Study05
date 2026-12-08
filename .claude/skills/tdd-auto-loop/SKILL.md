---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋을 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 JSON으로만 받는다. 화면 연결과 Play 확인은 하지 않고 사람이 볼 목록으로 남긴다. 모호하거나 실패하면 issue-{N}.md에 STOP을 적고 멈춘다. "/tdd-auto-loop fever 1", "/tdd-auto-loop attendance 2-5", "피버 이슈 2-5 자동으로 돌려 줘"처럼 기능 이름을 먼저 쓴다.
argument-hint: "[기능] <이슈 번호 | 시작-끝>  예: fever 1, attendance 2-5"
---

# tdd-auto-loop

이슈 하나를 TDD 이슈 사이클 순서로 **사람에게 묻지 않고** 끝까지 돌린다. 화면 연결과 Play 확인(사이클의 4단계)은 하지 않고, 끝날 때 사람이 Play로 볼 목록으로 남긴다.

입력: `$ARGUMENTS`

## 순서

| 단계 | 이름 | 누가 | 따르는 것 |
| --- | --- | --- | --- |
| 0 | 사전 점검 | 이 세션 | 이 문서 「0. 사전 점검」 |
| 1 | 시나리오 | 서브에이전트(general-purpose) | `.claude/skills/test-scenarios/SKILL.md` |
| 2 | Red | 서브에이전트(general-purpose) | `.claude/skills/tdd-red/SKILL.md` |
| 3 | Green | 서브에이전트(general-purpose) | `.claude/skills/tdd-green/SKILL.md` |
| — | ~~화면 연결과 Play 확인~~ | 하지 않음 | 끝날 때 「Play로 확인」 목록으로 남김 |
| 4 | 완료 조건 검증 | 서브에이전트(ac-verifier) | `.claude/agents/ac-verifier.md` |
| 5 | Refactor | 서브에이전트(general-purpose) | `.claude/skills/tdd-refactor/SKILL.md` |
| 6 | 커밋 | 이 세션 | 이 문서 「6. 커밋」 |

- 사람의 동의 없이 0단계부터 6단계까지 간다. 중간에 사람에게 묻지 않는다.
- 어느 단계든 STOP이면 「STOP 처리」를 하고 그 이슈를 끝낸다.
- EditMode로 확인할 완료 조건이 없는 이슈는 Red, Green, 완료 조건 검증을 건너뛴다(「Red·Green 건너뛰기」).

## 입력 해석

- `$ARGUMENTS`는 `<기능> <번호>` 꼴이다. 첫 낱말이 숫자로 시작하지 않으면 기능 이름이고, 그 뒤가 이슈 번호다. 기능 이름은 `docs/features/` 아래 폴더 이름이다(예: `fever`, `attendance`).
  - `fever 1` → fever 기능의 이슈 1 하나
  - `attendance 2-5` → attendance 기능의 이슈 2, 3, 4, 5를 **차례로 하나씩** 돌린다. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 돌리지 않는다. 범위는 한 기능 안에서만 쓴다.
- 기능 이름이 있는데 `docs/features/{기능}/` 폴더가 없으면 STOP(`기능 폴더 없음: {기능}`)이다.
- 기능 이름 없이 번호만 있으면(`1`, `2-5`) `docs/features/` 아래 폴더를 센다. 폴더가 하나뿐일 때만 그 폴더를 기능으로 쓴다. 여러 개거나 없으면 STOP(`기능 이름이 필요함: <있는 폴더들>`)이다. 이슈 번호로 기능을 짐작하지 않고, 묻지도 않는다.
- 번호를 읽을 수 없으면(`2-`, `a`, 끝이 시작보다 작음) STOP이다.
- 기능을 정하지 못한 STOP은 `issue-{N}.md`를 적을 폴더가 없으므로 채팅 보고만 한다.
- 정한 기능 이름이 이후 모든 단계의 `{기능}`이다. 진행 표시와 채팅 보고에도 `fever 이슈 1`처럼 기능 이름을 붙인다.

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read·Grep·cat으로 열지 않는다. 코드는 서브에이전트만 본다.
- 이 세션이 직접 하는 것은 이것뿐이다.
  - 문서 읽기와 쓰기: `issues.md`, `issue-{N}.md`(STOP 절, 결과 절)
  - git: `git status`, `git diff --stat`, `git diff --name-only`, `git hash-object`, `git add`, `git commit`
  - EditMode 테스트 실행과 결과 개수 읽기(0단계, 6단계 직전)
  - 서브에이전트 JSON 읽기와 모양 확인
- 단계마다 Agent(Task) 도구로 **새 서브에이전트**를 띄운다. 앞 단계의 서브에이전트를 이어 쓰지 않는다.
- 완료 조건 검증은 반드시 `ac-verifier` 에이전트로 한다. Green을 한 서브에이전트에게 검증을 맡기지 않는다.
- 서브에이전트에게는 **기능 이름과 이슈 번호를 반드시 함께** `{기능} {N}` 꼴(예: `fever 1`)로 넘긴다. 사람이 번호만 주었더라도 「입력 해석」에서 정한 기능 이름을 넣는다. 그 밖에는 따를 Skill 경로, 앞 단계 JSON 가운데 필요한 값만 넘긴다. 서브에이전트는 끝날 때 결과 JSON 한 블록만 돌려준다.
- 서브에이전트는 백그라운드로 돌리지 않는다(`run_in_background: false`). 다음 단계가 앞 결과에 달려 있다.

## 자율 모드 문구

모든 서브에이전트 요청의 **맨 끝에** 아래 문구를 그대로 붙인다.

```
[자율 모드]
- 따르는 Skill에 사람 승인(멈춤)이 있으면 스스로 승인하고 다음으로 간다.
- 묻지 마라. 모호하면 status를 "STOP"으로 하고 stop_reason에 무엇이 모호한지 적어라. 추측하지 마라.
- 출력은 아래에 정한 JSON 한 블록(```json … ```)만 쓴다. 그 밖의 글은 쓰지 않는다.
- JSON의 키, 키 순서, 값의 타입을 바꾸지 않는다. 해당 없는 값은 null, 빈 목록은 []로 쓴다.
```

요청 본문에는 그 단계의 JSON 모양(아래 「단계별 JSON」의 예시)을 그대로 넣는다.

## 다시 하기

| 단계 | 다시 하는 경우 | 횟수 |
| --- | --- | --- |
| Green | `status`가 `"STOP"`이고 `needs_test_change`와 `needs_signature_change`가 모두 `false` | 최대 3번(처음 포함). 다시 할 때는 새 서브에이전트에 `attempt`와 앞 시도의 JSON을 넘긴다 |
| 모든 단계 | JSON 모양이 틀림(JSON이 아님, 키가 빠짐, 타입이 다름, JSON 밖에 글이 있음) | 1번 다시 한다. 또 틀리면 STOP(`JSON 모양이 두 번 틀림`) |

- Green 말고는 `status`가 `"STOP"`이면 다시 하지 않고 바로 STOP이다.
- Green의 JSON 모양 틀림은 Green 3번과 따로 센다.

## 진행 표시

단계가 끝날 때마다 한 줄만 쓴다. 범위를 돌릴 때는 이슈가 바뀔 때 `## 이슈 {N}` 한 줄을 먼저 쓴다.

```
[사전 점검] OK
[시나리오] OK
[Red] OK
[Green] OK(2번째 시도)
[검증] OK
[Refactor] OK
[커밋] OK a1b2c3d
```

```
[Green] STOP(3번 실패)
[Red] STOP(그 밖의 실패 2개)
[Red] 건너뜀(EditMode 완료 조건 없음)
```

## 0. 사전 점검

이 세션이 직접 한다.

1. `docs/features/{기능}/issues.md`에 이슈 N이 있고, 완료 조건(Given-When-Then)이 하나 이상 있다.
2. `git status --porcelain -uall`이 비어 있다. 커밋하지 않은 변경이 있으면 STOP(`커밋하지 않은 변경: <경로들>`)이다.
3. `docs/features/{기능}/issue-{N}.md`가 아직 없다. 있으면 사람이 이미 손댄 이슈이므로 STOP(`issue-{N}.md가 이미 있음`)이다.
4. EditMode 테스트를 모두 돌려 모두 통과한다. 이 통과 수를 `baseline_passed`로 적어 둔다. 실패가 있거나 돌리지 못하면 STOP이다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| issues.md에 이슈 N이 없거나 완료 조건이 없다 | `issues.md에 이슈 4의 완료 조건이 없음` |
| 커밋하지 않은 변경이 있다 | `커밋하지 않은 변경: Assets/00_Scene/GameScene.unity` |
| issue-{N}.md가 이미 있다 | `issue-2.md가 이미 있음` |
| 기존 EditMode 테스트가 실패하거나 돌릴 수 없다 | `기존 테스트 1개 실패`, `Unity에 연결할 수 없음` |

## 1. 시나리오

서브에이전트(general-purpose)에게 맡긴다.

- `.claude/skills/test-scenarios/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 시그니처 승인과 시나리오 승인은 스스로 통과한다.
- 시나리오를 뽑을 때 **지금 있는 코드가 이미 그 동작을 하는** 시나리오는 줄 끝에 ` (이미 동작)`을 붙인다. 코드를 읽어 그렇다고 확인한 것만 붙인다.
- 기획 에셋(`.asset`)은 만들지 않는다(사람이 만든다).

### JSON

```json
{
  "stage": "scenarios",
  "status": "OK",
  "issue": 2,
  "doc": "docs/features/attendance/issue-2.md",
  "scenarios": { "normal": 3, "boundary": 3, "exception": 2, "total": 8 },
  "already_working": ["[경계] Currency 생성자 — 금액이 0.5이면 금액 0.5인 재화를 만든다"],
  "editmode_criteria": 3,
  "unmatched_criteria": [],
  "play_checks": ["Given 출석 창이 열린 상태, When 오늘 칸을 보면, Then 받을 수 있음 표시가 보인다."],
  "planned_files": ["Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs"],
  "human_assets": ["Assets/07_Data/AttendanceRewardTable.asset"],
  "stop_reason": null
}
```

| STOP 조건 | stop_reason 예 |
| --- | --- |
| EditMode 완료 조건이 있는데 시나리오가 5개보다 적다 | `시나리오 3개(5개 미만)` |
| 시나리오로 덮지 못한 EditMode 완료 조건이 있다(`unmatched_criteria`가 비어 있지 않음) | `완료 조건 2를 확인할 시나리오가 없음` |
| 시그니처를 정하려면 추측해야 한다(prd.md·spec-fixed.md와 충돌, 기획 값이 정해지지 않음, 앞 이슈의 타입이 없음) | `ADR-3과 저장 키 이름이 다름` |

`editmode_criteria`가 0이면 시나리오 수 조건은 보지 않고 「Red·Green 건너뛰기」로 간다.

## 2. Red

서브에이전트(general-purpose)에게 맡긴다.

- `.claude/skills/tdd-red/SKILL.md`를 읽고 `{기능} {N}`으로 따른다.
- 시나리오 JSON의 `already_working`을 넘긴다. 이 목록에 있는 시나리오의 테스트만 처음부터 통과해도 된다.
- 테스트 메서드 이름을 만들 때 시나리오 끝의 ` (이미 동작)`은 뺀다.
- 새 테스트의 결과를 하나씩 나눠 센다.

| 분류 | 뜻 | 판정 |
| --- | --- | --- |
| `not_implemented` | 구현이 없어서: stub의 `NotImplementedException`으로 실패 | 정상 |
| `not_yet_doing` | 있는 코드가 아직 그 일을 하지 않아서: 시그니처에 "변경"으로 적힌 **기존 멤버**를 부른 테스트가 Assert에서 실패 | 정상 |
| `other` | 그 밖: 컴파일 오류, 테스트 준비 코드의 예외(`NullReferenceException` 등), 잘못된 Assert(새 stub을 부르는데 Assert에서 실패, 기대값이 시나리오와 다름) | STOP |
| `passed_allowed` | 처음부터 통과, `already_working`에 있음 | 정상 |
| `passed_unexpected` | 처음부터 통과, `already_working`에 없음 | STOP |

- tdd-red 규칙대로 「테스트 잘못」은 서브에이전트가 고치고 다시 돌린 **뒤의** 결과로 센다. 고쳐도 남은 것이 `other`다.

### JSON

```json
{
  "stage": "red",
  "status": "OK",
  "issue": 2,
  "new_tests": 8,
  "failed": { "not_implemented": 6, "not_yet_doing": 1, "other": 0 },
  "passed": { "allowed": 1, "unexpected": 0 },
  "existing": { "passed": 40, "failed": 0 },
  "other_failures": [],
  "unexpected_passes": [],
  "test_files": ["Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"],
  "stub_files": ["Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs"],
  "stop_reason": null
}
```

`other_failures`와 `unexpected_passes`는 `"테스트 이름: 이유"` 문자열 목록이다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| `failed.other`가 1 이상 | `그 밖의 실패 2개` |
| `passed.unexpected`가 1 이상 | `이미 동작 표시 없이 통과 1개` |
| `existing.failed`가 1 이상 | `기존 테스트 1개 깨짐` |
| `new_tests`가 시나리오 `total`과 다르다 | `시나리오 8개, 테스트 7개` |
| 테스트를 돌리지 못했다 | `Unity에 연결할 수 없음` |

Red가 OK이면 이 세션이 `test_files`마다 `git hash-object <경로>`를 적어 둔다(뒤 단계에서 테스트 파일이 바뀌지 않았는지 본다).

## 3. Green

서브에이전트(general-purpose)에게 맡긴다.

- `.claude/skills/tdd-green/SKILL.md`를 읽고 `{기능} {N}`으로 따른다.
- 다시 할 때는 `attempt`(2 또는 3)와 앞 시도의 JSON을 넘기고, 앞 시도가 멈춘 테스트부터 보라고 한다.

### JSON

```json
{
  "stage": "green",
  "status": "OK",
  "issue": 2,
  "attempt": 1,
  "failed_before": 7,
  "failed_after": 0,
  "total_passed": 48,
  "stuck_tests": [],
  "needs_test_change": false,
  "needs_signature_change": false,
  "changed_files": ["Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs"],
  "remaining_stubs": ["UI_AttendancePopup.Open"],
  "stop_reason": null
}
```

Green이 OK이면 이 세션이 Red에서 적어 둔 테스트 파일의 `git hash-object`를 다시 보고, 하나라도 다르면 STOP(`Green이 테스트 파일을 고침`)이다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| 3번 해도 `failed_after`가 0이 아니다 | `3번 실패: AttendanceTests.받은_칸_수가_7이면_…` |
| 테스트를 고쳐야 통과한다(`needs_test_change`) | `테스트 기대값이 스펙과 다름: …` |
| 시그니처를 바꿔야 통과한다(`needs_signature_change`) | `TryClaim이 DateTime을 받아야 함` |
| 테스트 파일이 바뀌었다 | `Green이 테스트 파일을 고침` |

## 4. 완료 조건 검증

`ac-verifier` 에이전트에게 맡긴다. Green의 서브에이전트와 다른 새 에이전트다.

- 입력은 `{기능} {N}`이다. EditMode 테스트가 모두 통과했다는 사실과 Green JSON의 `changed_files`를 넘긴다.
- **「Play로 확인」 완료 조건은 판정하지 않고** `result`를 `"not_checked"`로 둔다. 화면 연결은 이 루프에서 하지 않기 때문이다.
- ac-verifier의 원래 출력(✅/⚠️/❌ 글) 대신 아래 JSON 하나로 답하게 한다.

### JSON

```json
{
  "stage": "verify",
  "status": "OK",
  "issue": 2,
  "criteria": [
    { "kind": "EditMode", "text": "Given 받은 칸 수가 2인 출석, When 3일차 상태를 물으면, Then 오늘 받을 칸이다.", "result": "met", "evidence": ["AttendanceTests.받은_칸_수가_2이면_3일차는_오늘_받을_칸이다", "Attendance.cs:42"] },
    { "kind": "Play", "text": "Given 출석 창이 열린 상태, When 오늘 칸을 누르면, Then 보상을 받는다.", "result": "not_checked", "evidence": [] }
  ],
  "summary": { "met": 3, "partial": 0, "unmet": 0, "not_checked": 2 },
  "suggested_scenarios": ["[경계] Attendance.CanClaim — 마지막으로 받은 날이 미래이면 false를 돌려준다"],
  "stop_reason": null
}
```

`result`는 `"met"`, `"partial"`, `"unmet"`, `"not_checked"` 가운데 하나다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| EditMode 완료 조건 가운데 `unmet`이 있다 | `완료 조건 미충족 1개: …` |
| EditMode 완료 조건 가운데 `partial`이 있다 | `완료 조건 부분 충족 1개: …` |
| 테스트 대신 가짜 구현(기대값을 그대로 돌려주는 분기)을 찾았다 | `가짜 구현: Attendance.cs:30` |

`suggested_scenarios`는 STOP 사유가 아니다. 결과 절에 그대로 남겨 사람이 고른다.

## 5. Refactor

서브에이전트(general-purpose)에게 맡긴다.

- `.claude/skills/tdd-refactor/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 고칠 목록 승인은 스스로 통과한다.
- 자율 모드에서는 **public·protected 시그니처를 바꾸는 항목과 「Play 확인 필요」 항목을 고치지 않고** `info_only`로 남긴다. 사람이 볼 수 없는 화면 동작을 바꾸지 않기 위해서다.
- 고칠 것이 없으면 `approved`를 0으로 하고 OK다.

### JSON

```json
{
  "stage": "refactor",
  "status": "OK",
  "issue": 2,
  "approved": 2,
  "applied": 2,
  "items": [
    { "check": "불필요한 복잡도", "where": "Attendance.cs:30", "before": "숫자 7을 그대로 씀", "after": "DaysPerCycle을 씀" }
  ],
  "skipped": [],
  "info_only": ["UI_AttendancePopup._popupRoot는 [SerializeField]라 이름을 바꾸지 않음"],
  "tests": { "passed": 48, "failed": 0 },
  "changed_files": ["Assets/01_Script/OutGame/Attendance/4. Domain/Attendance.cs"],
  "stop_reason": null
}
```

`skipped`는 `{ "item": "…", "reason": "…" }` 목록이다.

Refactor가 끝나면 이 세션이 테스트 파일의 `git hash-object`를 다시 본다. 바뀌었으면 STOP(`Refactor가 테스트 파일을 고침`)이다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| 리팩터 뒤 테스트가 깨진다(`tests.failed`가 1 이상, 되돌려도 깨진 채) | `리팩터 뒤 테스트 1개 실패` |
| 컴파일 오류가 남았다 | `컴파일 오류: …` |
| 테스트 파일이 바뀌었다 | `Refactor가 테스트 파일을 고침` |

## Red·Green 건너뛰기

시나리오 JSON의 `editmode_criteria`가 0이면 Red, Green, 완료 조건 검증을 하지 않는다.

- 진행 표시: `[Red] 건너뜀(EditMode 완료 조건 없음)`, `[Green] 건너뜀(…)`, `[검증] 건너뜀(…)`
- 모든 완료 조건을 「Play로 확인」 목록에 남긴다.
- Refactor는 바뀐 코드가 없으면 하지 않는다. 커밋은 `issue-{N}.md`만 한다.

## 6. 커밋

이 세션이 직접 한다.

1. EditMode 테스트를 모두 다시 돌린다. 모두 통과하고 통과 수가 `baseline_passed` + 새 테스트 수와 같아야 한다. 아니면 STOP(`커밋 전 테스트 …`)이다.
2. 이번 이슈의 파일 목록을 만든다: 시나리오의 `doc`, Red의 `test_files`·`stub_files`, Green·Refactor의 `changed_files`, 그리고 그 `.cs` 파일의 `.meta`(새 파일일 때).
3. `git status --porcelain -uall`의 경로가 모두 이 목록 안에 있는지 본다. 목록 밖의 변경(씬, 프리팹, 에셋, 다른 도메인 파일)이 있으면 STOP(`이슈 밖 변경: <경로>`)이다.
4. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 적는다(「끝날 때」 모양).
5. 목록의 파일만 경로를 하나씩 `git add`한다. `git add -A`나 `git add .`는 쓰지 않는다.
6. 커밋한다. 메시지 첫 줄은 `feat: {기능의 한국어 이름} 이슈 {N} {이슈 제목}` 꼴이다. 예: `feat: 출석 이슈 2 오늘 출석 보상 받기`. 둘째 줄부터 단계별 결과를 한 줄씩 적는다. 대화에 정해진 공동 작성자 줄이 있으면 끝에 붙인다.
7. 푸시는 하지 않는다. 사람이 Play로 확인한 뒤 푸시한다.

| STOP 조건 | stop_reason 예 |
| --- | --- |
| 커밋 전 테스트가 실패하거나 개수가 맞지 않는다 | `커밋 전 테스트 47개 통과(48개 기대)` |
| 이슈 밖 변경이 있다 | `이슈 밖 변경: Assets/00_Scene/GameScene.unity` |
| 커밋이 실패한다(훅 등) | `커밋 실패: …` |

## STOP 처리

어느 단계든 STOP이면 이 세션이 다음을 하고 그 이슈를 끝낸다. 사람에게 묻지 않는다.

1. 진행 표시를 한 줄 쓴다. 예: `[Green] STOP(3번 실패)`
2. `docs/features/{기능}/issue-{N}.md` 끝에 「자율 루프 STOP」 절을 적는다. 파일이 없으면(0단계, 1단계 STOP) 제목과 이 절만 있는 파일을 만든다.

   ```markdown
   ## 자율 루프 STOP
   - 날짜: 2026-12-08
   - 단계: Green
   - 이유: 3번 실패: AttendanceTests.받은_칸_수가_7이면_…
   - 지난 단계: 사전 점검 OK, 시나리오 OK, Red OK
   - 마지막 JSON:
     ```json
     { … 그 단계의 JSON 그대로 … }
     ```
   ```

3. 바뀐 파일은 **되돌리지 않고 커밋하지 않은 채** 둔다. 사람이 보고 판단한다.
4. 범위를 돌리는 중이면 뒤 이슈는 돌리지 않는다.
5. `4. Domain`이 바뀐 채 멈추면 Stop 훅(`.claude/hooks/domain-tests.sh`)이 테스트 실패를 알려 올 수 있다. STOP에서 이미 적은 실패와 같으면 그대로 끝낸다. 훅 때문에 코드나 테스트를 고치지 않는다.

## 끝날 때

이슈마다 `issue-{N}.md`의 「자율 루프 결과」 절(커밋에 포함)과 채팅 보고에 같은 내용을 남긴다.

```markdown
## 자율 루프 결과 (2026-12-08)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 기존 테스트 40개 통과 |
| 시나리오 | OK | 8개(정상 3, 경계 3, 예외 2), 이미 동작 1 |
| Red | OK | 새 8개: 구현 없음 6, 아직 안 함 1, 이미 동작 1 |
| Green | OK | 2번째 시도, 실패 7 → 0 |
| 검증 | OK | EditMode 충족 3 / Play 미확인 2 |
| Refactor | OK | 2/2 고침 |
| 커밋 | OK | a1b2c3d |

### 사람이 할 일
- 「Play로 확인」 완료 조건
  - [ ] Given 출석 창이 열린 상태, When 오늘 칸을 누르면, Then 보상을 받는다.
- 화면 연결: 아직 `NotImplementedException`인 stub(`remaining_stubs`)과 씬·프리팹 Inspector 연결
- 기획 에셋 만들기(`human_assets`)
- 검증이 제안한 시나리오(`suggested_scenarios`)
- Refactor가 알리기만 한 것(`info_only`)
```

범위를 돌렸으면 채팅 보고 끝에 이슈별 한 줄 요약(`attendance 이슈 2 OK a1b2c3d`, `attendance 이슈 3 STOP Green(3번 실패)`)과, 아직 돌리지 않은 이슈 번호를 기능 이름과 함께 적는다.
