using System;
using System.Collections.Generic;
using UnityEngine;

// 다섯 종류의 업그레이드를 만들어 들고, 레벨 올리기를 맡는 싱글톤 클래스.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private Upgrade[] _upgrades;

    // 레벨을 저장하고 불러오는 저장소.
    private IUpgradeRepository _repository;

    // 레벨이 오를 때마다 오른 뒤의 업그레이드를 담아 호출되는 이벤트.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void OnAwake()
    {
        // 레벨을 저장하고 불러올 저장소를 만든다.
        _repository = new PlayerPrefsUpgradeRepository();

        // 표의 줄마다 저장된 레벨의 업그레이드를 만든다.
        _upgrades = CreateUpgrades(_specTable, _repository);
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 해당 종류의 업그레이드를 읽기 전용으로 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 해당 종류의 레벨을 올린다. 최대 레벨이면 알리지 않고 끝낸다.
        Upgrade upgrade = _upgrades[(int)type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 종류의 레벨만 저장한다.
        _repository.SaveLevel(upgrade.Type, upgrade.Level);

        // 오른 뒤의 업그레이드를 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private static Upgrade[] CreateUpgrades(UpgradeSpecTableSO table, IUpgradeRepository repository)
    {
        // 표가 없으면 만들 수 없다.
        if (table == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 표의 줄마다 저장된 레벨의 업그레이드를 종류 칸에 넣으며 겹친 종류를 모은다.
        Upgrade[] upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];
        List<string> duplicated = new List<string>();
        for (int i = 0; i < table.Specs.Count; i++)
        {
            // 저장된 레벨을 불러와 0부터 최대 레벨 사이로 자른다.
            UpgradeSpec spec = table.Specs[i];
            int level = Math.Clamp(repository.LoadLevel(spec.Type), 0, Math.Max(0, spec.MaxLevel));

            // 이미 같은 종류가 들어 있으면 겹친 종류로 모으고 넘어간다.
            Upgrade upgrade = new Upgrade(spec, level);
            int index = (int)upgrade.Type;
            if (upgrades[index] != null)
            {
                duplicated.Add(upgrade.Type.ToString());
                continue;
            }

            upgrades[index] = upgrade;
        }

        // 비어 있는 칸의 종류를 빠진 종류로 모은다.
        List<string> missing = new List<string>();
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (upgrades[i] == null)
            {
                missing.Add(((UpgradeType)i).ToString());
            }
        }

        // 빠졌거나 겹친 종류가 있으면 무엇인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 표에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        return upgrades;
    }
}
