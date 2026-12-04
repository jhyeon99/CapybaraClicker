// 업그레이드를 읽기만 하는 약속. 레벨을 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyUpgrade
{
    UpgradeType Type { get; }

    UpgradeSpec Spec { get; }

    int Level { get; }

    bool IsMaxLevel { get; }

    // 지금 레벨에서 다음 레벨로 올리는 데 드는 비용.
    Currency Cost { get; }

    // 지금 레벨의 효과.
    double Effect { get; }
}
