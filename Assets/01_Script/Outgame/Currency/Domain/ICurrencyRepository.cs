// 재화 잔액을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface ICurrencyRepository
{
    // 재화 종류의 저장된 잔액을 돌려준다. 저장된 값이 없으면 0이다.
    double Load(CurrencyType type);

    // 재화 종류의 잔액을 저장한다.
    void Save(CurrencyType type, double balance);
}
