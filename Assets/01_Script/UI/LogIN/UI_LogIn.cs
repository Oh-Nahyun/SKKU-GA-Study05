using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 게임 씬을 여는 UI 클래스.
public class UI_LogIn : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 비동기 불러오기는 씬 활성화 전까지 진행률이 0.9에서 멈춘다.
    private const float LoadedProgress = 0.9f;

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    // 가입과 로그인을 함께 처리하는 유스케이스.
    private readonly LogInOrRegisterUseCase _logInOrRegister = new LogInOrRegisterUseCase();

    // 입력을 검사할 이메일·비밀번호 명세.
    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    // 게임 씬을 불러오는 중이면 true다.
    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 처음에는 로그인 화면만 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸의 글자가 바뀔 때마다 검사할 함수를 연결한다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 처음 입력 상태로 로그인 버튼을 켜거나 끈다.
        ValidateInputs();
    }

    private void OnDestroy()
    {
        // 로그인 버튼 클릭 연결을 끊는다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 두 칸의 글자 변경 연결을 끊는다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        }

        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string changedText)
    {
        // 어느 칸이 바뀌든 두 칸을 함께 다시 검사한다.
        ValidateInputs();
    }

    private void ValidateInputs()
    {
        // 두 칸이 각각 명세를 지키는지 본다.
        bool isEmailValid = _emailSpecification.IsSatisfiedBy(_emailInputField.text);
        bool isPasswordValid = _passwordSpecification.IsSatisfiedBy(_passwordInputField.text);

        // 글자를 넣은 칸 중 틀린 칸의 이유를 이메일부터 안내 글에 보여 준다. 아직 비어 있는 칸은 탓하지 않는다.
        if (!isEmailValid && !string.IsNullOrEmpty(_emailInputField.text))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!isPasswordValid && !string.IsNullOrEmpty(_passwordInputField.text))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 두 칸이 모두 맞을 때만 로그인 버튼을 켠다.
        _loginButton.interactable = isEmailValid && isPasswordValid;
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 다시 처리하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 맡긴다.
        AuthResult result = await _logInOrRegister.Execute(_emailInputField.text, _passwordInputField.text);

        // 실패하면 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        try
        {
            await PlayerDataManager.Instance.LoadAsync();

            // 로딩 화면을 보이며 게임 씬을 불러온다.
            StartCoroutine(LoadGameScene());
        }
        catch (Exception e)
        {
            // 불러오기에 실패한 원인을 Console에 남긴다.
            Debug.LogException(e);

            // TODO : 여러 문제로 데이터 불러오기에 실패한다면??
            // 1. 3번 정도 재시도를 한다.
            // 2. 그래도 실패한다면 안내 팝업과 함께 게임 재시작을 유도한다.
            // 3. 최안 : 새 데이터로 덮어쓴다.
        }
    }

    private IEnumerator LoadGameScene()
    {
        // 불러오는 중임을 표시해 두 번 불러오지 않게 한다.
        _isLoading = true;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 게임 씬을 비동기로 불러오되, 다 불러올 때까지 넘어가지 않는다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 불러오는 동안 매 프레임 진행률을 보인다.
        while (operation.progress < LoadedProgress)
        {
            ShowProgress(operation.progress / LoadedProgress);
            yield return null;
        }

        // 다 불러왔으면 100%를 보이고 게임 씬으로 넘어간다.
        ShowProgress(1f);
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        // 슬라이더와 「72%」 꼴 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string GetFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 보여 줄 한국어 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
