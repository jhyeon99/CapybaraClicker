using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 통합 저장소를 하나 만들어 씬이 바뀌어도 들고 있고, 자동 저장 시각을 재는 매니저.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private const int MaxLoadAttempts = 3;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(1);

    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        _repository = new PlayerDataRepository(new PlayerPrefsPlayerDataStore(), () => Time.unscaledTime);
        DontDestroyOnLoad(gameObject);
    }

    // 로그인한 계정의 데이터를 불러온다. 3번 모두 실패하면 false다.
    public UniTask<bool> LoadAsync(string email)
    {
        return _repository.LoadAsync(email, MaxLoadAttempts, RetryDelay);
    }

    private void Update()
    {
        _repository.Tick();
    }

    // 3초를 기다리는 중에 앱이 내려가거나 꺼져도 변경을 잃지 않게 바로 저장한다.
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            _repository.SaveNow();
        }
    }

    private void OnApplicationQuit()
    {
        _repository.SaveNow();
    }
}
