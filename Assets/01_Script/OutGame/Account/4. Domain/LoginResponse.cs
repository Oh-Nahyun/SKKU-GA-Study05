using System;

// 로그인·가입 응답 JSON을 그대로 받는 클래스. 필드 이름은 서버 JSON 키와 같아야 한다.
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
