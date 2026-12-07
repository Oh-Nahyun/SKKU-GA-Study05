#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 변경에 Assets/01_Script 아래 4.Domain 파일이 있으면
# 스크립트를 다시 컴파일하고 EditMode 테스트를 돌려, 실패하면 종료 코드 2로 멈추게 한다.
# jq 없이 git, grep, sed, awk, unity CLI만 쓴다.

Reminder="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 훅 입력(JSON)을 읽는다.
input=$(cat)

# 이미 이 훅 때문에 다시 이어진 상태면 같은 실패로 계속 막히지 않도록 바로 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 프로젝트 루트에서 실행한다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 커밋하지 않은 변경(추적 안 하는 파일 포함)에 4.Domain 폴더의 파일이 없으면 아무것도 하지 않는다.
if ! git status --porcelain -uall -- Assets/01_Script 2>/dev/null | grep -Eq '/4\. ?Domain/'; then
    exit 0
fi

# 스크립트를 다시 컴파일한다.
compile_out=$(unity recompile --json --no-banner --non-interactive 2>&1 | tr -d '\r')
compile_status=${PIPESTATUS[0]}

# 명령이 실패했거나 컴파일 실패가 보고되면 오류를 적고 멈춘다.
if [ "$compile_status" -ne 0 ] || printf '%s\n' "$compile_out" | grep -Eq '"(failed|compilationFailed)"[[:space:]]*:[[:space:]]*true'; then
    errors=$(printf '%s\n' "$compile_out" | sed -n '/"errors"[[:space:]]*:[[:space:]]*\[/,/\]/p' | sed '1d;$d')
    {
        echo "4.Domain 변경 뒤 컴파일에 실패했다."
        if [ -n "$errors" ]; then
            printf '%s\n' "$errors"
        else
            printf '%s\n' "$compile_out"
        fi
        echo "$Reminder"
    } >&2
    exit 2
fi

# EditMode 테스트를 돌린다.
test_out=$(unity command test run --mode editor --result-only --no-banner --non-interactive --timeout 600 2>&1 | tr -d '\r')
test_status=${PIPESTATUS[0]}

# 결과에서 상태가 Failed인 테스트의 이름과 메시지를 모은다. 결과는 fullName, status, message 순서로 나온다.
failures=$(printf '%s\n' "$test_out" | awk '
    /"fullName"[[:space:]]*:/ { name = $0; sub(/^[^:]*:[[:space:]]*"/, "", name); sub(/",?[[:space:]]*$/, "", name) }
    /"status"[[:space:]]*:/   { state = $0; sub(/^[^:]*:[[:space:]]*"/, "", state); sub(/",?[[:space:]]*$/, "", state) }
    /"message"[[:space:]]*:/  {
        message = $0; sub(/^[^:]*:[[:space:]]*/, "", message); sub(/,[[:space:]]*$/, "", message)
        if (state == "Failed") { print "- " name ": " message }
    }')

# 실패한 테스트가 있으면 이름과 메시지를 적고 멈춘다.
if [ -n "$failures" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트가 실패했다."
        printf '%s\n' "$failures"
        echo "$Reminder"
    } >&2
    exit 2
fi

# 결과 목록을 받지 못했으면 테스트를 돌리지 못한 것으로 보고 멈춘다.
if [ "$test_status" -ne 0 ] || ! printf '%s\n' "$test_out" | grep -q '"fullName"'; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트를 실행하지 못했다."
        printf '%s\n' "$test_out"
        echo "$Reminder"
    } >&2
    exit 2
fi

# 컴파일과 테스트가 모두 통과했다.
exit 0
