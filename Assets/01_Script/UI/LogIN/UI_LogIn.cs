using System;
using System.Collections;
using Cysharp.Threading.Tasks;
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
    [SerializeField] private CanvasGroup _loginCanvasGroup;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _loadingText;
    [SerializeField] private Button _retryButton;

    // 가입과 로그인을 함께 처리하는 유스케이스.
    private readonly LogInOrRegisterUseCase _logInOrRegister = new LogInOrRegisterUseCase();

    // 입력을 검사할 이메일·비밀번호 명세.
    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    // 로그인부터 게임 씬 이동까지 처리하는 중이면 true다.
    private bool _isBusy;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 처음에는 로그인 화면만 보이고 로딩 화면과 다시 시도 버튼은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);
        _retryButton.gameObject.SetActive(false);

        // 로그인·다시 시도 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _retryButton.onClick.AddListener(OnRetryButtonClicked);

        // 데이터 불러오기를 다시 시도할 때마다 안내 글을 바꾼다.
        PlayerDataManager.Instance.OnLoadRetry += OnLoadRetry;

        // 두 칸의 글자가 바뀔 때마다 검사할 함수를 연결한다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 이메일 칸에서 Enter를 누르면 비밀번호 칸으로, 비밀번호 칸에서 누르면 로그인으로 이어간다.
        _emailInputField.onSubmit.AddListener(OnEmailSubmitted);
        _passwordInputField.onSubmit.AddListener(OnPasswordSubmitted);

        // 처음 입력 상태로 로그인 버튼을 켜거나 끈다.
        ValidateInputs();

        // 화면이 열리면 바로 이메일을 칠 수 있게 이메일 칸을 고르고 입력을 켠다.
        _emailInputField.Select();
        _emailInputField.ActivateInputField();
    }

    private void OnDestroy()
    {
        // 로그인 버튼 클릭 연결을 끊는다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 다시 시도 버튼 클릭 연결을 끊는다.
        if (_retryButton != null)
        {
            _retryButton.onClick.RemoveListener(OnRetryButtonClicked);
        }

        // 재시도 알림 구독을 끊는다.
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnLoadRetry -= OnLoadRetry;
        }

        // 두 칸의 글자 변경 연결을 끊는다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
            _emailInputField.onSubmit.RemoveListener(OnEmailSubmitted);
        }

        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
            _passwordInputField.onSubmit.RemoveListener(OnPasswordSubmitted);
        }
    }

    private void OnEmailSubmitted(string email)
    {
        // 비밀번호 칸을 고르고 바로 글자를 칠 수 있게 입력을 켠다.
        _passwordInputField.Select();
        _passwordInputField.ActivateInputField();
    }

    private void OnPasswordSubmitted(string password)
    {
        // 로그인 버튼을 누를 수 있는 상태가 아니면 아무것도 하지 않는다.
        if (_isBusy || !_loginButton.interactable)
        {
            return;
        }

        // 로그인 버튼을 누른 것처럼 처리한다.
        OnLoginButtonClicked();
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
        // 이미 처리하는 중이면 다시 처리하지 않는다.
        if (_isBusy)
        {
            return;
        }

        // 처리하는 동안 로그인 화면의 입력과 버튼을 모두 막는다.
        SetLoginLocked(true);

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 맡긴다.
        AuthResult result;
        try
        {
            result = await _logInOrRegister.Execute(_emailInputField.text, _passwordInputField.text);
        }
        catch (Exception e)
        {
            // 요청 중 예외가 나면 원인을 남기고 다시 입력할 수 있게 푼다.
            Debug.LogException(e);
            _messageText.text = GetFailMessage(null);
            SetLoginLocked(false);
            return;
        }

        // 실패하면 이유를 안내 글에 보여 주고 다시 입력할 수 있게 푼다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            SetLoginLocked(false);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 로그인 화면을 끄고 로딩 화면을 켠 뒤 플레이어 데이터를 불러온다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        await LoadPlayerDataAsync();
    }

    private async void OnRetryButtonClicked()
    {
        // 데이터 불러오기를 처음부터 다시 한다.
        await LoadPlayerDataAsync();
    }

    private void OnLoadRetry(int retryCount)
    {
        // 몇 번째 재시도인지 안내 글에 보인다.
        _loadingText.text = $"다시 시도하는 중... ({retryCount}/{PlayerDataManager.MaxRetryCount})";
    }

    private async UniTask LoadPlayerDataAsync()
    {
        // 진행률을 보이고 다시 시도 버튼은 숨긴 채 불러오기 시작을 알린다.
        ShowLoadFailed(false);
        ShowProgress(0f);
        _loadingText.text = "데이터를 불러오는 중...";

        // 매니저가 재시도까지 마친 결과를 받고, 성공하면 업그레이드 스펙도 불러온다.
        bool isLoaded = await PlayerDataManager.Instance.LoadAsync()
            && await UpgradeSpecManager.Instance.LoadAsync();

        // 끝내 실패하면 안내 글과 다시 시도 버튼을 보인다.
        if (!isLoaded)
        {
            _loadingText.text = "데이터를 불러오지 못했어요";
            ShowLoadFailed(true);
            return;
        }

        // 성공하면 게임 씬을 불러온다.
        _loadingText.text = "로딩 중...";
        StartCoroutine(LoadGameScene());
    }

    private void SetLoginLocked(bool isLocked)
    {
        // 처리 중 상태를 기억하고 로그인 화면 전체의 입력을 막거나 푼다.
        _isBusy = isLocked;
        _loginCanvasGroup.interactable = !isLocked;
    }

    private void ShowLoadFailed(bool isFailed)
    {
        // 실패하면 진행률을 숨기고 다시 시도 버튼을 보인다. 아니면 반대로 한다.
        _progressSlider.gameObject.SetActive(!isFailed);
        _progressText.gameObject.SetActive(!isFailed);
        _retryButton.gameObject.SetActive(isFailed);
    }

    private IEnumerator LoadGameScene()
    {
        // 진행률을 0부터 보인다.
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
