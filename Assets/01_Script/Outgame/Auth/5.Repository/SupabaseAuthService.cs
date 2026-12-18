using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// Supabase Auth에 바로 가입·로그인하고, 받은 세션을 SupabaseApi에 남기는 일반 클래스.
public class SupabaseAuthService : IAuthService
{
    private const string SignUpPath = "/auth/v1/signup";
    private const string LoginPath = "/auth/v1/token?grant_type=password";

    // Supabase Auth가 실패 이유로 돌려주는 코드.
    private const string UserAlreadyExists = "user_already_exists";
    private const string InvalidCredentials = "invalid_credentials";

    // 실패 응답 {"error_code": ...}에서 이유만 읽는다.
    [Serializable]
    private class ErrorResponse
    {
        public string error_code;
    }

    public async UniTask<AuthResult> RegisterAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 메일 확인을 껐으므로 가입하면 바로 로그인된 토큰이 온다.
        ServerResponse response = await SupabaseApi.PostAsync(SignUpPath, ToJson(account));
        if (response.IsSuccess && SupabaseApi.TrySetSession(response.Body))
        {
            return AuthResult.Success();
        }

        // 이미 가입된 이메일이면 그 이유를 알린다.
        if (ReadErrorCode(response) == UserAlreadyExists)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 실패는 Supabase에 닿지 못했거나 처리하지 못한 것이다.
        return AuthResult.Fail(AuthFailReason.ServerUnavailable);
    }

    public async UniTask<AuthResult> LoginAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이메일과 비밀번호로 토큰을 받는다.
        ServerResponse response = await SupabaseApi.PostAsync(LoginPath, ToJson(account));
        if (response.IsSuccess && SupabaseApi.TrySetSession(response.Body))
        {
            return AuthResult.Success();
        }

        // 가입을 먼저 해 본 뒤에만 로그인하므로 틀린 계정 정보는 비밀번호가 틀린 것으로 본다.
        if (ReadErrorCode(response) == InvalidCredentials)
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        return AuthResult.Fail(AuthFailReason.ServerUnavailable);
    }

    public async UniTask<string> RestoreAsync()
    {
        // 남겨 둔 세션을 갱신해 이어 가고, 그 계정의 이메일을 돌려준다.
        return await SupabaseApi.TryRestoreSessionAsync() ? SupabaseApi.Email : null;
    }

    public void Logout()
    {
        // 들고 있던 세션(토큰과 계정 ID)을 버린다.
        SupabaseApi.ClearSession();
    }

    private static string ReadErrorCode(ServerResponse response)
    {
        // 닿지 못했거나 본문이 JSON이 아니면 이유를 알 수 없다.
        try
        {
            return JsonUtility.FromJson<ErrorResponse>(response.Body)?.error_code;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    // 계정을 Supabase Auth가 읽는 {"email": ..., "password": ...} 본문으로 바꾼다.
    private static string ToJson(Account account)
    {
        return JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
    }
}
