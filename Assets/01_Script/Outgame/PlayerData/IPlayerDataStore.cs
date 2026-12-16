using Cysharp.Threading.Tasks;

// 계정 하나의 PlayerData 전체를 실제로 읽고 쓰는 곳. 지금은 PlayerPrefs, 나중에 서버로 바꿀 수 있다.
public interface IPlayerDataStore
{
    // 저장된 데이터를 불러온다. 저장된 것이 없으면 빈 데이터, 읽을 수 없으면 예외를 던진다.
    UniTask<PlayerData> LoadAsync(string email);

    // 데이터 전체를 저장한다.
    void Save(string email, PlayerData data);
}
