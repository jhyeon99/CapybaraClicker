using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// 통합 저장소의 저장 전략(3초 지연, 젬 즉시)과 불러오기 재시도를 확인하는 테스트.
public class PlayerDataRepositoryTests
{
    private const string Email = "test@test.com";

    // 실패 횟수를 정할 수 있고, 저장 횟수를 세는 가짜 저장소.
    private class FakeStore : IPlayerDataStore
    {
        public int FailCount;
        public int LoadCalls;
        public int SaveCalls;

        public UniTask<PlayerData> LoadAsync(string email)
        {
            LoadCalls++;
            if (LoadCalls <= FailCount)
            {
                throw new Exception("불러오기 실패");
            }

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

    private bool Load(int maxAttempts = 3)
    {
        return _repository.LoadAsync(Email, maxAttempts, TimeSpan.Zero).GetAwaiter().GetResult();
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
    public void 쉬지_않고_바뀌어도_3초마다_저장한다()
    {
        Load();

        // 0.5초마다 골드가 바뀌어 마지막 변경 3초 뒤는 오지 않는다.
        for (int i = 0; i <= 18; i++)
        {
            _now = i * 0.5f;
            _repository.Save(new Currency(CurrencyType.Gold, i + 1));
            _repository.Tick();
        }

        // 0초에 시작한 변경은 3초에, 3.5초에 시작한 변경은 6.5초에 저장된다(9초까지).
        Assert.That(_store.SaveCalls, Is.EqualTo(2));
    }

    [Test]
    public void 저장한_뒤_바뀐_것이_없으면_다시_저장하지_않는다()
    {
        Load();

        _repository.Save(new Currency(CurrencyType.Gold, 10));
        _now = 3f;
        _repository.Tick();
        _now = 10f;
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
    public void 두_번_실패해도_세_번째에_성공하면_불러온다()
    {
        _store.FailCount = 2;

        Assert.That(Load(), Is.True);
        Assert.That(_store.LoadCalls, Is.EqualTo(3));
    }

    [Test]
    public void 세_번_모두_실패하면_false이고_저장하지_않는다()
    {
        _store.FailCount = 3;

        Assert.That(Load(), Is.False);
        Assert.That(_store.LoadCalls, Is.EqualTo(3));

        // 불러오지 못한 빈 데이터로 저장된 데이터를 덮어쓰면 안 된다.
        _repository.Save(new Currency(CurrencyType.Gem, 1));
        Assert.That(_store.SaveCalls, Is.EqualTo(0));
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
