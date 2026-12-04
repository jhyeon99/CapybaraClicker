using UnityEngine;

// 클릭 파워와 자동 파워 같은 인게임 데이터를 관리하는 싱글톤 클래스.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
}
