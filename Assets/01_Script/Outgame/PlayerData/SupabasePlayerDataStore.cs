using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// Supabase의 player_data 테이블에 로그인한 계정의 PlayerData를 바로 저장하고 읽는 저장소. RLS가 자기 행만 허락한다.
public class SupabasePlayerDataStore : IPlayerDataStore
{
    private const string TablePath = "/rest/v1/player_data";

    // 테이블 한 행 {"user_id": ..., "data": {...}, "updated_at": ...}
    private class Row
    {
        [JsonProperty("user_id")] public string UserId;
        [JsonProperty("data")] public PlayerData Data;
        [JsonProperty("updated_at")] public string UpdatedAt;
    }

    // 계정은 로그인할 때 받은 계정 ID로 고르므로 email은 쓰지 않는다.
    public async UniTask<PlayerData> LoadAsync(string email)
    {
        // 내 계정 ID의 행에서 data 칸만 달라고 요청한다.
        ServerResponse response = await SupabaseApi.GetAsync($"{TablePath}?select=data&user_id=eq.{SupabaseApi.UserId}");

        // 실패하면 예외로 알려 저장소가 다시 시도하게 한다.
        if (!response.IsSuccess)
        {
            throw new Exception($"진행 데이터를 불러오지 못했습니다: {response.StatusCode} {response.Body}");
        }

        // 행 목록이 온다. 저장한 적이 없으면 빈 목록이라 빈 데이터가 된다.
        List<Row> rows = JsonConvert.DeserializeObject<List<Row>>(response.Body);
        PlayerData data = rows != null && rows.Count > 0 && rows[0].Data != null ? rows[0].Data : new PlayerData();
        data.currencies ??= new();
        data.upgrades ??= new();

        // Currency로 만들 수 없는 값이면 데이터가 깨진 것이다.
        foreach (var pair in data.currencies)
        {
            if (double.IsNaN(pair.Value) || double.IsInfinity(pair.Value) || pair.Value < 0)
            {
                throw new FormatException($"저장된 재화 값이 잘못되었습니다: {pair.Key} = {pair.Value}");
            }
        }

        return data;
    }

    public void Save(string email, PlayerData data)
    {
        // 저장은 기다리지 않고 보낸다.
        Row row = new Row
        {
            UserId = SupabaseApi.UserId,
            Data = data,
            UpdatedAt = DateTime.UtcNow.ToString("o"),
        };
        SaveAsync(JsonConvert.SerializeObject(row)).Forget();
    }

    private static async UniTaskVoid SaveAsync(string json)
    {
        // 같은 user_id 행이 있으면 고치고 없으면 넣는다(upsert). 실패하면 경고만 남긴다.
        ServerResponse response = await SupabaseApi.PostAsync(TablePath + "?on_conflict=user_id", json, "resolution=merge-duplicates");
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다: {response.StatusCode} {response.Body}");
        }
    }
}
