# 출석체크 이슈

근거는 확정 스펙(`spec.md`)과 `prd.md`(ADR-1~7)다. 이 문서와 `prd.md`가 어긋나면 `prd.md`를 따른다. 파일과 이름은 ADR-6을 그대로 쓴다.

이슈는 번호 순서대로 만든다. 뒤 이슈는 앞 이슈의 결과물 위에 쌓는다.

| 번호 | 제목 | 핵심 |
| --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | 읽기 규칙, 보상 표, 불러오기, 창 그리기 |
| 2 | 오늘 보상 받기 | 수령, 저장, 재화 지급, 받은 뒤 화면 |
| 3 | 7칸을 돌고 새 바퀴 시작하기 | 7일차 수령 뒤 0으로, 받은 당일 7칸 체크 |
| 4 | 들어오면 출석 창 자동으로 열기 | ADR-5 |
| 5 | 시계와 저장값이 이상할 때 견디기 | 시계 되돌림, 깨진 저장값 |

## 공통 완료 조건

모든 이슈에 적용한다. 시나리오로 만들지 않는다.

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- EditMode 테스트가 모두 통과한다(앞 이슈의 테스트 포함).
- 화면을 바꾼 이슈는 세로 화면(1080×2400)에서 배치를 확인한다.



## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명

HUD의 출석 버튼을 누르면 출석 창이 열리고, 7칸에 보상 표의 보상과 지금까지의 진행이 보인다. 수령은 하지 않는다(이슈 2).

### 지나가는 계층

- 4.Domain: `Attendance`(생성자, `CanClaim`, `GetClaimableDay`, `GetCheckedCount`), `IReadOnlyAttendance`, `AttendanceReward`, `AttendanceRewardTableSO`(`GetReward`, `Validate`), `IAttendanceRepository`(`Load`), `IClock`, `SystemClock`
- 5.Repository: `PlayerPrefsAttendanceRepository`(생성자, `Load`)
- 3.Manager: `AttendanceManager`(`CanClaim`, `ClaimableDay`, `CheckedCount`, `GetReward`, `OnAwake`의 표 검사와 로그인 확인)
- 2.UseCase: `ClaimAttendanceUseCase.CanExecute`
- UI: `UI_AttendancePopup`(그리기, 닫기), `UI_AttendanceButton`(누르면 열기)
- 데이터: `Assets/07_Data/AttendanceRewardTable.asset`(사람이 Editor에서 만든다)

### 구현 때 확인할 것

- `ClaimedCount`의 허용 범위(0~6)를 생성자가 어떻게 막는지
- 칸 글자 형식: 프리팹처럼 `Day`는 "N일차\n+{금액} {골드|젬}", `Amount`는 금액. 금액은 `ToFormattedString`으로 적는다(1,000,000은 `1.00M`).
- 이번 이슈의 `CanClaim`은 "받은 적 없음"과 "마지막 수령이 오늘 전/오늘"만 다룬다. 마지막 수령일이 오늘보다 뒤인 경우는 이슈 5에서 정한다.
- 테스트에서 보상 표를 만드는 방법

### 완료 조건 (EditMode 테스트)

- Given 0칸·받은 적 없음, When 오늘로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1, 체크는 0이다.
- Given 3칸·마지막 수령 오늘, When 오늘로 묻는다, Then 받을 수 없고, 오늘 받을 칸은 없음(`null`), 체크는 3이다.
- Given 3칸·마지막 수령 어제, When 오늘로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 4, 체크는 3이다.
- Given 3칸·마지막 수령 7일 전, When 오늘로 묻는다, Then 받을 수 있고 오늘 받을 칸은 4다(누적 출석).
- Given 마지막 수령이 오늘 0시, When 오늘 14시 30분으로 묻는다, Then 받을 수 없다(날짜만 비교).
- Given `ClaimedCount`가 -1 또는 7, When `Attendance`를 만든다, Then `ArgumentOutOfRangeException`이다.
- Given `AttendanceRewardTable.asset`, When 1·3·7일차를 읽는다, Then 젬 10, 골드 1,000,000, 젬 1000이다.
- Given 줄 7개·금액 모두 0 초과·종류 Gold 또는 Gem인 표, When 검사한다, Then 틀린 점이 없다. `AttendanceRewardTable.asset`도 틀린 점이 없다.
- Given 줄이 6개 또는 8개인 표, When 검사한다, Then 줄 수가 7이어야 한다는 이유가 나온다.
- Given 금액이 0·음수·NaN인 줄, When 검사한다, Then 그 칸 번호가 든 이유가 나온다.
- Given 종류가 `Count`인 줄, When 검사한다, Then 그 칸 번호가 든 이유가 나온다.
- Given 표가 연결되지 않음(`null`), When 검사한다, Then 연결되지 않았다는 이유 한 줄이 나온다.
- Given 1~7 밖의 날(0, 8), When 보상을 읽는다, Then `ArgumentOutOfRangeException`이다.

### 완료 조건 (Play로 확인)

- Given 로그인한 새 계정, When `SampleScene`에서 출석 버튼을 누른다, Then 출석 창이 열리고 7칸에 보상 표의 글(1일차 `+10 젬` ~ 7일차 `+1000 젬`, 3일차 `+1.00M 골드`)이 보인다. 프리팹에 박힌 임시 글이 아니다.
- Given 출석 창이 열린 새 계정, When 칸을 본다, Then 1일차 칸에 `ReadyBg`·`Highlight`·`Sparkle`이 켜지고 나머지 6칸은 표시가 없다. `DoneCover`·`Check`는 어느 칸에도 없다.
- Given 출석 창이 열린 새 계정, When 버튼과 안내문을 본다, Then `ClaimButton`을 누를 수 있고 `MessageText`는 "오늘 출석 보상을 받으세요."다. (누르면 아무 일 없음. 이슈 2에서 연결한다.)
- Given 3일차·6일차·7일차 칸, When `Coin` 아이콘을 본다, Then 3일차는 골드, 나머지는 젬 아이콘이다.
- Given 출석 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 다시 출석 버튼을 누르면 다시 열린다.
- Given 로그인 없이 `SampleScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 보상 표 에셋의 줄을 6개로 줄였다, When `SampleScene`을 Play한다, Then 시작할 때 Console에 틀린 점이 적힌 예외가 난다. 되돌리면 정상으로 열린다.



## 이슈 2. 오늘 보상 받기

### 설명

오늘 받을 수 있을 때 "보상 수령"을 누르면 그 칸의 보상이 재화에 더해지고, 칸이 받음으로 바뀌고, 버튼이 꺼진다. 껐다 켜도 기록이 남는다.

### 지나가는 계층

- 4.Domain: `Attendance.Claim(today)`, `IAttendanceRepository.Save`
- 5.Repository: `PlayerPrefsAttendanceRepository.Save`
- 3.Manager: `AttendanceManager.TryClaim`, `OnAttendanceChanged` 발행
- 2.UseCase: `ClaimAttendanceUseCase.Execute`
- UI: `UI_AttendancePopup`의 수령 누름, 이벤트를 받아 다시 그리기

### 구현 때 확인할 것

- 받을 수 없을 때 `Claim`이 예외를 던지는지, 아무 일도 하지 않는지
- `Execute` 순서: 보상 구하기 → `TryClaim`(기록 저장) → `CurrencyManager.Add`(spec 「받을 때 순서」)
- 이번 이슈의 `Claim`은 1~6일차 수령만 다룬다. 7일차 수령 뒤 0으로 돌아가는 일은 이슈 3이다.

### 완료 조건 (EditMode 테스트)

- Given 0칸·받은 적 없음, When 오늘 받는다, Then 1칸이 되고 마지막 수령일은 오늘이다.
- Given 3칸·마지막 수령 어제, When 오늘 받는다, Then 4칸이 되고 마지막 수령일은 오늘이다.
- Given 받은 뒤, When 같은 날 다시 묻는다, Then 받을 수 없다.
- Given 3칸·마지막 수령 오늘, When 오늘 받으려 한다, Then 상태가 그대로다(구현 때 정한 실패 동작을 따른다).
- Given 오늘 14시 30분에 받았다, When 마지막 수령일을 본다, Then 시각이 0시인 오늘이다.

### 완료 조건 (Play로 확인)

- Given 새 계정의 출석 창, When "보상 수령"을 누른다, Then 젬이 10 늘고, 1일차 칸에 `DoneCover`·`Check`가 켜지고, 버튼이 꺼지고, 안내문이 "내일 다시 오세요."가 된다. 창은 닫히지 않는다.
- Given 오늘 받은 계정, When 창을 닫았다 다시 연다, Then 1일차가 받음이고 버튼이 꺼져 있다.
- Given 오늘 받은 계정, When Play를 멈췄다 다시 로그인한다, Then 기록과 젬이 그대로다.
- Given 다른 계정으로 로그인, When 출석 창을 연다, Then 그 계정은 1일차부터 받을 수 있다.



## 이슈 3. 7칸을 돌고 새 바퀴 시작하기

### 설명

7일차를 받으면 받은 칸 수가 0으로 돌아간다. 받은 당일에는 7칸 모두 받음으로 보이고, 다음 날부터 1일차를 받는다.

### 지나가는 계층

- 4.Domain: `Attendance.Claim`(6칸에서 받으면 0), `GetCheckedCount`(0칸·마지막 수령 오늘이면 7), `GetClaimableDay`
- UI: 7칸 체크 상태 그리기(이슈 1·2의 그리기를 그대로 쓴다)

### 구현 때 확인할 것

- "0칸·받은 적 없음"(새 계정)과 "0칸·마지막 수령 오늘"(7일차 받은 날)을 구분하는 기준
- "0칸·마지막 수령 어제 이전"은 새 바퀴 첫날로 본다.

### 완료 조건 (EditMode 테스트)

- Given 6칸·마지막 수령 어제, When 오늘 받는다, Then 0칸이 되고 마지막 수령일은 오늘이다.
- Given 0칸·마지막 수령 오늘, When 오늘로 묻는다, Then 받을 수 없고, 오늘 받을 칸은 없음, 체크는 7이다.
- Given 0칸·마지막 수령 어제, When 오늘로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1, 체크는 0이다.
- Given 6칸·마지막 수령 어제, When 오늘로 묻는다, Then 오늘 받을 칸은 7이다.

### 완료 조건 (Play로 확인)

- Given 6칸까지 받은 계정(저장값을 6과 어제로 맞춘다), When 7일차를 받는다, Then 젬이 1000 늘고 7칸 모두 받음으로 보인다.
- Given 7일차를 받은 계정, When 다음 날(저장된 마지막 수령일을 어제로 맞춘다) 창을 연다, Then 체크가 모두 지워지고 1일차를 받을 수 있다.



## 이슈 4. 들어오면 출석 창 자동으로 열기

### 설명

`SampleScene`에 들어온 직후 오늘 받을 수 있으면 출석 창이 저절로 열린다. 받지 않고 닫으면 그 접속 동안 다시 저절로 열리지 않는다(ADR-5).

### 지나가는 계층

- UI: `UI_AttendanceButton.Start`가 `ClaimAttendanceUseCase.CanExecute`에 묻고 연다.

### 구현 때 확인할 것

- 매니저 `OnAwake`가 버튼 `Start`보다 먼저 끝나는지(같은 씬)

### 완료 조건 (EditMode 테스트)

- 없다. 화면 흐름이라 Play로 확인한다. 판정 규칙은 이슈 1~3의 테스트가 지킨다.

### 완료 조건 (Play로 확인)

- Given 오늘 받을 수 있는 계정, When 로그인해 `SampleScene`에 들어온다, Then 출석 창이 저절로 열린다.
- Given 오늘 이미 받은 계정, When 로그인해 들어온다, Then 출석 창이 열리지 않는다.
- Given 저절로 열린 창을 받지 않고 닫았다, When 그대로 플레이한다, Then 다시 저절로 열리지 않는다. 출석 버튼으로는 열린다.



## 이슈 5. 시계와 저장값이 이상할 때 견디기

### 설명

기기 시계를 마지막 수령일보다 이전으로 돌리면 받을 수 없다. 저장값이 없거나 깨지면 기본값으로 시작한다.

### 지나가는 계층

- 4.Domain: `Attendance.CanClaim`·`GetClaimableDay`의 "오늘 > 마지막 수령일" 규칙
- 5.Repository: `PlayerPrefsAttendanceRepository.Load`의 깨진 값 처리

### 구현 때 확인할 것

- 깨진 값의 범위: 칸 수가 숫자가 아님, 0~6 밖, 날짜가 `yyyy-MM-dd`로 읽히지 않음
- 칸 수와 날짜 중 하나만 깨졌을 때 무엇을 남길지(spec: 칸 수는 0~6으로 자르고, 날짜는 받은 적 없음)

### 완료 조건 (EditMode 테스트)

- Given 3칸·마지막 수령 내일, When 오늘로 묻는다, Then 받을 수 없고, 오늘 받을 칸은 없음, 체크는 3이다.
- Given 3칸·마지막 수령 내일, When 오늘 받으려 한다, Then 상태가 그대로다.
- Given 3칸·마지막 수령 내일, When 모레로 묻는다, Then 받을 수 있다.

### 완료 조건 (Play로 확인)

- Given 오늘 받은 계정, When 저장된 마지막 수령일을 미래 날짜로 바꾸고 창을 연다, Then 버튼이 꺼지고 "내일 다시 오세요."가 보인다.
- Given 저장된 칸 수를 `abc` 또는 `9`로 바꿨다, When 창을 연다, Then 예외 없이 열리고 칸 수는 기본값(숫자가 아니면 0, 범위 밖이면 0~6으로 자른 값)이다.
- Given 저장된 날짜를 `2026-13-45`로 바꿨다, When 창을 연다, Then 예외 없이 열리고 받은 적 없음으로 보아 받을 수 있다.
