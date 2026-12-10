using System;
using UnityEngine;

// 피버 게이지를 충전하고 발동 중 시간을 흘려 보내는 싱글톤 클래스. 피버는 저장하지 않는다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [Header("피버 값")]
    [SerializeField] private double _maxGauge = 100;
    [SerializeField] private double _chargePerHit = 4;
    [SerializeField] private double _duration = 10;
    [SerializeField] private double _clickMultiplier = 2;

    private Fever _fever;

    // 게이지나 발동 상태, 남은 시간이 바뀔 때 호출되는 이벤트.
    public event Action OnFeverChanged;

    public bool IsActive => _fever.IsActive;

    public double DisplayRatio => _fever.DisplayRatio;

    public double RemainingTime => _fever.RemainingTime;

    public double ClickMultiplier => _fever.ClickMultiplier;

    protected override void OnAwake()
    {
        // 인스펙터 값으로 피버 계산 객체를 만든다.
        _fever = new Fever(_maxGauge, _duration, _clickMultiplier);
    }

    private void Update()
    {
        // 발동 중인 시간을 흘려 보낸다.
        TickFever();
    }

    public void AddHitCharge()
    {
        // 타격 한 번만큼 충전하고 알린다.
        _fever.AddCharge(_chargePerHit);
        OnFeverChanged?.Invoke();
    }

    private void TickFever()
    {
        // 발동 중이 아니면 할 일이 없다.
        if (!_fever.IsActive)
        {
            return;
        }

        // 시간을 흘리고 남은 시간이 바뀌었음을 알린다.
        _fever.Tick(Time.deltaTime);
        OnFeverChanged?.Invoke();
    }
}
