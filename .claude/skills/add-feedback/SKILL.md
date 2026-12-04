---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예 - 피드백 추가, 타격 시 화면 흔들기, 데미지 숫자 띄우기, 맞을 때 파티클·효과음 같은 연출 추가.
---

# add-feedback

카피바라가 맞을 때 재생되는 연출(피드백)을 `IFeedback` 구현체 하나로 추가한다.

## 먼저 읽을 것

- `CLAUDE.md`: 코드 규칙, 주석 규칙, 범위
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`: 약속은 `void Play(ClickInfo clickInfo)` 하나다.
- `Assets/01_Script/Ingame/Click/ClickInfo.cs`: `Damage`, `HitPosition`(월드 좌표), `ClickType`(`Manul`, `Auto`)을 담는다.
- `Assets/01_Script/Ingame/Capybara/Capybara.cs`: `Awake`에서 `GetComponentsInChildren<IFeedback>()`로 피드백을 모으고, `Hit`에서 `ClickInfo`를 만들어 모두에게 `Play`를 부른다.
- 같은 폴더의 기존 피드백: `ScaleFeedback`, `FlashFeedback`(DOTween 사용 예), `SoundFeedback`

## 작업 순서

1. `Play(ClickInfo clickInfo)`의 매개변수로 새 연출에 필요한 값이 충분한지, 그 밖에 필요한 참조(SpriteRenderer, Camera, 프리팹 등)와 조절값(세기, 시간 등)이 무엇인지 정리한다.
2. 연출을 만들려면 `Capybara`, `IFeedback`, `ClickInfo`, `UpgradeManager`·`CurrencyManager`나 기존 피드백을 바꿔야 한다면, 파일을 만들기 전에 멈추고 무엇을 왜 바꿔야 하는지 사용자에게 알린다.
3. `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 파일 하나만 만든다. 클래스 이름은 `<이름>Feedback`이고 `MonoBehaviour, IFeedback`을 구현한다.
4. 검사한다.
   - 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` (pre-commit 훅과 같은 명령). 오류가 나면 새 파일의 서식을 고치고 다시 돌린다.
   - Unity CLI나 Unity Editor 연결(unity-editor-mcp)이 있으면 스크립트를 다시 컴파일하고 Console에 새 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.
   - 컴파일하며 Unity가 만든 `<이름>Feedback.cs.meta`는 스크립트와 함께 둔다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백·`Capybara`·`UpgradeManager`·`CurrencyManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 두고 `[Header]`로 묶는다. 고정된 참조(`GetComponent`, `Camera.main` 등)는 `Awake`에서 한 번 찾아 둔다.
- 같은 대상에 Tween을 다시 시작할 때는 `DOKill()`로 이전 Tween을 끊고, 기준값(원래 크기·색·위치)으로 되돌린 뒤 시작한다. 기준값은 `Awake`에서 저장하거나 고정값을 쓴다.
- 필수 Inspector 칸이나 필수 컴포넌트가 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 검사해 `Debug.LogError("...", this)`로 알리거나, 같은 오브젝트의 컴포넌트라면 `[RequireComponent]`를 쓴다.
- `CLAUDE.md` 규칙을 따른다: 클래스 위 한 줄 한국어 주석, 메서드 안 단계마다 한 줄 주석, Unity 메서드에도 `private`, 중괄호는 새 줄, `Update` 같은 이벤트 메서드에는 함수 호출만 둔다.
- 오브젝트 풀링 등 `CLAUDE.md`의 "만들지 않는 것"에 있는 기능은 넣지 않는다.
- 씬과 프리팹은 건드리지 않는다. 컴포넌트를 붙이고 칸을 채우는 일은 사용자가 Unity Editor에서 한다.

## 보고할 것

- 새로 만든 파일, 그리고 기존 파일을 바꿨는지 여부(바꾸지 않았어야 한다)
- 서식 검사 결과와 Console 확인 여부(확인했는지, 미확인인지)
- 사용자가 Editor에서 할 일
  - 붙일 오브젝트: `Capybara`나 그 자식(예: `Visual`). `Capybara`가 자식까지 찾으므로 이 범위 밖에 붙이면 재생되지 않는다.
  - 연결할 Inspector 칸과 넣을 것
  - Play 모드에서 카피바라를 누르거나 오리가 때릴 때 보여야 하는 동작
