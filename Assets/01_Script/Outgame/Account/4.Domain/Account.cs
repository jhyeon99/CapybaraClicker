using System;

// 가입이나 로그인에 쓰는 이메일과 비밀번호를 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 객체.
public sealed class Account
{
    private static readonly EmailSpecification EmailSpec = new EmailSpecification();
    private static readonly PasswordSpecification PasswordSpec = new PasswordSpecification();

    public string Email { get; }

    public string Password { get; }

    public Account(string email, string password)
    {
        // 이메일이 비어 있으면 만들 수 없다.
        if (email == null)
        {
            throw new ArgumentNullException(nameof(email), EmailSpec.ErrorMessage);
        }

        // 앞뒤 공백을 지우고 소문자로 맞춘다.
        string normalizedEmail = email.Trim().ToLowerInvariant();

        // 이메일 명세에 묻고, 틀리면 명세의 오류 메시지로 막는다.
        if (!EmailSpec.IsSatisfiedBy(normalizedEmail))
        {
            throw new ArgumentException(EmailSpec.ErrorMessage, nameof(email));
        }

        // 비밀번호 명세에 묻고, 틀리면 명세의 오류 메시지로 막는다.
        if (!PasswordSpec.IsSatisfiedBy(password))
        {
            throw new ArgumentException(PasswordSpec.ErrorMessage, nameof(password));
        }

        Email = normalizedEmail;
        Password = password;
    }
}
