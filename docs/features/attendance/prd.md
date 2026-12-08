# 출석체크 PRD

규칙과 화면의 근거는 확정 스펙(`spec.md`)이다. 3장 기술 결정(ADR-1~7)은 모두 확정했다.

**기능 정의서(`spec-original.md`)와 다르면 이 문서를 따른다.** 정의서와 달라진 곳은 아래와 같다.

- 창 열기: 정의서는 출석 버튼으로만 연다. 이 문서는 `SampleScene`에 들어온 직후 오늘 받을 수 있으면 저절로 한 번 연다(ADR-5).
- 한 바퀴: 정의서는 "7일이 한 바퀴"다. 이 문서는 누적 출석으로, 하루를 빠져도 진행이 초기화되지 않는다. 7일차를 받으면 다음 날 1일차부터 다시 돈다.
- 하루의 기준: 정의서에 없다. 기기 현지 시간의 자정이고 날짜만 비교한다. 현재 시각은 `IClock`으로 받는다(ADR-1, ADR-4).
- 수령: 정의서는 "오늘 받을 칸에서 보상 수령을 누른다"다. 이 문서는 창 아래 `ClaimButton` 하나로 오늘 칸을 받는다. 받아도 창은 닫히지 않는다.
- 체크: 7일차를 받은 당일에는 7칸 모두 받음으로 보인다.
- 보상: 정의서는 "골드나 젬"이다. 칸마다 종류와 금액을 `AttendanceRewardTable.asset`에서 읽고, 표가 7줄이 아니면 시작할 때 예외로 알린다(ADR-2).
- 저장: 정의서에 없다. 계정(이메일)마다 `PlayerPrefs`에 로컬 저장한다(ADR-7).

## 1. 개요

- 목적: 하루에 한 번 출석하면 보상(골드·젬)을 받는 7칸 출석체크를 넣는다. 7칸이 한 바퀴이고 다 돌면 1일차부터 다시 돈다.
- 진입:
  - `SampleScene`에 들어온 직후 오늘 받을 수 있으면 `UI_AttendancePopup`이 저절로 열린다. 이 검사는 씬에 들어올 때 한 번만 한다.
  - 그 밖에는 HUD의 `AttendanceButton`을 눌러 열고 `CloseButton`으로 닫는다.
- 핵심 규칙 (자세한 내용은 `spec.md`):
  - 누적 출석이다. 하루를 빠져도 진행은 초기화되지 않는다.
  - 하루의 기준은 기기 현지 시간의 자정이다. 날짜(`DateTime.Date`)만 비교한다. 현재 시각은 `IClock` 약속으로 받는다.
  - 받은 적이 없거나 `오늘 > 마지막 수령일`일 때만 받는다. 시계를 마지막 수령일보다 이전으로 돌리면 받을 수 없다.
  - 7일차를 받으면 받은 칸 수가 0으로 돌아간다. 받은 당일에는 7칸 모두 받은 상태로 보인다.
  - 창을 열 때와 "보상 수령"을 누를 때 현재 시각으로 다시 판정한다.
  - 보상은 `AttendanceRewardTableSO`(`Assets/07_Data/AttendanceRewardTable.asset`)에서 읽고 `CurrencyManager.Add`로 지급한다.
  - 계정(이메일)마다 `PlayerPrefs`에 저장한다. 받은 칸 수(0~6)와 마지막 수령일(`yyyy-MM-dd`) 두 값이다.
- 성공 기준:
  - Console에 컴파일 오류가 없다.
  - `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
  - EditMode 테스트가 모두 통과한다.
  - 세로 화면(1080×2400)에서 칸 3상태, `ClaimButton`, `MessageText`가 맞게 보인다.

## 2. 사용자 스토리

- 플레이어로서, 오늘 받을 보상이 있으면 게임에 들어오자마자 출석 창으로 알고 싶다.
- 플레이어로서, 출석 버튼을 눌러 7칸의 보상과 지금까지의 진행을 한눈에 보고 싶다.
- 플레이어로서, 오늘 아직 안 받았다면 "보상 수령" 하나로 보상을 받고, 재화가 바로 늘어나길 원한다.
- 플레이어로서, 오늘 이미 받았다면 버튼이 꺼지고 "내일 다시 오세요."를 보고 싶다.
- 플레이어로서, 며칠 쉬어도 진행이 유지되어 다음 칸을 받고 싶다.
- 플레이어로서, 7일차를 받은 다음 날부터 1일차의 새 바퀴가 시작되길 원한다.
- 플레이어로서, 앱을 껐다 켜거나 다른 계정으로 바꿔도 계정별 출석 기록이 유지되길 원한다.
- 기획자로서, 7칸의 보상을 코드 수정 없이 데이터 에셋에서 바꾸고 싶다. 표가 7줄이 아니면 시작할 때 알려 주길 원한다.
- 개발자로서, 현재 시각을 `IClock` 한 곳에서 받아 나중에 서버 시간으로 바꿀 때 고칠 곳을 줄이고 싶다.

## 3. 기술 결정 (ADR)

`spec.md`에는 「기술 결정 TODO」 장이 없다. 아래 일곱 개는 `spec.md`가 정하지 않았거나, 정한 내용이 `.claude/rules/outgame.md`와 부딪혀 사람이 다시 정해야 하는 구조 결정이다. 각 ADR의 상태는 **확정**, **일부 확정**, **TODO** 셋 중 하나다.

### ADR-1: 시각 구현(`SystemClock`)의 계층과 생성 주체

상태: 확정

- 관련 위치: `spec.md` 「출석 규칙」의 하루의 기준, 「구조」(`SystemClock`을 `5.Repository`에 둔다)
- Context: `spec.md`는 `SystemClock`을 `5.Repository`에 두었지만, `outgame.md`는 `5.Repository`를 "저장 약속을 구현해 어디에 어떻게 저장할지만 맡는다"로 정의한다. 시계는 저장하지 않는다.
- Decision: `IClock`과 `SystemClock`을 모두 `Outgame/Attendance/4.Domain`에 둔다. `SystemClock`은 `DateTime.Now`를 돌려주는 순수 .NET 코드다. `AttendanceManager.OnAwake`에서 `new SystemClock()`으로 만든다.
- Alternatives:
  - `5.Repository`(spec 그대로): 저장소 계층의 정의와 부딪힌다.
  - `Core/Time` 공용: 시간을 쓰는 도메인이 출석 하나뿐이라 지금은 이르다.
- Consequences: `spec.md` 「구조」의 `SystemClock` 자리를 `4.Domain`으로 고친다. 서버 시간으로 바꿀 때는 `OnAwake`의 생성 한 줄만 바꾼다. 다른 도메인이 시간을 쓰게 되면 `Core`로 옮긴다.

### ADR-2: 보상 표 검사(7줄) 규칙의 위치

상태: 확정

- 관련 위치: `spec.md` 「보상」(테이블이 7줄이 아니면 매니저가 시작할 때 예외로 알린다)
- Context: `spec.md`는 시작할 때 예외로 알린다는 결과만 정했고, 검사 규칙을 어디에 둘지는 정하지 않았다. 매니저는 `MonoBehaviour` 싱글톤이라 EditMode로 확인하기 어렵다.
- Decision: `AttendanceRewardTableSO.Validate(table)`에 검사 규칙을 둔다. 예외를 던지지 않고 틀린 점을 모두 모아 목록으로 돌려주며, 빈 목록이면 통과다. 검사 항목은 다음 셋이다.
  - 줄 수가 7인가
  - 재화 종류가 Gold·Gem인가
  - 금액이 0보다 큰 유한한 수인가
  - 표가 연결되지 않은 경우(`null`)도 틀린 점 한 줄로 돌려준다.
  - `AttendanceManager.OnAwake`가 목록이 비어 있지 않으면 틀린 점을 모두 붙여 `InvalidOperationException`을 한 번 던진다.
- Alternatives:
  - 매니저 안에서 검사(`UpgradeManager.CreateUpgrades` 방식): EditMode 테스트가 어렵다.
  - 에디터 `OnValidate`: 실행 중에는 막지 못해 스펙을 채우지 못한다.
- Consequences: 검사 규칙을 EditMode 테스트로 고정한다. 업그레이드(매니저 안에서 검사)와 모양이 달라지지만, 업그레이드는 이번 범위 밖이라 그대로 둔다.

### ADR-3: 파생 값(오늘 받을 수 있는가, 오늘 받을 칸, 받음으로 보일 칸 수)의 계산 주체

상태: 확정

- 관련 위치: `spec.md` 「칸 상태」, 「버튼과 안내문」
- Context: 화면은 오늘 받을 수 있는가, 오늘 받을 칸, 받음으로 보일 칸 수가 필요하다. 셋 다 저장값(받은 칸 수, 마지막 수령일)과 오늘 날짜에서 나오며, "7일차 받은 당일 7칸 체크"와 "시계를 뒤로 돌리면 못 받음" 같은 핵심 규칙이 여기서 결정된다.
- Decision: 규칙은 엔티티 `Attendance`의 메서드가 계산한다. `AttendanceManager`는 시계에서 오늘 날짜를 읽어 엔티티에 넘기고, 결과를 `CanClaim`·`ClaimableDay`·`CheckedCount` 프로퍼티로 내어 준다. 프로퍼티는 읽을 때마다 계산한다(`UpgradeManager.ClickPower`와 같음). 화면과 유스케이스는 날짜를 모른다.
- Alternatives:
  - 매니저가 계산: 규칙이 `MonoBehaviour`에 들어가 EditMode로 확인하기 어렵다.
  - 화면이 계산: `outgame.md`의 "화면에는 규칙을 넣지 않는다"에 어긋난다.
- Consequences: 경계 규칙을 EditMode 테스트로 고정한다. 매니저 프로퍼티를 읽을 때마다 다시 판정하므로 "열 때와 누를 때 다시 판정"이 저절로 지켜진다.

### ADR-4: 엔티티(`Attendance`)가 현재 시각을 받는 방식

상태: 확정

- 관련 위치: `spec.md` 「출석 규칙」의 판정 시점, 「구조」
- Context: ADR-3에서 규칙을 엔티티가 계산하기로 했다. 엔티티가 오늘 날짜를 어디서 얻는지 정해야 한다.
- Decision: 엔티티는 오늘을 메서드 인자로 받는다. 예: `CanClaim(DateTime today)`, `GetClaimableDay(DateTime today)`, `GetCheckedCount(DateTime today)`, 이후 이슈의 `Claim(DateTime today)`. 엔티티는 `IClock`을 모른다.
  - `IClock`은 `DateTime Now { get; }` 하나만 가진다.
  - 매니저는 한 번의 동작마다 `IClock.Now`를 한 번 읽어 넘긴다.
  - 엔티티는 날짜를 `.Date`로 잘라 비교하고, 생성자도 `LastClaimDate`를 `.Date`로 맞춰 들고 있다.
- Alternatives: 생성자에서 `IClock`을 받아 들고 있기. 엔티티가 저장과 시계 둘 다에 엮이고, 저장소가 엔티티를 만들 때 시계도 넘겨야 한다.
- Consequences: 테스트는 고정한 날짜를 직접 넘기며 가짜 시계가 필요 없다. 시간 출처가 매니저 한 곳으로 모인다. 한 동작 안에서 날짜를 한 번만 읽으므로 자정 전후로 판정이 엇갈리지 않는다.

### ADR-5: 씬 진입 때 자동으로 여는 검사의 주체

상태: 확정

- 관련 위치: `spec.md` 「창 열기」(씬에 들어올 때 한 번만 검사, 닫으면 그 접속 동안 다시 열지 않음)
- Context: `UI_AttendancePopup`은 꺼 둔 채 씬에 놓이므로, 자기 `Start`로 자동 열기를 검사할 수 없다.
- Decision: HUD의 `AttendanceButton`에 붙는 `UI_AttendanceButton`이 검사한다. `Start`에서 `ClaimAttendanceUseCase.CanExecute()`가 참이면 연결된 출석창을 연다. 버튼을 눌러 여는 일도 같은 스크립트가 맡는다.
- Alternatives:
  - 매니저가 이벤트로 알리기: 매니저가 화면 흐름을 알게 되고, `OnAwake`의 이벤트가 구독보다 먼저 나갈 수 있다.
  - 별도 컴포넌트(`UI_AttendanceAutoOpener`): 하는 일이 같고 파일만 는다.
  - 창을 켠 채로 두고 스스로 닫기: 한 프레임 깜빡이고 꺼 둔 창 관례와 맞지 않는다.
- Consequences: `Start`가 씬을 불러올 때 한 번만 돌아, 플래그 없이 "한 번만 검사"와 "닫으면 다시 안 열림"이 지켜진다. `AttendanceManager.OnAwake`가 `Start`보다 먼저 끝나야 하며, 같은 씬 안에서는 Unity가 보장한다.

### ADR-6: 전체 구조와 파일, 폴더, 이름 구성

상태: 확정

- 관련 위치: `spec.md` 「구조」
- Context: ADR-1~5의 결정을 파일과 이름으로 펼쳐, 이후 이슈가 같은 이름을 쓰게 한다.
- Decision: 최종 구조는 아래와 같다. 어느 이슈에서 무엇을 만들지는 `issues.md`가 정한다.

  ```
  Assets/01_Script/Outgame/Attendance/
    2.UseCase/
      ClaimAttendanceUseCase.cs        CanExecute(), Execute()
    3.Manager/
      AttendanceManager.cs             CanClaim, ClaimableDay, CheckedCount, GetReward(day),
                                       TryClaim(), OnAttendanceChanged
    4.Domain/
      Attendance.cs                    엔티티: ClaimedCount(0~6), LastClaimDate(DateTime?)
                                       CanClaim(today), GetClaimableDay(today) → int?,
                                       GetCheckedCount(today), Claim(today)
      IReadOnlyAttendance.cs           읽기 전용 약속 (Claim 없음)
      AttendanceReward.cs              보상 한 줄 [Serializable]: _type, _amount
      AttendanceRewardTableSO.cs       Rewards, GetReward(day) → Currency, static Validate(table)
      IAttendanceRepository.cs         Load() → Attendance, Save(IReadOnlyAttendance)
      IClock.cs, SystemClock.cs        Now (ADR-1)
    5.Repository/
      PlayerPrefsAttendanceRepository.cs
  Assets/01_Script/UI/Attendance/
    UI_AttendancePopup.cs              칸 7개·버튼·안내문 그리기, 수령 누름
    UI_AttendanceButton.cs             누르면 열기, Start에서 자동 열기 (ADR-5)
  Assets/01_Script/Tests/Editor/Attendance/
    AttendanceTests.cs, AttendanceRewardTableTests.cs
  Assets/07_Data/AttendanceRewardTable.asset
  ```

  - 저장소는 `Load`가 엔티티 하나를 통째로 돌려주고 `Save`도 통째로 저장한다. 받은 칸 수와 날짜는 늘 함께 바뀐다.
  - 보상 한 줄 `AttendanceReward`를 따로 둔다. `Currency`는 읽기 전용 구조체라 직렬화되지 않으므로, 표가 `GetReward(day)`에서 `Currency`로 바꿔 돌려준다(`UpgradeSpec`과 같음).
  - 오늘 받을 칸은 `int?`이고, 받을 수 없으면 `null`이다.
  - 한 바퀴의 칸 수는 `Attendance.DayCount = 7` 상수 하나다.
  - 매니저의 수령은 `TryClaim()`(`bool`)이다. 재화 지급은 유스케이스가 한다.
  - 저장소 구현은 `PlayerPrefs`를 건드리므로 EditMode 테스트를 두지 않는다(`PlayerPrefsUpgradeRepository`와 같음).
- Alternatives: 받은 칸 수와 날짜를 따로 읽고 쓰는 저장소. 둘이 어긋난 상태가 생길 수 있다.
- Consequences: 이후 이슈는 이 이름과 자리를 그대로 쓴다. 바꿔야 하면 이 ADR을 먼저 고친다.

### ADR-7: 저장 범위 (로컬 `PlayerPrefs` vs 서버 저장)

상태: 확정

- 관련 위치: `spec.md` 「저장」, `CLAUDE.md` 「범위」의 게임 서버 저장
- Context: `CLAUDE.md` 범위에 게임 서버 저장이 있지만, 지금은 서버 코드가 없고 재화·업그레이드·계정이 모두 `PlayerPrefs`에 저장된다.
- Decision: 출석도 `PlayerPrefsAttendanceRepository`로 로컬에 저장한다. 서버 저장은 모든 도메인을 함께 옮기는 별도 작업으로 두고 출석 범위에서 뺀다.
- Alternatives: 출석만 먼저 서버에 저장. 재화(로컬)와 출석(서버)이 어긋날 수 있고, "기록 먼저, 지급 다음" 순서가 의미를 잃는다. 서버 구조도 정해지지 않았다.
- Consequences: 서버로 옮길 때는 매니저 `OnAwake`의 저장소 생성 한 줄만 바꾼다. 이때 `IClock`도 서버 시간으로 함께 바꿔야 시계 조작을 막을 수 있다.

## 4. Out of Scope

`spec.md` 「하지 않는 것」을 옮겼다. 서버 저장은 ADR-7로 확정했다.

- 연속 출석, 빠진 날 보충
- 버튼의 빨간 점, 받는 순간의 추가 연출
- 자정에 맞춘 화면 자동 갱신
- 서버 시간과 서버 저장

## 5. 용어 정의

| 말 | 이름 | 설명 |
| --- | --- | --- |
| 출석 | Attendance / AttendanceManager | 하루 한 번 보상을 받는 기능과 그 매니저 |
| 받은 칸 수 | ClaimedCount | 이번 바퀴에서 받은 칸 수. 0~6. 7일차를 받으면 0으로 돌아간다 |
| 마지막 수령일 | LastClaimDate | 시각 없는 날짜. 없으면 받은 적 없음 |
| 출석 보상 표 | AttendanceRewardTableSO | 7칸 보상 기획 값(`AttendanceRewardTable.asset`) |
| 보상 수령 | Claim / ClaimAttendanceUseCase | 오늘 칸의 보상을 받는 동작 |
| 골드·젬 | CurrencyType.Gold·Gem | 보상 종류 |
| 재화 | Currency | 종류와 금액을 가진 값 객체 |
| 현재 시각 | IClock / SystemClock | 시각을 받는 약속과 기기 시간 구현 |
| 오늘 받을 칸 | (파생 값) | 오늘 받을 수 있을 때 다음 칸. 오늘 받았으면 없음 |
