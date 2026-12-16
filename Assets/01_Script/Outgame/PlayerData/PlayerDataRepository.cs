using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 재화와 업그레이드 레벨을 PlayerData 하나에 들고 있다가 저장소에 저장하는 통합 저장소.
// 저장 전략: 마지막 변경 3초 뒤에 저장하고, 계속 바뀌어도 3초마다는 저장한다. 젬(하드 커런시)은 바뀌면 바로 저장한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    public const float SaveDelaySeconds = 3f;

    private readonly IPlayerDataStore _store;
    private readonly Func<float> _now;

    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 불러오기에 성공한 계정. 없으면 저장하지 않는다.
    private string _email;

    private bool _isDirty;
    private float _lastChangeTime;
    private float _firstChangeTime;

    public PlayerDataRepository(IPlayerDataStore store, Func<float> now)
    {
        _store = store;
        _now = now;
    }

    // 계정의 데이터를 불러온다. 실패하면 maxAttempts번까지 다시 해 보고, 끝내 실패하면 false다.
    public async UniTask<bool> LoadAsync(string email, int maxAttempts, TimeSpan retryDelay)
    {
        // 다른 계정으로 바뀌기 전에 아직 안 쓴 변경을 저장하고, 불러오기 전까지는 저장하지 않는다.
        SaveNow();
        _email = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                _data = await _store.LoadAsync(email) ?? new PlayerData();
                _email = email;
                _isDirty = false;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"플레이어 데이터를 불러오지 못했습니다 ({attempt}/{maxAttempts}): {exception.Message}");
            }

            if (attempt < maxAttempts && retryDelay > TimeSpan.Zero)
            {
                await UniTask.Delay(retryDelay, ignoreTimeScale: true);
            }
        }

        return false;
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        _data.currencies[currency.Type] = currency.Amount;

        // 젬은 잃으면 안 되므로 바로 저장한다.
        if (currency.Type == CurrencyType.Gem)
        {
            SaveNow();
            return;
        }

        MarkDirty();
    }

    public int LoadLevel(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        _data.upgrades[type] = level;
        MarkDirty();
    }

    // 매 프레임 불러, 마지막 변경에서 3초가 지났으면 저장한다.
    public void Tick()
    {
        if (!_isDirty)
        {
            return;
        }

        // 마지막 변경에서 3초가 지났거나(멈추면 저장), 저장 안 된 첫 변경에서 3초가 지났으면(계속 바뀌어도 3초마다 저장) 저장한다.
        float now = _now();
        if (now - _lastChangeTime >= SaveDelaySeconds || now - _firstChangeTime >= SaveDelaySeconds)
        {
            SaveNow();
        }
    }

    // 기다리지 않고 지금 저장한다. 불러온 계정이 없으면 하지 않는다.
    public void SaveNow()
    {
        if (_email == null)
        {
            return;
        }

        _store.Save(_email, _data);
        _isDirty = false;
    }

    private void MarkDirty()
    {
        // 저장 안 된 첫 변경 시각과 마지막 변경 시각을 적는다.
        if (!_isDirty)
        {
            _firstChangeTime = _now();
        }

        _isDirty = true;
        _lastChangeTime = _now();
    }
}
