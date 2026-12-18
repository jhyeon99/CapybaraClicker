using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 요청을 보내고 응답을 돌려주는 정적 클래스. 서버를 부르는 코드는 모두 이곳을 거친다.
public static class ServerApi
{
    // 내 컴퓨터에서 켠 게임 서버의 주소.
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 로그인하면 받은 토큰. 있으면 모든 요청에 붙여 서버가 계정을 알게 한다.
    public static string AccessToken { get; set; }

    // 경로로 GET 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다.
    public static async UniTask<ServerResponse> GetAsync(string path)
    {
        // 주소로 GET 요청을 만든다. using이 끝나면 요청이 잡고 있던 메모리를 돌려준다.
        using (UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path))
        {
            // 요청을 보내고 답을 기다린 뒤 결과를 돌려준다.
            return await SendAsync(request, path);
        }
    }

    // JSON 본문을 실어 POST 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다.
    public static async UniTask<ServerResponse> PostAsync(string path, string json)
    {
        // 셋째 값은 본문이 JSON이라는 표시다.
        using (UnityWebRequest request = UnityWebRequest.Post(BaseUrl + path, json, "application/json"))
        {
            // 요청을 보내고 답을 기다린 뒤 결과를 돌려준다.
            return await SendAsync(request, path);
        }
    }

    private static async UniTask<ServerResponse> SendAsync(UnityWebRequest request, string path)
    {
        // 로그인한 뒤라면 토큰을 붙인다.
        if (!string.IsNullOrEmpty(AccessToken))
        {
            request.SetRequestHeader("Authorization", "Bearer " + AccessToken);
        }

        // 요청을 보내고 답이 올 때까지 기다린다. UniTask는 실패한 요청을 예외로 알린다.
        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            // 400·401처럼 서버가 답한 실패는 호출한 쪽이 상태 코드로 판단하므로, 서버에 닿지 못했거나 서버가 고장 났을 때만 경고를 남긴다.
            if (exception.ResponseCode == 0 || exception.ResponseCode >= 500)
            {
                Debug.LogWarning($"서버 요청에 실패했습니다: {path}, {exception.Error}");
            }
        }

        // 성공이든 실패든 상태 코드와 본문을 돌려준다. 서버에 닿지 못했으면 상태 코드가 0이다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }
}
