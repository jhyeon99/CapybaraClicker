// 재화 잔액을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface ICurrencyRepository
{
    // 재화 종류의 저장된 잔액을 돌려준다. 저장된 값이 없거나 재화로 만들 수 없으면 그 종류의 0이다.
    Currency Load(CurrencyType type);

    // 재화 하나(종류와 잔액)를 저장한다.
    void Save(Currency currency);
}
