using Cysharp.Threading.Tasks;

// 로그인 버튼 한 번으로, 처음 쓰는 이메일은 가입하고 가입한 이메일은 로그인하는 유스케이스 클래스.
public class LoginOrRegisterUseCase
{
    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

    public bool CanExecute(string email, string password)
    {
        // 이메일과 비밀번호가 모두 명세를 지킬 때만 할 수 있다.
        return _emailSpecification.IsSatisfiedBy(email) && _passwordSpecification.IsSatisfiedBy(password);
    }

    public async UniTask<AuthResult> ExecuteAsync(string email, string password)
    {
        // 두 글자로 Account를 만든다(명세를 어기면 Account가 예외를 던지므로 CanExecute가 참일 때만 부른다).
        Account account = new Account(email, password);

        // 먼저 가입을 해 보고 응답을 기다린다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = await AccountManager.Instance.RegisterAsync(account);

        // 이미 가입된 이메일이면 같은 Account로 로그인하고 응답을 기다린다.
        if (!result.IsSuccess && result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LoginAsync(account);
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}
