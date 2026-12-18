using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 모든 플레이어가 같이 쓰는 기획 표(출석 보상, 업그레이드)를 서버에서 받아 씬이 바뀌어도 들고 있는 클래스.
public static class SupabaseGameTables
{
    private const string AttendanceRewardPath = "/rest/v1/attendance_rewards?select=day,type,amount&order=day";
    private const string UpgradeSpecPath = "/rest/v1/upgrade_specs?select=*&order=sort_order";

    // 받기 전이면 null이다. 매니저는 null이면 에셋 값을 쓴다.
    public static AttendanceRewardTable AttendanceRewards { get; private set; }

    public static IReadOnlyList<UpgradeSpec> UpgradeSpecs { get; private set; }

    // 행 목록을 {"rewards": [...]}로 감싸 받는 틀.
    [Serializable]
    private class AttendanceRewardResponse
    {
        public AttendanceRewardDTO[] rewards;
    }

    [Serializable]
    private class AttendanceRewardDTO
    {
        public int day;
        public string type;
        public double amount;
    }

    // 행 목록을 {"specs": [...]}로 감싸 받는 틀.
    [Serializable]
    private class UpgradeSpecResponse
    {
        public UpgradeSpecDTO[] specs;
    }

    [Serializable]
    private class UpgradeSpecDTO
    {
        public string type;
        public string name;
        public string description_format;
        public string cost_currency_type;
        public double base_cost;
        public double cost_growth_rate;
        public double effect_per_level;
        public int max_level;
    }

    // 두 표를 받아 둔다. 받지 못하거나 값이 틀리면 예외를 던진다.
    public static async UniTask LoadAsync()
    {
        // 출석 보상표를 받아 표로 바꾸고 틀린 점이 있으면 알린다.
        AttendanceRewardResponse rewardResponse = await GetAsync<AttendanceRewardResponse>(AttendanceRewardPath, "rewards");
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (AttendanceRewardDTO dto in rewardResponse.rewards ?? new AttendanceRewardDTO[0])
        {
            rewards.Add(new AttendanceReward(dto.day, Enum.Parse<CurrencyType>(dto.type), dto.amount));
        }

        AttendanceRewardTable table = new AttendanceRewardTable(rewards);
        var errors = AttendanceRewardTable.Validate(table);
        if (errors.Count > 0)
        {
            throw new FormatException("출석 보상 표가 올바르지 않습니다: " + string.Join(" / ", errors));
        }

        // 업그레이드 표를 받아 기획 값으로 바꾼다.
        UpgradeSpecResponse specResponse = await GetAsync<UpgradeSpecResponse>(UpgradeSpecPath, "specs");
        List<UpgradeSpec> specs = new List<UpgradeSpec>();
        foreach (UpgradeSpecDTO dto in specResponse.specs ?? new UpgradeSpecDTO[0])
        {
            specs.Add(new UpgradeSpec(
                Enum.Parse<UpgradeType>(dto.type), dto.name, dto.description_format,
                Enum.Parse<CurrencyType>(dto.cost_currency_type), dto.base_cost, dto.cost_growth_rate,
                dto.effect_per_level, dto.max_level));
        }

        // 둘 다 받은 뒤에만 바꿔 넣어, 반쪽만 바뀐 상태가 없게 한다.
        AttendanceRewards = table;
        UpgradeSpecs = specs;
    }

    private static async UniTask<T> GetAsync<T>(string path, string listName)
    {
        // 실패하면 예외로 알린다.
        ServerResponse response = await SupabaseApi.GetAsync(path);
        if (!response.IsSuccess)
        {
            throw new Exception($"{path}를 받지 못했습니다: {response.StatusCode}");
        }

        // JsonUtility는 맨 바깥이 목록인 JSON을 못 읽으므로 객체로 감싼다.
        return JsonUtility.FromJson<T>($"{{\"{listName}\":{response.Body}}}");
    }
}
