---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
---

# 인게임 규칙

- 입력: `Clicker`는 `Pointer.current`로 누름을 받아 그 자리의 `Capybara`를 때린다. `AutoClicker`는 간격마다 때린다.
- 파워: 클릭 파워와 자동 파워는 `UpgradeManager`의 `ClickPower` · `AutoPower`에서 읽는다. 인게임에서 파워를 따로 저장하거나 계산하지 않는다.
- 타격: `Capybara.Hit`이 데미지를 골드로 더하고, 붙은 `IFeedback`을 모두 재생한다. 재화 규칙은 `outgame.md`를 따른다.
- 피버: 타격(클릭·자동)마다 `FeverManager`의 게이지가 차고, 가득 차면 10초 동안 클릭 데미지가 2배가 된다. 끝나면 게이지는 0이다. 클릭 데미지 배율은 `Clicker`가 `FeverManager.ClickMultiplier`를 곱해 정하고, 피버는 저장하지 않는다. 게이지 바와 남은 시간은 HUD의 `FeverGauge`(`UI_FeverGauge`)가 그린다.
- 연출: 새 연출은 `IFeedback` 구현으로 더한다(`add-feedback` Skill). 피드백은 연출만 하고 게임 데이터를 바꾸지 않는다.
- 풀링: `DamageFloater`와 `HitEffect`는 LeanPool의 `Spawn` · `Despawn`으로 다시 쓴다.
