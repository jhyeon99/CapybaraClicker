# 출석체크 확정 스펙

원본 스펙(`spec-original.md`)을 바탕으로 질문과 답을 거쳐 확정한 스펙이다. 설계서가 아니며, 구현은 이 문서를 기준으로 한다.



## 기능 개요

하루에 한 번 출석하면 보상을 받는다. 7칸이 한 바퀴이고, 다 돌면 1일차부터 다시 돈다.



## 출석 규칙

- **누적 출석**: 받은 칸 수만 센다. 하루를 빠져도 진행은 초기화되지 않고, 다음에 접속하면 이어서 다음 칸을 받는다.
  - 예: 1~3일차를 받고 이틀 쉰 뒤 접속하면 4일차를 받는다.
- **하루의 기준**: 기기 현지 시간의 자정에 날짜가 바뀐다. 날짜(`DateTime.Date`)만 비교한다.
  - 현재 시각은 `IClock` 약속으로 주입한다. 지금은 기기 시간 구현(`SystemClock`)을 쓰고, 나중에 서버 시간으로 바꿀 때는 구현만 바꾼다.
- **받을 수 있는 조건**: 받은 적이 없거나 `오늘 > 마지막 수령일`일 때만 받는다.
  - 시계를 마지막 수령일보다 이전으로 돌리면 받을 수 없다. 실제 날짜가 마지막 수령일을 지나야 받는다.
  - 시계를 앞으로만 돌리는 경우는 로컬 시간을 쓰는 동안 막지 못한다. 서버 시간 구현으로 바꿔야 막힌다.
- **한 바퀴**: 7일차를 받으면 받은 칸 수가 0으로 돌아가고, 다음 날 1일차부터 받는다.
  - 7일차를 받은 당일에 창을 열면 7칸 모두 받은 상태로 보여 준다(받은 칸 수가 0이고 마지막 수령일이 오늘일 때).
- **판정 시점**: 창을 열 때와 "보상 수령"을 누를 때 현재 시각으로 다시 판정한다. 창을 열어 둔 채 자정이 지나도 화면은 바로 바뀌지 않고, 다시 열면 새 날짜로 그린다.



## 보상

보상은 ScriptableObject가 아니라 서버가 내려 주는 CSV(머리글 `Day,Type,Amount`)를 CsvHelper로 읽어 `AttendanceRewardTable`로 만든다. 칸마다 재화 종류(`Gold`·`Gem`)와 금액을 담는다. CSV 글을 가져오는 일은 서버 주소가 정해지면 붙이고, 지금은 `AttendanceRewardCsvParser.Parse(string)`까지 만든다.

| 칸 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 재화 | 젬 | 젬 | 골드 | 젬 | 젬 | 젬 | 젬 |
| 금액 | 10 | 20 | 1,000,000 | 50 | 100 | 500 | 1000 |

- 표는 1~7일차가 한 줄씩 모두 있어야 한다(줄 순서는 상관없다). 아니면 매니저가 시작할 때 예외로 알린다(프리팹의 `Slot1~7`이 7칸으로 고정되어 있다).
- 화면은 테이블을 읽어 칸의 `Day`("N일차"), `Amount`, `Coin` 아이콘(골드·젬 스프라이트)을 채운다. 프리팹에 적힌 글자는 쓰지 않는다.
- 재화 지급은 `CurrencyManager.Add`로만 한다.



## 화면 흐름

### 창 열기

- `SampleScene`에 들어온 직후, 오늘 받을 수 있으면 `UI_AttendancePopup`이 저절로 열린다. 이 검사는 씬에 들어올 때 한 번만 한다.
- 받지 않고 닫으면 그 접속 동안에는 다시 저절로 열리지 않는다.
- 그 밖에는 HUD의 `AttendanceButton`을 눌러 연다. `CloseButton`으로 닫는다.
- 버튼의 빨간 점 표시는 하지 않는다.

### 칸 상태

| 상태 | 켜는 자식 | 언제 |
| --- | --- | --- |
| 받음 | `DoneCover`, `Check` | 이번 바퀴에서 이미 받은 칸 |
| 오늘 받을 칸 | `ReadyBg`, `Highlight`, `Sparkle` | 오늘 받을 수 있을 때 다음 칸 |
| 아직 | 모두 끔 | 그 밖의 칸 |

- 오늘 이미 받았으면 "오늘 받을 칸"은 없다.

### 버튼과 안내문

| 상황 | `ClaimButton` | `MessageText` |
| --- | --- | --- |
| 오늘 받을 수 있음 | 누를 수 있음 | "오늘 출석 보상을 받으세요." |
| 오늘 이미 받음 | 누를 수 없음(`interactable = false`) | "내일 다시 오세요." |

- 버튼을 켜고 끄는 일은 `ClaimAttendanceUseCase.CanExecute`로 정한다.
- 받으면 창은 닫지 않는다. 그 칸이 바로 "받음"으로 바뀌고 버튼이 꺼진다.
- 받는 순간의 추가 연출은 넣지 않는다. `FxGlow`·`FxRays`·`FxSparkle`·`Confetti`는 프리팹에 놓인 대로 둔다.



## 저장

계정 이메일을 키 앞에 붙여 PlayerPrefs에 저장한다. 계정마다 출석이 따로 진행된다.

| 값 | 키 | 형식 | 없거나 깨졌을 때 |
| --- | --- | --- | --- |
| 받은 칸 수 | `{이메일}_Attendance_ClaimedCount` | 정수 0~6 | 0. 범위 밖이면 0~6으로 자른다. |
| 마지막 수령일 | `{이메일}_Attendance_LastClaimDate` | `yyyy-MM-dd`, InvariantCulture | 받은 적 없음 |

- 약속 `IAttendanceRepository`는 `4.Domain`에, 구현 `PlayerPrefsAttendanceRepository`는 `5.Repository`에 둔다.
- 서버 저장은 아직 없다. 생기면 저장소 구현만 바꾼다.

### 받을 때 순서

`ClaimAttendanceUseCase.Execute`

1. `CanExecute`로 오늘 받을 수 있는지 확인한다.
2. 지금 칸의 보상을 테이블에서 구한다.
3. `AttendanceManager`가 받은 칸 수를 올리고 마지막 수령일을 오늘로 기록해 저장한다.
4. `CurrencyManager.Add`로 보상을 지급한다.

- 기록을 먼저 저장한다. 두 저장 사이에 앱이 꺼지면 보상 한 번을 잃을 수는 있지만 같은 보상을 두 번 받지는 않는다.



## 구조

```
Assets/01_Script/Outgame/Attendance/
  2.UseCase/     ClaimAttendanceUseCase
  3.Manager/     AttendanceManager
  4.Domain/      Attendance, IReadOnlyAttendance, AttendanceReward, AttendanceRewardTable,
                 IAttendanceRepository, IClock, SystemClock
  5.Repository/  PlayerPrefsAttendanceRepository, AttendanceRewardCsvParser
Assets/01_Script/UI/Attendance/
  UI_AttendancePopup, UI_AttendanceButton
Assets/01_Script/Tests/Editor/Attendance/
  출석 규칙 단위 테스트
```

- `AttendanceManager`는 `SingletonBehaviour<T>`를 상속하고 `SampleScene`의 `--- Manager ---` 아래에 둔다. 로그인한 계정이 없으면 다른 매니저처럼 `LoginScene`을 연다.
- 상태가 바뀌면 이벤트로 알리고, 화면은 이벤트를 받을 때와 창을 열 때만 다시 그린다.



## 하지 않는 것

- 연속 출석, 빠진 날 보충
- 버튼의 빨간 점, 받는 순간의 추가 연출
- 자정에 맞춘 화면 자동 갱신
- 서버 시간과 서버 저장
