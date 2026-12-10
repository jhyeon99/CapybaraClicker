using System;

// 현재 시각을 알려 주는 약속. 기기 시간인지 서버 시간인지는 구현이 정한다.
public interface IClock
{
    DateTime Now { get; }
}
