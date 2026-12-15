using System;

// 가입과 로그인 요청에 담아 서버로 보낼 본문. JsonUtility가 필드 이름을 JSON 키로 쓰므로 서버의 키와 같게 짓는다.
[Serializable]
public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        // 보낼 이메일과 비밀번호를 담는다.
        this.email = email;
        this.password = password;
    }
}
