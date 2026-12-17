using UnityEngine;
using Cysharp.Threading.Tasks;

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", JsonUtility.ToJson(request));

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }
        else if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", JsonUtility.ToJson(request));

        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }
        else if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public void LogOut()
    {
        return;
    }
}
