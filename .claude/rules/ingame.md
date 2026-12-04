# 인게임 규칙

- 골드: 재화는 `CurrencyManager`로만 바꾼다. 화면은 `CurrencyManager`의 이벤트를 구독해 바뀔 때만 다시 그리고, `Update`에서 값을 읽지 않는다.
