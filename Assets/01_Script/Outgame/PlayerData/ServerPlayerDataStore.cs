using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 게임 서버의 /player API로 로그인한 계정의 PlayerData를 JSON으로 저장하고 읽는 저장소.
public class ServerPlayerDataStore : IPlayerDataStore
{
    private const string PlayerPath = "/player";

    // 서버는 토큰으로 계정을 알아내므로 email은 쓰지 않는다.
    public async UniTask<PlayerData> LoadAsync(string email)
    {
        // 서버에 진행 데이터를 달라고 요청한다.
        ServerResponse response = await ServerApi.GetAsync(PlayerPath);

        // 실패하면 예외로 알려 저장소가 다시 시도하게 한다.
        if (!response.IsSuccess)
        {
            throw new Exception($"진행 데이터를 불러오지 못했습니다: {response.StatusCode}");
        }

        // 저장한 적이 없으면 {}가 와서 빈 데이터가 된다. 키는 "Gold"처럼 enum 이름이다.
        PlayerData data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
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
        SaveAsync(JsonConvert.SerializeObject(data)).Forget();
    }

    private static async UniTaskVoid SaveAsync(string json)
    {
        // 서버에 데이터 전체를 보내고, 실패하면 경고만 남긴다.
        ServerResponse response = await ServerApi.PostAsync(PlayerPath, json);
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다: {response.StatusCode}");
        }
    }
}
