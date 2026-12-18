using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 가입·로그인 API에 계정을 보내고, 돌아온 상태 코드를 인증 결과로 바꾸는 일반 클래스.
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LoginPath = "/auth/login";

    // 서버가 실패를 알리는 상태 코드.
    private const long BadRequest = 400;
    private const long Unauthorized = 401;

    public async UniTask<AuthResult> RegisterAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 계정을 JSON 본문에 담아 가입 API로 보내고 답을 기다린다.
        ServerResponse response = await ServerApi.PostAsync(RegisterPath, ToJson(account));

        // 성공하면 가입 성공을 알린다.
        if (response.IsSuccess)
        {
            return AuthResult.Success();
        }

        // 400은 이미 가입된 이메일이다.
        if (response.StatusCode == BadRequest)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 실패는 서버에 닿지 못했거나 서버가 처리하지 못한 것이다.
        return AuthResult.Fail(AuthFailReason.ServerUnavailable);
    }

    public async UniTask<AuthResult> LoginAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 계정을 JSON 본문에 담아 로그인 API로 보내고 답을 기다린다.
        ServerResponse response = await ServerApi.PostAsync(LoginPath, ToJson(account));

        // 성공하면 받은 토큰을 다음 요청에 쓰도록 남기고 로그인 성공을 알린다.
        if (response.IsSuccess)
        {
            ServerApi.AccessToken = JsonUtility.FromJson<LoginResponse>(response.Body).access_token;
            return AuthResult.Success();
        }

        // 401은 없는 이메일이거나 비밀번호가 틀린 것이다. 가입을 먼저 해 본 뒤에만 로그인하므로 비밀번호가 틀린 것으로 본다.
        if (response.StatusCode == Unauthorized)
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        // 그 밖의 실패는 서버에 닿지 못했거나 서버가 처리하지 못한 것이다.
        return AuthResult.Fail(AuthFailReason.ServerUnavailable);
    }

    public void Logout()
    {
        // 서버에 알릴 것은 없고, 들고 있던 토큰만 버린다.
        ServerApi.AccessToken = null;
    }

    // 로그인 응답 {"email": ..., "access_token": ...}에서 토큰만 읽는다.
    [Serializable]
    private class LoginResponse
    {
        public string access_token;
    }

    // 계정을 서버가 읽는 {"email": ..., "password": ...} 본문으로 바꾸는 유일한 곳.
    private static string ToJson(Account account)
    {
        return JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
    }
}
