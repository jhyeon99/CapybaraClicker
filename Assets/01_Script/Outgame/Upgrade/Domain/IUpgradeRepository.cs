// 업그레이드 레벨을 불러오고 저장하는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IUpgradeRepository
{
    // 해당 종류의 레벨을 불러온다. 저장된 값이 없거나 읽을 수 없으면 0을 돌려준다.
    int LoadLevel(UpgradeType type);

    // 해당 종류의 레벨을 저장한다.
    void SaveLevel(UpgradeType type, int level);
}
