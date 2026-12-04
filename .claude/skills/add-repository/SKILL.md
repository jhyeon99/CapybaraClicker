---
name: add-repository
description: 이 프로젝트에서 값을 PlayerPrefs에 저장하는 저장소(Repository)를 새로 만들 때 쓴다. "이 값도 저장되게 해 줘", "껐다 켜도 남게 해 줘", "레벨 저장소 만들어 줘" 같은 요청에도 쓴다.
---

# add-repository

Manager가 들고 있는 값을 저장 약속(`I<이름>Repository`)과 PlayerPrefs 구현으로 나눠 저장한다. Manager는 「언제」 저장하고 읽을지만, 저장소는 「어디에 어떻게」 저장할지만 정한다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/Outgame/Currency/4.Domain/ICurrencyRepository.cs`: 약속의 기준. 저장 방법이 나오지 않는다.
- `Assets/01_Script/Outgame/Currency/5.Repository/PlayerPrefsCurrencyRepository.cs`: 구현의 기준. 키 만들기, 문화권 고정, 기본값 처리.
- `Assets/01_Script/Outgame/Currency/3.Manager/CurrencyManager.cs`: 연결의 기준. 약속 필드, 만드는 한 줄, 시작할 때 불러오기, 바뀔 때 저장.

## 작업 순서

1. 저장할 값과, 그 값을 들고 있는 Manager를 확인한다.
2. 약속(`I<이름>Repository`)의 메서드와 매개변수를 먼저 보고하고 승인을 받는다. 승인 전에는 파일을 만들지 않는다.
3. 약속에 PlayerPrefs나 키 같은 저장 방법이 들어가야 하는 요청이면 만들지 말고 멈춰서 이유를 보고한다.
4. 승인 뒤 약속은 그 기능 폴더의 `4.Domain`에, PlayerPrefs 구현(`PlayerPrefs<이름>Repository`)은 `5.Repository`에 만든다. 폴더가 없으면 이 번호 이름으로 Unity에서 만든다.
5. Manager에 연결하라는 요청이 있으면, 약속 타입의 필드로 들고 구현 클래스 이름은 그 필드를 만드는 한 줄에만 쓴다. 요청이 없으면 Manager를 고치지 않는다.
6. 검사한다.
   - 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` (pre-commit 훅과 같은 명령). 오류가 나면 새 파일의 서식을 고치고 다시 돌린다.
   - Unity CLI나 Unity Editor 연결(unity-editor-mcp)이 있으면 스크립트를 다시 컴파일하고 Console에 새 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.
   - 컴파일하며 Unity가 만든 `.meta`는 스크립트와 함께 둔다.
7. 만든 파일과, Play Mode에서 껐다 켜며 확인할 것을 보고한다.

## 구현 규칙

- 약속에는 저장 방법(PlayerPrefs, 키, 글자 바꾸기)을 쓰지 않는다. 메서드 이름과 매개변수, 주석 모두 해당한다.
- 구현은 MonoBehaviour가 아닌 일반 클래스로 만든다.
- 키는 메서드 하나에서 만든다. 다른 메서드에서 키 글자를 직접 쓰지 않는다.
- 저장값이 없거나 읽을 수 없으면 정해 둔 기본값을 돌려준다. 기본값은 약속의 주석에도 적는다.
- 숫자를 글자로 바꿀 때는 기기 언어와 상관없이 같은 글자가 되게 한다(쓰기와 읽기 모두 같은 문화권 설정으로).
- 씬과 프리팹은 건드리지 않는다.
- 이 외의 코드 규칙(이름, 중괄호, private 표기, 한국어 주석)은 `CLAUDE.md`를 따른다.

## 확인 항목

- 약속에 저장 방법이 나오지 않는가
- Manager에 PlayerPrefs와 키가 나오지 않는가
- 저장값을 지운 뒤 처음 실행해도 기본값으로 시작하는가
- 껐다 켜서 값이 남는지 Unity에서 사람이 확인할 것을 따로 적었는가
