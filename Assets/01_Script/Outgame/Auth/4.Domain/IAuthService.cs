using Cysharp.Threading.Tasks;

// 가입과 로그인, 로그아웃을 맡는 인증 서비스의 약속.
// 서버의 답은 기다려야 하므로 가입과 로그인은 결과를 UniTask로 돌려주는 비동기 약속이다.
public interface IAuthService
{
    // 새 계정을 가입시킨다. 이미 있는 이메일이면 실패 결과를 돌려준다.
    UniTask<AuthResult> RegisterAsync(Account account);

    // 계정으로 로그인한다. 없는 이메일이거나 비밀번호가 다르면 실패 결과를 돌려준다.
    UniTask<AuthResult> LoginAsync(Account account);

    // 지난번 로그인을 이어서 로그인한다. 이어 갈 로그인이 없으면 null, 있으면 그 계정의 이메일을 돌려준다.
    UniTask<string> RestoreAsync();

    // 로그아웃한다.
    void Logout();
}
