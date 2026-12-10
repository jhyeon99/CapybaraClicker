using System;

// 기기의 현지 시간을 돌려주는 시계.
public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
