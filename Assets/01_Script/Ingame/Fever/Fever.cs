using System;

// 피버 게이지의 충전, 발동, 남은 시간을 계산하는 일반 클래스. 유니티를 모르고 저장하지 않는다.
public class Fever
{
    private readonly double _maxGauge;
    private readonly double _duration;
    private readonly double _clickMultiplier;

    private double _gauge;
    private double _remainingTime;

    public bool IsActive { get; private set; }

    public double Gauge => _gauge;

    public double MaxGauge => _maxGauge;

    // 발동 중이면 남은 시간 비율, 아니면 모인 게이지 비율(0~1)
    public double DisplayRatio => IsActive ? _remainingTime / _duration : _gauge / _maxGauge;

    public double RemainingTime => IsActive ? _remainingTime : 0;

    // 발동 중에만 곱해지는 클릭 데미지 배율
    public double ClickMultiplier => IsActive ? _clickMultiplier : 1;

    public Fever(double maxGauge, double duration, double clickMultiplier)
    {
        // 게이지 최대치, 지속 시간, 배율은 모두 0보다 커야 한다.
        if (maxGauge <= 0 || duration <= 0 || clickMultiplier <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxGauge), "피버 값은 모두 0보다 커야 합니다.");
        }

        _maxGauge = maxGauge;
        _duration = duration;
        _clickMultiplier = clickMultiplier;
    }

    public void AddCharge(double amount)
    {
        // 발동 중이거나 충전량이 0 이하면 충전하지 않는다.
        if (IsActive || amount <= 0)
        {
            return;
        }

        // 게이지를 채우고 가득 차면 발동한다.
        _gauge = Math.Min(_maxGauge, _gauge + amount);
        if (_gauge >= _maxGauge)
        {
            IsActive = true;
            _remainingTime = _duration;
        }
    }

    public void Tick(double deltaTime)
    {
        // 발동 중이 아니면 시간이 흐르지 않는다.
        if (!IsActive)
        {
            return;
        }

        // 남은 시간을 줄이고, 다 되면 끝내고 게이지를 0으로 돌린다.
        _remainingTime -= deltaTime;
        if (_remainingTime <= 0)
        {
            IsActive = false;
            _remainingTime = 0;
            _gauge = 0;
        }
    }
}
