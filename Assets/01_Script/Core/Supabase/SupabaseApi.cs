using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// Supabase(Auth와 테이블 REST API)에 바로 요청을 보내고 응답을 돌려주는 정적 클래스. Supabase를 부르는 코드는 모두 이곳을 거친다.
public static class SupabaseApi
{
    // 프로젝트 주소와 공개 키. 공개 키는 게임에 넣어도 되는 키이고, 테이블은 RLS 정책이 지킨다.
    private const string BaseUrl = "https://scpjbyjnanwnulfszwel.supabase.co";
    private const string PublishableKey = "sb_publishable_CScdNAynWPaNY03lIGFRVg_05t9r3u5";

    // 로그인하면 받은 토큰과 계정 ID. 토큰이 있으면 요청에 붙여 RLS가 계정을 알게 한다.
    public static string AccessToken { get; set; }

    public static string UserId { get; set; }

    // 경로로 GET 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다.
    public static async UniTask<ServerResponse> GetAsync(string path)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path))
        {
            return await SendAsync(request, path, null);
        }
    }

    // JSON 본문을 실어 POST 요청을 보낸다. prefer는 Supabase의 Prefer 헤더(예: 있으면 고치기)다.
    public static async UniTask<ServerResponse> PostAsync(string path, string json, string prefer = null)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(BaseUrl + path, json, "application/json"))
        {
            return await SendAsync(request, path, prefer);
        }
    }

    private static async UniTask<ServerResponse> SendAsync(UnityWebRequest request, string path, string prefer)
    {
        // 공개 키는 늘 붙이고, 로그인한 뒤라면 토큰을, 아니면 공개 키를 Authorization에 붙인다.
        request.SetRequestHeader("apikey", PublishableKey);
        request.SetRequestHeader("Authorization", "Bearer " + (string.IsNullOrEmpty(AccessToken) ? PublishableKey : AccessToken));
        if (prefer != null)
        {
            request.SetRequestHeader("Prefer", prefer);
        }

        // 요청을 보내고 답이 올 때까지 기다린다. UniTask는 실패한 요청을 예외로 알린다.
        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            // 서버가 답한 실패는 호출한 쪽이 판단하므로, 닿지 못했거나 서버가 고장 났을 때만 경고를 남긴다.
            if (exception.ResponseCode == 0 || exception.ResponseCode >= 500)
            {
                Debug.LogWarning($"Supabase 요청에 실패했습니다: {path}, {exception.Error}");
            }
        }

        // 성공이든 실패든 상태 코드와 본문을 돌려준다. 닿지 못했으면 상태 코드가 0이다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }
}
