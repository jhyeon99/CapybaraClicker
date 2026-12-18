using Cysharp.Threading.Tasks;

// 인증 서비스로 가입과 로그인을 맡기고, 로그인한 계정의 이메일을 들고 있는 싱글톤 클래스.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    public bool IsLoggedIn => Email != null;

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 게임 서버로 가입과 로그인을 하는 인증 서비스를 만든다.
        _authService = new SupabaseAuthService();
    }

    public async UniTask<AuthResult> LoginAsync(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 응답을 기다린다.
        AuthResult result = await _authService.LoginAsync(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async UniTask<AuthResult> RegisterAsync(Account account)
    {
        // 인증 서비스에 가입을 맡기고 응답을 기다린다.
        AuthResult result = await _authService.RegisterAsync(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    // 지난번 로그인을 이어서 로그인한다. 이어 가면 true다.
    public async UniTask<bool> TryAutoLoginAsync()
    {
        // 인증 서비스에 이어 갈 로그인이 있는지 묻는다.
        string email = await _authService.RestoreAsync();

        // 있으면 그 계정의 이메일을 들고 있는다.
        if (email != null)
        {
            Email = email;
        }

        return email != null;
    }

    public void Logout()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        _authService.Logout();

        // 들고 있던 이메일을 비운다.
        Email = null;
    }
}
