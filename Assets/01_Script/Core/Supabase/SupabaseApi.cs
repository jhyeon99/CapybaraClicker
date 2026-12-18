using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// Supabase(Auth와 테이블 REST API)에 바로 요청을 보내고 응답을 돌려주는 정적 클래스. Supabase를 부르는 코드는 모두 이곳을 거친다.
// 로그인 세션(토큰)도 들고 있다가, 토큰이 만료돼 401이 오면 refresh_token으로 갱신하고 한 번 다시 보낸다.
public static class SupabaseApi
{
    // 프로젝트 주소와 공개 키. 공개 키는 게임에 넣어도 되는 키이고, 테이블은 RLS 정책이 지킨다.
    private const string BaseUrl = "https://scpjbyjnanwnulfszwel.supabase.co";
    private const string PublishableKey = "sb_publishable_CScdNAynWPaNY03lIGFRVg_05t9r3u5";
    private const string RefreshPath = "/auth/v1/token?grant_type=refresh_token";
    private const long Unauthorized = 401;

    // 다음에 켰을 때 자동 로그인하도록 refresh_token을 남겨 두는 PlayerPrefs 키.
    private const string SavedRefreshTokenKey = "SupabaseSession_RefreshToken";

    // 갱신 중이면 그 작업. 저장이 여러 번 겹쳐도 갱신은 한 번만 한다.
    private static UniTask<bool>? _refreshing;

    // 로그인하면 받은 토큰과 계정 ID. 토큰이 있으면 요청에 붙여 RLS가 계정을 알게 한다.
    public static string AccessToken { get; private set; }

    public static string UserId { get; private set; }

    public static string Email { get; private set; }

    private static string RefreshToken { get; set; }

    // 가입·로그인·갱신 응답 {"access_token", "refresh_token", "user": {"id"}}에서 쓰는 값만 읽는다.
    [Serializable]
    private class SessionResponse
    {
        public string access_token;
        public string refresh_token;
        public UserResponse user;
    }

    [Serializable]
    private class UserResponse
    {
        public string id;
        public string email;
    }

    [Serializable]
    private class RefreshRequest
    {
        public string refresh_token;
    }

    // 응답 본문에서 세션을 꺼내 남긴다. 토큰이나 계정 ID가 없으면 남기지 않고 false다.
    public static bool TrySetSession(string body)
    {
        SessionResponse session;
        try
        {
            session = JsonUtility.FromJson<SessionResponse>(body);
        }
        catch (ArgumentException)
        {
            return false;
        }

        if (session == null || string.IsNullOrEmpty(session.access_token) || session.user == null || string.IsNullOrEmpty(session.user.id))
        {
            return false;
        }

        AccessToken = session.access_token;
        RefreshToken = session.refresh_token;
        UserId = session.user.id;
        Email = session.user.email;

        // 갱신할 때마다 새 refresh_token이 오므로 매번 덮어 쓴다.
        PlayerPrefs.SetString(SavedRefreshTokenKey, RefreshToken ?? string.Empty);
        PlayerPrefs.Save();
        return true;
    }

    // 로그아웃하면 세션을 버린다.
    public static void ClearSession()
    {
        AccessToken = null;
        RefreshToken = null;
        UserId = null;
        Email = null;

        // 남겨 둔 refresh_token도 지워 다음에 자동 로그인하지 않게 한다.
        PlayerPrefs.DeleteKey(SavedRefreshTokenKey);
        PlayerPrefs.Save();
    }

    // 남겨 둔 refresh_token으로 새 세션을 받는다. 남긴 것이 없거나 만료됐으면 false다.
    public static async UniTask<bool> TryRestoreSessionAsync()
    {
        // 남긴 것이 없으면 할 수 없다.
        RefreshToken = PlayerPrefs.GetString(SavedRefreshTokenKey, string.Empty);
        if (RefreshToken.Length == 0)
        {
            return false;
        }

        // 갱신에 실패하면 쓸 수 없는 토큰이므로 지운다.
        if (await RequestRefreshAsync())
        {
            return true;
        }

        ClearSession();
        return false;
    }

    // 경로로 GET 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다.
    public static UniTask<ServerResponse> GetAsync(string path)
    {
        return SendWithRefreshAsync(() => UnityWebRequest.Get(BaseUrl + path), path, null);
    }

    // JSON 본문을 실어 POST 요청을 보낸다. prefer는 Supabase의 Prefer 헤더(예: 있으면 고치기)다.
    public static UniTask<ServerResponse> PostAsync(string path, string json, string prefer = null)
    {
        return SendWithRefreshAsync(() => UnityWebRequest.Post(BaseUrl + path, json, "application/json"), path, prefer);
    }

    private static async UniTask<ServerResponse> SendWithRefreshAsync(Func<UnityWebRequest> createRequest, string path, string prefer)
    {
        // 보낸 토큰을 기억해 두고 보낸다.
        string sentToken = AccessToken;
        ServerResponse response = await SendAsync(createRequest, path, prefer);

        // 로그인한 상태에서 401이 오면 토큰이 만료된 것이다. 갱신에 성공하면 같은 요청을 한 번만 다시 보낸다.
        if (response.StatusCode == Unauthorized && sentToken != null && await RefreshAsync(sentToken))
        {
            response = await SendAsync(createRequest, path, prefer);
        }

        return response;
    }

    private static async UniTask<bool> RefreshAsync(string expiredToken)
    {
        // 그 사이 다른 요청이 이미 갱신했으면 새 토큰으로 다시 보내면 된다.
        if (AccessToken != expiredToken)
        {
            return AccessToken != null;
        }

        // 이미 갱신 중이면 그 결과를 같이 기다린다.
        if (_refreshing == null)
        {
            _refreshing = RequestRefreshAsync().Preserve();
        }

        bool isRefreshed = await _refreshing.Value;
        _refreshing = null;
        return isRefreshed;
    }

    private static async UniTask<bool> RequestRefreshAsync()
    {
        // 갱신할 토큰이 없으면 할 수 없다.
        if (string.IsNullOrEmpty(RefreshToken))
        {
            return false;
        }

        // refresh_token으로 새 세션을 받는다. 갱신 요청 자체는 다시 갱신하지 않는다.
        string json = JsonUtility.ToJson(new RefreshRequest { refresh_token = RefreshToken });
        ServerResponse response = await SendAsync(() => UnityWebRequest.Post(BaseUrl + RefreshPath, json, "application/json"), RefreshPath, null);
        if (response.IsSuccess && TrySetSession(response.Body))
        {
            return true;
        }

        Debug.LogWarning($"로그인 토큰을 갱신하지 못했습니다: {response.StatusCode}");
        return false;
    }

    private static async UniTask<ServerResponse> SendAsync(Func<UnityWebRequest> createRequest, string path, string prefer)
    {
        // 요청은 한 번만 보낼 수 있으므로 보낼 때마다 새로 만든다.
        using (UnityWebRequest request = createRequest())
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
}
