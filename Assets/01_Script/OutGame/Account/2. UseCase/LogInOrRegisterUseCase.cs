using System;
using Cysharp.Threading.Tasks;

// 이메일과 비밀번호로 먼저 가입을 해 보고, 이미 가입된 이메일이면 로그인하는 시나리오.
public class LogInOrRegisterUseCase
{
    // 가입이나 로그인을 맡을 AccountManager가 있어야 실행할 수 있다.
    public bool CanExecute()
    {
        return AccountManager.Instance != null;
    }

    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 실행할 수 없으면 막는다.
        if (!CanExecute())
        {
            throw new InvalidOperationException("AccountManager가 없어 가입이나 로그인을 할 수 없습니다.");
        }

        // 입력으로 계정 값을 만든다.
        Account account = new Account(email, password);

        // 먼저 가입을 해 본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = await AccountManager.Instance.Register(account);

        // 이미 가입된 이메일이면 같은 계정으로 로그인한다.
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        // 가입이나 로그인 결과를 돌려준다.
        return result;
    }
}
