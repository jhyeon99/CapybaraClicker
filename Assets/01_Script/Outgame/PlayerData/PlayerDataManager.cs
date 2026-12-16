// 통합 저장소를 하나 만들어 씬이 바뀌어도 들고 있는 매니저.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        _repository = new PlayerDataRepository();
        DontDestroyOnLoad(gameObject);
    }
}
