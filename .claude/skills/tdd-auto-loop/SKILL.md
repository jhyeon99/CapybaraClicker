---
name: tdd-auto-loop
description: issues.md의 이슈를 사람에게 묻지 않고 시나리오 → Red → Green → 화면 연결 → Play 확인 → 완료 조건 검증 → Refactor → 커밋까지 끝낼 때 쓴다. `/tdd-auto-loop 2`처럼 번호 하나, `/tdd-auto-loop 2-5`처럼 범위를 준다. 단계마다 서브에이전트를 따로 띄우고 JSON으로 결과를 받으며, 정해 둔 조건에 걸리면 이유를 issue-{N}.md에 적고 멈춘다.
---

# TDD 자율 루프 (tdd-auto-loop)

이슈 하나를 손으로 만들 때의 순서(시나리오 → Red → Green → 화면 연결 → Play 확인 → 완료 조건 검증 → Refactor → 커밋)를 사람에게 묻지 않고 끝까지 도는 루프다. 화면 연결과 Play 확인도 Unity CLI로 루프가 직접 한다. 사람은 루프가 끝난 뒤 결과만 본다.

입력: 이슈 번호 (`$ARGUMENTS`)
- `/tdd-auto-loop 2`: 이슈 2 하나
- `/tdd-auto-loop 2-5`: 2, 3, 4, 5를 한 이슈씩 차례로 돌린다. 한 이슈가 STOP이면 거기서 끝내고 뒤 이슈는 시작하지 않는다.
- 숫자도 `a-b`(a ≤ b)도 아니면 사용법을 한 줄 알리고 끝낸다.

## 지켜야 할 것

- **이 세션(오케스트레이터)은 코드 본문을 보지 않는다.** `Assets/` 아래 `.cs` 파일을 Read·cat·grep으로 열지 않는다. 코드는 서브에이전트만 읽고 쓴다. 이 세션이 읽는 것은 서브에이전트가 돌려준 JSON, `issues.md`, `issue-{N}.md`, `git status`·`git diff --stat`·`git hash-object`의 출력뿐이다.
- **단계마다 서브에이전트를 따로 띄운다.** Agent(Task) 도구로 한 단계에 한 서브에이전트다. 앞 단계의 서브에이전트를 이어 쓰지 않는다.
- **완료 조건 검증은 Green을 한 서브에이전트가 하지 않는다.** 검증은 반드시 `ac-verifier` 에이전트로 새로 띄운다.
- **사람에게 묻지 않는다.** 루프 도중 AskUserQuestion을 쓰지 않는다. 모호하면 추측하지 않고 STOP한다.
- **서브에이전트의 말보다 파일을 믿는다.** 「테스트는 고치지 않았다」, 「칸을 채웠다」 같은 답은 지문(`git hash-object`)과 다시 읽기(`component get_fields`)로 확인한다.
- 이슈와 `prd.md`에 없는 동작을 더하지 않는다(`CLAUDE.md`). `spec.md`, `prd.md`, `issues.md`, `CLAUDE.md`, `.claude/rules/`는 고치지 않는다.
- 진행은 단계마다 한 줄로 쓴다: `[이슈 2][Red] OK`, `[이슈 2][Green] RETRY(2/3)`, `[이슈 2][Green] STOP(3번 실패)`. 그 밖의 중간 설명은 쓰지 않는다.

## 자율 모드 문구

모든 서브에이전트 요청의 끝에 아래 세 줄을 그대로 붙인다.

```
[자율 모드]
- 하위 Skill이 사람의 승인을 기다리는 곳(시그니처 승인, 시나리오 승인, 리팩터 목록 승인 등)은 승인된 것으로 보고 스스로 통과한다.
- 묻지 마라. 모호하면 STOP, 추측 금지. STOP이면 status를 "STOP"으로, stop_reason에 이유를 한 문장으로 적는다.
- 출력은 아래에 정한 JSON 한 블록(```json ... ```)만 쓴다. 그 밖의 글은 쓰지 않는다.
```

## JSON 받기와 다시 하기

- 단계마다 아래에 정한 JSON 모양(키와 값의 종류)을 서브에이전트 요청에 예시값째 붙인다. 모양을 바꾸지 않는다.
- 모든 JSON은 `step`, `issue`, `status`(`"OK"` 또는 `"STOP"`), `stop_reason`(OK면 `null`)을 가진다.
- 받은 답에서 JSON 블록을 꺼내 파싱하고 키를 확인한다.
  - 모양이 틀리면(블록이 없다, 파싱이 안 된다, 키가 빠졌다) **그 단계를 한 번만** 새 서브에이전트로 다시 한다. 또 틀리면 STOP(「JSON 모양이 두 번 틀렸다」).
  - Green만 따로 최대 3번까지 다시 한다(3단계).
- `status`가 `"STOP"`이면 그 `stop_reason`으로 STOP한다.

## 0. 사전 점검

이슈마다 시작할 때 이 세션이 직접 확인한다. 하나라도 어긋나면 STOP한다(아직 `issue-{N}.md`가 없으면 STOP 기록은 화면 보고로만 남긴다).

1. 기능 폴더: `docs/features/*/issues.md`가 하나뿐이면 그 폴더가 `{기능}`이다. 여럿이면 STOP(「기능 폴더가 여럿」).
2. `issues.md`에 「이슈 N.」 절이 있고, 그 안에 「완료 조건 (EditMode 테스트)」와 「완료 조건 (Play로 확인)」 두 절이 있다.
3. 앞 이슈가 끝났다: N > 1이면 `git log --oneline`에 「출석 이슈 N-1」 같은 앞 이슈 커밋이 있거나 `issue-{N-1}.md`에 「자율 루프 결과」 절이 있다. 이슈는 앞 이슈의 결과물 위에 쌓기 때문이다.
4. `issue-{N}.md`에 「자율 루프 STOP」 절이 남아 있지 않다. 남아 있으면 사람이 아직 읽지 않은 것이다.
5. `git status --porcelain`에 커밋하지 않은 변경이 없다. 씬을 저장할 때 Unity가 바꾸는 글꼴 에셋 두 개(`Assets/06_Font/LilitaOne SDF.asset`, `Assets/06_Font/ONE-Mobile-POP SDF.asset`)는 커밋에 넣지 않으므로 이 검사에서도 뺀다.
6. 필요한 Skill과 에이전트가 있다: `.claude/skills/`의 `test-scenarios`, `tdd-red`, `tdd-green`, `tdd-refactor`와 `.claude/agents/ac-verifier.md`.
7. Unity: `unity status`에서 이 프로젝트 경로의 Editor가 `ready`다. 이어서 `unity command --query playmode`, `--query set_field`, `--query eval`, `--query capture`로 아래 단계에서 쓰는 명령이 있는지 본다. 없으면 STOP(「Unity CLI 명령 없음: …」).

통과하면 `[이슈 N][점검] OK`를 쓴다.

## 1. 시나리오 (`test-scenarios`)

서브에이전트 요청: 「`/test-scenarios N`의 절차대로 `docs/features/{기능}/issue-{N}.md`를 만들어라. 시그니처 승인과 시나리오 승인은 스스로 통과한다. `issue-{N}.md`가 이미 있으면 덮어쓰지 않고 그 시그니처와 시나리오를 승인된 것으로 쓴다. 이미 있는 코드가 그 시나리오를 만족할 것으로 보이면 그 시나리오에 「이미 동작」 표시를 하고 근거(클래스와 메서드 이름)를 적는다. 구현 코드와 테스트 코드는 쓰지 않는다.」

```json
{
  "step": "scenarios",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "doc": "docs/features/attendance/issue-2.md",
  "editmode_conditions": 6,
  "scenario_count": 8,
  "already_working": ["S3"],
  "play_conditions": 4,
  "new_files": ["Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs"],
  "changed_files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"]
}
```

STOP 조건:
- `editmode_conditions`가 1 이상인데 `scenario_count`가 5보다 적다(「시나리오가 5개보다 적다」).
- 시그니처나 실패 동작이 이슈·`prd.md`와 어긋나 하나로 정할 수 없다.

`editmode_conditions`가 0이면(이슈에 EditMode 완료 조건이 「없다」) Red와 Green을 건너뛰고 4단계(화면 연결)로 간다. 진행 줄은 `[이슈 N][Red] SKIP(EditMode 완료 조건 없음)`, `[이슈 N][Green] SKIP`이다.

## 2. Red (`tdd-red`)

서브에이전트 요청: 「`/tdd-red N`의 절차대로 `issue-{N}.md`의 시나리오를 EditMode 테스트로 만들고 실행해라. 구현 코드는 컴파일에 필요한 빈 껍데기(시그니처만, 본문은 `throw new NotImplementedException()` 또는 기본값)까지만 쓴다. 테스트마다 결과와 실패 이유를 아래 셋 가운데 하나로 나눈다.
- `not_implemented`: 구현이 없어서 실패한다(`NotImplementedException`, 빈 껍데기의 기본값).
- `behavior_missing`: 있는 코드가 아직 그 일을 하지 않아서 실패한다(규칙이 코드에 없다, 기존 메서드가 다른 값을 낸다, 기존 메서드가 예외를 던진다).
- `other`: 그 밖(컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert, 테스트끼리 간섭).
처음부터 통과한 테스트는 `passed`로 적고, 시나리오에 「이미 동작」 표시가 있는지 함께 적는다.」

```json
{
  "step": "red",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "test_files": ["Assets/01_Script/Tests/Editor/Attendance/AttendanceClaimTests.cs"],
  "stub_files": ["Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs"],
  "compile_errors": 0,
  "tests": [
    { "scenario": "S1", "name": "TryClaim_FirstDay_ChecksDayOne", "result": "failed", "reason": "not_implemented" },
    { "scenario": "S2", "name": "Load_AfterClaim_KeepsDate", "result": "failed", "reason": "behavior_missing" },
    { "scenario": "S3", "name": "ClaimableDay_AfterSix_IsSeven", "result": "passed", "reason": null, "marked_already_working": true }
  ],
  "counts": { "not_implemented": 1, "behavior_missing": 1, "other": 0, "passed_marked": 1, "passed_unmarked": 0 }
}
```

이 세션이 확인할 것:
- `counts.other`가 0이다. 하나라도 있으면 STOP(「Red가 그 밖의 이유로 실패: 테스트 이름」).
- `counts.passed_unmarked`가 0이다. 「이미 동작」 표시가 없는데 처음부터 통과한 테스트가 있으면 STOP.
- `compile_errors`가 0이다.
- 시나리오 수와 `tests` 수가 같다. 다르면 STOP(「시나리오와 테스트 수가 다르다」).

**테스트 지문 남기기**: Red가 OK면 `test_files`의 파일마다 `git hash-object <파일>`을 구해 기억해 둔다. Green과 Refactor 뒤에 비교한다.

## 3. Green (`tdd-green`, 최대 3번)

서브에이전트 요청: 「`/tdd-green N`의 절차대로 Red 테스트가 모두 통과하도록 구현해라. 테스트 파일(아래 목록)은 고치지 마라. 테스트를 고쳐야만 통과한다고 판단되면 고치지 말고 STOP하라. EditMode 테스트 전체(앞 이슈 포함)를 돌리고, Console의 컴파일 오류와 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 결과를 적어라.」 두 번째부터는 앞 시도의 `failed_tests`를 요청에 붙인다.

```json
{
  "step": "green",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "attempt": 1,
  "changed_files": [
    "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs",
    "Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs"
  ],
  "compile_errors": 0,
  "tests": { "total": 48, "passed": 48, "failed": 0 },
  "failed_tests": [],
  "lint": "pass"
}
```

이 세션이 확인할 것:
- 시도가 끝날 때마다 테스트 지문을 다시 구해 Red 때와 비교한다. 하나라도 다르면 바로 STOP(「Green이 테스트 파일을 고쳤다: 파일」). 다시 하지 않는다.
- `status`가 `"STOP"`이고 이유가 테스트를 고쳐야 한다는 것이면 바로 STOP.
- `tests.failed` > 0, `compile_errors` > 0, `lint`가 `"fail"`이면 그 시도는 실패다. `[이슈 N][Green] RETRY(k/3)`을 쓰고 새 서브에이전트로 다시 한다. 3번째도 실패면 STOP(「Green 3번 실패: 남은 실패 테스트」).

## 4. 화면 연결

서브에이전트 요청: 「Green이 만든 코드(아래 `changed_files`)를 `issue-{N}.md`의 Play 완료 조건이 동작하도록 씬과 프리팹에 이어라. 버튼 이벤트, 비어 있는 Inspector 칸, 붙여야 할 컴포넌트까지 한다. 제공 프리팹과 자식 이름을 그대로 쓰고 UI를 코드로 새로 만들지 않는다. 칸은 `unity command component set_field`로 채우고, 씬은 `unity command scene save`, 프리팹은 `unity command prefab save_contents`로 저장한다. 채운 칸은 `unity command component get_fields`로 다시 읽어 값이 비어 있지 않은지 확인한다. 이을 것이 없으면 `wired`를 비워 OK로 낸다. Play 확인에 필요한 데이터 에셋(예: 보상 표)이 없어 사람이 Editor에서 만들어야 하면 STOP하라.」

```json
{
  "step": "wire",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "wired": [
    {
      "target": "Assets/02_Prefab/UI/UI_AttendancePopup.prefab",
      "object": "UI_AttendancePopup/ClaimButton",
      "component": "UnityEngine.UI.Button",
      "field": "onClick",
      "value": "UI_AttendancePopup.OnClickClaim",
      "reread": "UI_AttendancePopup.OnClickClaim"
    }
  ],
  "added_components": [],
  "saved": ["Assets/02_Prefab/UI/UI_AttendancePopup.prefab"],
  "empty_fields": []
}
```

STOP 조건:
- `empty_fields`가 비어 있지 않다, 또는 `wired` 가운데 `reread`가 비었거나 `null`이다(「화면 연결 뒤 칸이 비어 있다」).
- `git status`에 `saved`에 없는 씬·프리팹이 바뀌어 있다(「요청 밖 에셋 변경」). 글꼴 에셋 두 개는 뺀다.

## 5. Play 확인

서브에이전트 요청: 「`issue-{N}.md`(없으면 `issues.md` 이슈 N)의 「Play로 확인」 완료 조건마다 볼 순서를 정하고 차례로 확인해라.
- 날짜나 저장값이 필요한 조건은 기기 시계를 바꾸지 않는다. Play를 켜기 전에 `unity command script eval`로 PlayerPrefs 값(예: 마지막 수령 날짜를 어제로)을 바꿔 두고, 바꾼 값을 다시 읽어 확인한다. 키 이름은 저장소 코드에서 찾는다.
- 시험 계정은 `loop-issue{N}@capy.dev` / `capy1234`처럼 이슈마다 새 이메일을 쓴다. 조건이 「새 계정」이 아니면 그 조건이 요구하는 상태를 PlayerPrefs로 만들어 둔다.
- `unity command editor.playmode start`로 Play를 켠다. `LoginScene`에서 시작하면 로그인 화면의 입력 칸에 시험 계정을 넣고 로그인 버튼의 onClick을 불러 `SampleScene`으로 들어가는 것부터 한다.
- 버튼은 `unity command script eval`로 그 Button의 `onClick.Invoke()`를 불러 누른다. 화면의 글(TMP_Text.text), 켜짐(activeInHierarchy), 버튼 interactable, 재화 값도 script eval로 읽는다.
- 조건마다 `unity command console get`으로 오류와 경고를 읽고, `unity command capture game_view`로 Game 화면을 `docs/features/{기능}/play/issue-{N}-{조건 번호}.png`에 남긴다.
- 에셋을 일부러 깨뜨리는 조건(예: 보상 표 줄 수 줄이기)은 확인한 뒤 반드시 되돌리고, 되돌린 것을 `git status`로 확인한다.
- 끝나면 `unity command editor.playmode stop`으로 Play를 끈다. 중간에 실패해도 끈다.」

```json
{
  "step": "play",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "account": "loop-issue2@capy.dev",
  "conditions": [
    {
      "id": 1,
      "text": "보상 수령을 누르면 골드가 100 늘고 1일차에 체크가 생긴다",
      "setup": ["PlayerPrefs 비움(새 계정)"],
      "actions": ["로그인", "AttendanceButton onClick", "ClaimButton onClick"],
      "expected": "Gold +100, Slot1/Check 켜짐, ClaimButton.interactable=false",
      "observed": "Gold 0→100, Slot1/Check 켜짐, ClaimButton.interactable=false",
      "result": "pass",
      "console_errors": [],
      "console_warnings": [],
      "capture": "docs/features/attendance/play/issue-2-1.png"
    }
  ],
  "playmode_stopped": true,
  "restored_assets": []
}
```

STOP 조건:
- 어느 조건이든 `result`가 `"fail"`이다(「Play 확인에서 기대한 값이 나오지 않았다: 조건 번호」).
- 어느 조건이든 `console_errors`가 비어 있지 않다. 단, 완료 조건이 그 오류(예외)를 기대한다고 적은 조건은 뺀다.
- `console_warnings`에 완료 조건이 기대하지 않은 경고가 있다.
- `conditions` 수가 Play 완료 조건 수와 다르다, `capture` 파일이 없다, `playmode_stopped`가 `false`다.

## 6. 완료 조건 검증 (`ac-verifier` 에이전트)

`subagent_type: "ac-verifier"`로 띄운다. Green을 한 서브에이전트에 맡기지 않는다.

요청: 「이슈 N의 완료 조건(EditMode와 Play 둘 다, 공통 완료 조건 포함)이 모두 충족됐는지 검증해라. EditMode 조건은 테스트 코드와 실행 결과로, Play 조건은 아래 Play 확인 JSON과 캡처로 근거를 댄다. 빠진 조건이나 테스트가 조건을 제대로 확인하지 않는 곳을 찾아라. 코드는 고치지 마라.」 5단계 JSON을 요청에 붙인다.

```json
{
  "step": "verify",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "criteria": [
    { "id": "E1", "kind": "editmode", "text": "Given 0칸·받은 적 없음, When 오늘 받는다, Then 1칸·마지막 수령 오늘", "met": true, "evidence": "AttendanceClaimTests.TryClaim_FirstDay_ChecksDayOne" },
    { "id": "P1", "kind": "play", "text": "보상 수령을 누르면 골드가 100 는다", "met": true, "evidence": "docs/features/attendance/play/issue-2-1.png" }
  ],
  "missing": []
}
```

STOP 조건: `met`가 `false`인 조건이 있거나 `missing`이 비어 있지 않다(「완료 조건이 충족되지 않았다: 조건 id」). 루프는 빠진 곳을 스스로 고르거나 메우지 않는다.

## 7. Refactor (`tdd-refactor`)

서브에이전트 요청: 「`/tdd-refactor N`의 절차대로 이번 이슈에서 바뀐 코드(아래 목록)를 정리해라. 리팩터 목록 승인은 스스로 통과하되, 동작을 바꾸는 항목과 이번 이슈 밖 파일은 건너뛰고 `skipped`에 적어라. 끝나면 EditMode 테스트 전체, Console 컴파일 오류, `dotnet format` 검사를 다시 돌려라.」

```json
{
  "step": "refactor",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "applied": ["ClaimAttendanceUseCase.Execute의 중복 저장 호출 합치기"],
  "skipped": [],
  "changed_files": ["Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs"],
  "compile_errors": 0,
  "tests": { "total": 48, "passed": 48, "failed": 0 },
  "lint": "pass"
}
```

STOP 조건: `tests.failed` > 0, `compile_errors` > 0, `lint`가 `"fail"`이다(「리팩터 뒤 테스트가 깨졌다」). 테스트 파일이 바뀌었으면(지문 비교) 테스트 수가 Red 때보다 줄지 않았는지 보고, 줄었으면 STOP.

## 8. 커밋

이 세션이 직접 한다.

1. 「자율 루프 결과」 절을 `issue-{N}.md` 끝에 붙인다(아래 「끝날 때」 모양).
2. 이번 이슈의 파일만 `git add`한다: 1~7단계 JSON의 `new_files`·`test_files`·`stub_files`·`changed_files`·`saved`, 그 `.meta` 파일, `issue-{N}.md`, `docs/features/{기능}/play/issue-{N}-*.png`. `git add -A`나 `git add .`는 쓰지 않는다. 글꼴 에셋 두 개는 넣지 않는다.
3. `git status --porcelain`에 글꼴 에셋 말고 남은 변경이 있으면 STOP(「커밋 밖에 남은 변경: 파일」).
4. 메시지는 `feat: 출석 이슈 N {이슈 제목}` 꼴로 쓰고 끝에 `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`를 붙인다. 훅을 건너뛰지 않는다(`--no-verify` 금지). Stop 훅이나 커밋 훅이 실패하면 STOP.
5. `[이슈 N][커밋] OK <짧은 해시>`를 쓰고 다음 이슈의 0단계로 간다.

## STOP 처리

STOP이면 그 자리에서 루프 전체를 끝낸다. 사람에게 묻지 않는다.

1. Play가 켜져 있으면 `unity command editor.playmode stop`으로 끈다.
2. `issue-{N}.md` 끝에 아래 절을 붙인다(파일이 없으면 화면 보고로만 남긴다).

   ```markdown
   ## 자율 루프 STOP

   - 일시: 2026-12-08 15:20
   - 단계: Green (3/3)
   - 이유: Green 3번 실패. 남은 실패 테스트 `TryClaim_SeventhDay_ResetsCycle`
   - 마지막 JSON: (그 단계의 JSON 그대로)
   - 지금까지 끝난 단계: 시나리오 OK, Red OK
   - 커밋하지 않은 변경: (git status --porcelain 출력)
   ```

3. 커밋하지 않는다. 되돌리지도 않는다. 사람이 이유를 읽고 다음 일을 정한다.
4. 진행 줄 `[이슈 N][단계] STOP(이유)`를 쓰고 「끝날 때」 보고로 간다.

## 끝날 때

이슈마다 `issue-{N}.md`의 「자율 루프 결과」 절과 마지막 화면 보고에 같은 내용을 남긴다.

```markdown
## 자율 루프 결과

| 단계 | 결과 | 비고 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 8개, 이미 동작 1개 |
| Red | OK | not_implemented 6, behavior_missing 1, 이미 동작 통과 1 |
| Green | OK | 1번째 시도, 48/48 통과 |
| 화면 연결 | OK | ClaimButton.onClick |
| Play 확인 | OK | 4/4 |
| 완료 조건 검증 | OK | 10/10 |
| Refactor | OK | 1건 적용 |
| 커밋 | OK | a1b2c3d |

### Play 확인에서 본 것

| 조건 | 결과 | 본 것 | 캡처 |
| --- | --- | --- | --- |
| 1 | pass | 골드 0→100, 1일차 체크, 버튼 꺼짐 | docs/features/attendance/play/issue-2-1.png |
```

범위를 돌렸으면 마지막 화면 보고에 이슈별 한 줄 요약(OK·STOP과 커밋 해시)을 먼저 쓰고, 그 아래에 사람이 Play로 직접 볼 목록(이슈마다 「Play로 확인」 완료 조건)을 붙인다. 루프는 버튼을 코드로 눌렀으므로 사람이 화면을 눌러야 드러나는 문제(UI 뒤로 클릭이 새는 것 등)는 아직 확인되지 않았다고 적는다.
