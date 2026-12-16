using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 재화 종류별 잔액을 배열 하나에 들고 더하기와 빼기를 맡는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 잔액을 저장하고 불러오는 저장소.
    private ICurrencyRepository _repository;

    // 잔액이 바뀔 때마다 바뀐 뒤의 잔액을 담아 한 번 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 계정이 없으면(게임 씬을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 컴포넌트가 읽을 수 있게 0으로 채운다.
            LoadBalances();
            return;
        }

        // PlayerDataManager의 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;

        // 저장된 잔액으로 배열을 채운다.
        LoadBalances();
    }

    private void LoadBalances()
    {
        // 재화 종류마다 저장소에서 잔액을 불러와 배열에 넣는다. 저장소가 없으면 0을 넣는다.
        for (int i = 0; i < _balances.Length; i++)
        {
            CurrencyType type = (CurrencyType)i;
            _balances[i] = _repository != null ? _repository.Load(type) : new Currency(type, 0);
        }
    }

    public Currency Get(CurrencyType type)
    {
        // 해당 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않는다.
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액을 더한다.
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 종류의 잔액만 저장한다. 저장소가 없으면 건너뛴다.
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency amount)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)amount.Type;
        if (_balances[index] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[index] -= amount;

        // 바뀐 종류의 잔액만 저장한다. 저장소가 없으면 건너뛴다.
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
