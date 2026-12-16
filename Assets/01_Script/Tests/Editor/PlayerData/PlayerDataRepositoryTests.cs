using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// 통합 저장소의 저장 전략(3초 지연, 젬 즉시)을 확인하는 테스트.
public class PlayerDataRepositoryTests
{
    private const string Email = "test@test.com";

    // 저장 횟수를 세는 가짜 저장소.
    private class FakeStore : IPlayerDataStore
    {
        public int SaveCalls;

        public UniTask<PlayerData> LoadAsync(string email)
        {
            return UniTask.FromResult(new PlayerData());
        }

        public void Save(string email, PlayerData data)
        {
            SaveCalls++;
        }
    }

    private FakeStore _store;
    private float _now;
    private PlayerDataRepository _repository;

    [SetUp]
    public void SetUp()
    {
        _store = new FakeStore();
        _now = 0f;
        _repository = new PlayerDataRepository(_store, () => _now);
    }

    private void Load()
    {
        _repository.LoadAsync(Email).GetAwaiter().GetResult();
    }

    [Test]
    public void 골드가_바뀌면_3초_뒤에_한_번_저장한다()
    {
        Load();

        _repository.Save(new Currency(CurrencyType.Gold, 10));
        _now = 2.9f;
        _repository.Tick();
        Assert.That(_store.SaveCalls, Is.EqualTo(0));

        _now = 3f;
        _repository.Tick();
        _repository.Tick();
        Assert.That(_store.SaveCalls, Is.EqualTo(1));
    }

    [Test]
    public void 연달아_바뀌면_마지막_변경에서_3초_뒤에_저장한다()
    {
        Load();

        _repository.Save(new Currency(CurrencyType.Gold, 10));
        _now = 2f;
        _repository.SaveLevel(UpgradeType.ClickFlat, 1);
        _now = 4f;
        _repository.Tick();
        Assert.That(_store.SaveCalls, Is.EqualTo(0));

        _now = 5f;
        _repository.Tick();
        Assert.That(_store.SaveCalls, Is.EqualTo(1));
    }

    [Test]
    public void 젬이_바뀌면_바로_저장한다()
    {
        Load();

        _repository.Save(new Currency(CurrencyType.Gem, 1));

        Assert.That(_store.SaveCalls, Is.EqualTo(1));
    }

    [Test]
    public void PlayerPrefs_저장소는_저장한_값을_그대로_불러오고_깨진_값이면_예외를_던진다()
    {
        const string email = "player-data-store-test@test.com";
        PlayerPrefsPlayerDataStore store = new PlayerPrefsPlayerDataStore();
        try
        {
            PlayerData data = new PlayerData();
            data.currencies[CurrencyType.Gem] = 5;
            data.upgrades[UpgradeType.AutoFlat] = 3;
            store.Save(email, data);

            PlayerData loaded = store.LoadAsync(email).GetAwaiter().GetResult();
            Assert.That(loaded.currencies[CurrencyType.Gem], Is.EqualTo(5));
            Assert.That(loaded.upgrades[UpgradeType.AutoFlat], Is.EqualTo(3));

            PlayerPrefs.SetString("PlayerData_" + email, "{깨진 json");
            Assert.Catch(() => store.LoadAsync(email).GetAwaiter().GetResult());
        }
        finally
        {
            PlayerPrefs.DeleteKey("PlayerData_" + email);
        }
    }
}
