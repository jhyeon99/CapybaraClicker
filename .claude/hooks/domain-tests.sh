#!/bin/bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 실패하면 종료 코드 2로 끝내 Claude가 이어서 알리게 한다. jq 없이 grep, sed만 쓴다.

# 1단계: 훅 입력(stdin)에서 stop_hook_active가 true이면 같은 실패로 계속 막히지 않게 바로 끝낸다
input=$(cat)
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2단계: 프로젝트 루트로 이동한다
project_dir="${CLAUDE_PROJECT_DIR:-$(cd "$(dirname "$0")/../.." && pwd)}"
cd "$project_dir" || exit 0

# 3단계: 커밋하지 않은 변경(추적 안 하는 새 파일 포함)에 4.Domain 파일이 없으면 아무것도 하지 않는다
if ! git status --porcelain --untracked-files=all 2>/dev/null \
    | grep -Eq 'Assets/01_Script/(.*/)?4\.Domain/'; then
    exit 0
fi

# 4단계: unity 명령이 없으면 검사할 수 없으니 막지 않고 알리기만 한다
if ! command -v unity >/dev/null 2>&1; then
    echo "domain-tests: unity 명령을 찾을 수 없어 4.Domain 검사를 건너뜁니다." >&2
    exit 1
fi

export UNITY_NO_AGENT_HINTS=1
compile_err=$(mktemp)
test_out=$(mktemp)
test_err=$(mktemp)
trap 'rm -f "$compile_err" "$test_out" "$test_err"' EXIT

# 5단계: 컴파일한다. 6은 컴파일 오류, 그 밖의 실패는 Editor에 닿지 못한 것이다
unity recompile --no-banner --project-path "$project_dir" >/dev/null 2>"$compile_err"
code=$?
if [ "$code" -eq 6 ]; then
    {
        echo "4.Domain을 고친 뒤 컴파일 오류가 있습니다:"
        cat "$compile_err"
        echo "테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."
    } >&2
    exit 2
elif [ "$code" -ne 0 ]; then
    {
        echo "domain-tests: 컴파일을 확인하지 못했습니다(unity recompile 종료 코드 $code). Editor가 열려 있는지 확인하세요."
        cat "$compile_err"
    } >&2
    exit 1
fi

# 6단계: EditMode 테스트를 돌린다
unity command test run --mode editor --caller plugin --skill unity-cli \
    --project-path "$project_dir" --json >"$test_out" 2>"$test_err"

# 7단계: 결과 JSON이 없으면 테스트를 돌리지 못한 것이다
if ! grep -q '"Summary"' "$test_out"; then
    {
        echo "domain-tests: EditMode 테스트 결과를 받지 못했습니다."
        cat "$test_out" "$test_err"
    } >&2
    exit 1
fi

# 8단계: 실패한 테스트가 없으면 통과다
failed=$(sed -E 's/.*"Summary":\{[^}]*"Failed":([0-9]+).*/\1/' "$test_out" | head -n 1)
if [ "$failed" = "0" ] && ! grep -Eq '"Status":"(Failed|Error)"' "$test_out"; then
    exit 0
fi

# 9단계: 실패한 테스트마다 이름과 메시지를 stderr에 적는다
{
    echo "4.Domain을 고친 뒤 EditMode 테스트가 실패했습니다:"
    sed 's/{"FullName"/\n&/g' "$test_out" \
        | grep -E '"Status":"(Failed|Error)"' \
        | sed -E 's/^\{"FullName":"(([^"\]|\.)*)".*"Message":"(([^"\]|\.)*)".*/- \1: \3/; s/^\{"FullName":"(([^"\]|\.)*)".*/- \1/' \
        | sed 's/\n/ /g; s/\\"/"/g'
    echo "테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."
} >&2
exit 2
