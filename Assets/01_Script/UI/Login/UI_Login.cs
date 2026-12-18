using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 게임 씬을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "SampleScene";

    // Unity는 씬 불러오기를 0.9까지 진행한 뒤 활성화하므로 이 값으로 나눠 0~1로 맞춘다.
    private const float LoadProgressMax = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    // 데이터를 끝내 불러오지 못했을 때 게임 재시작을 안내하는 팝업.
    [SerializeField] private GameObject _restartPopup;
    [SerializeField] private Button _restartButton;

    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();
    private readonly LoginOrRegisterUseCase _loginOrRegisterUseCase = new LoginOrRegisterUseCase();

    // 가입·로그인 응답을 기다리는 중인지. 기다리는 동안 다시 누르거나 글자를 바꾸지 못하게 한다.
    private bool _isRequesting;

    private bool _isLoading;

    private void Start()
    {
        // 화면을 처음 상태로 맞추고 버튼 클릭과 입력 변경을 구독한다.
        Initialize();
    }

    private void OnDestroy()
    {
        // 버튼 클릭과 입력 변경 구독을 해제한다.
        Unsubscribe();
    }

    private void Initialize()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 화면을 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);
        _restartPopup.SetActive(false);

        // 로그인 버튼 클릭을 받는다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _restartButton.onClick.AddListener(OnRestartButtonClicked);

        // 두 칸에 글자를 칠 때마다 검사한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 지금 글자로 안내 글과 버튼을 한 번 맞춘다.
        RefreshValidation();

        // 지난번 로그인이 남아 있으면 이어서 들어간다.
        TryAutoLogin();
    }

    // Start에서 기다릴 수 없으므로 async void로 받고, 안에서 예외를 모두 잡는다.
    private async void TryAutoLogin()
    {
        // 기다리는 동안 버튼과 두 칸을 잠그고 안내 글을 보여 준다.
        SetRequesting(true);
        _messageText.text = "자동 로그인 중...";

        // 남은 로그인이 있는지 묻는다. 실패해 던져진 예외는 여기서 잡는다.
        bool isLoggedIn;
        try
        {
            isLoggedIn = await AccountManager.Instance.TryAutoLoginAsync();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            isLoggedIn = false;
        }

        // 기다리는 동안 화면이 사라졌으면 UI를 건드리지 않는다.
        if (this == null)
        {
            return;
        }

        // 이어 갈 로그인이 없으면 잠금을 풀고 직접 로그인하게 한다.
        if (!isLoggedIn)
        {
            SetRequesting(false);
            _messageText.text = string.Empty;
            return;
        }

        // 이어 가면 직접 로그인했을 때와 같이 데이터를 불러오고 게임 씬으로 간다.
        await EnterGameAsync();
    }

    private void Unsubscribe()
    {
        // 버튼이 남아 있으면 클릭 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 재시작 버튼이 남아 있으면 클릭 구독을 해제한다.
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        }

        // 이메일 칸이 남아 있으면 글자 변경 구독을 해제한다.
        if (_emailInput != null)
        {
            _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        }

        // 비밀번호 칸이 남아 있으면 글자 변경 구독을 해제한다.
        if (_passwordInput != null)
        {
            _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 어느 칸이 바뀌든 두 칸을 다시 검사한다.
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        // 두 칸의 지금 글자를 읽는다.
        string email = _emailInput.text;
        string password = _passwordInput.text;

        // 글자를 친 칸만 명세에 물어 틀린 곳의 안내문을 고른다(이메일을 먼저 본다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 응답을 기다리거나 불러오는 중이 아니고, 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isRequesting && !_isLoading && _loginOrRegisterUseCase.CanExecute(email, password);
    }

    // 버튼 이벤트는 반환값을 받을 수 없으므로 async void로 받고, 안에서 예외를 모두 잡는다.
    private async void OnLoginButtonClicked()
    {
        // 응답을 기다리는 중이거나 게임 씬을 불러오는 중이면 다시 하지 않는다.
        if (_isRequesting || _isLoading)
        {
            return;
        }

        // 두 칸이 명세를 지키지 않으면 하지 않는다.
        string email = _emailInput.text;
        string password = _passwordInput.text;
        if (!_loginOrRegisterUseCase.CanExecute(email, password))
        {
            return;
        }

        // 기다리는 동안 버튼과 두 칸을 잠그고 안내 글을 보여 준다.
        SetRequesting(true);
        _messageText.text = "로그인 중...";

        // 유스케이스에 가입 또는 로그인을 맡기고 응답을 기다린다. 실패해 던져진 예외는 여기서 잡는다.
        AuthResult result;
        try
        {
            result = await _loginOrRegisterUseCase.ExecuteAsync(email, password);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            if (this != null)
            {
                SetRequesting(false);
                _messageText.text = "로그인 중 오류가 발생했습니다. 다시 시도해 주세요.";
            }

            return;
        }

        // 기다리는 동안 화면이 사라졌으면 UI를 건드리지 않는다.
        if (this == null)
        {
            return;
        }

        // 실패하면 잠금을 풀고 이유를 안내 글에 보여 준 뒤 끝낸다.
        if (!result.IsSuccess)
        {
            SetRequesting(false);
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 데이터를 불러오고 게임 씬으로 간다.
        await EnterGameAsync();
    }

    // 로그인한 뒤 데이터와 기획 표를 불러오고 게임 씬을 연다. 끝내 실패하면 재시작 팝업을 보인다.
    private async UniTask EnterGameAsync()
    {
        // 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 데이터를 불러오는 동안 로그인 화면을 숨겨 다른 버튼을 누르지 못하게 한다(잠금도 풀지 않는다).
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        _progressSlider.value = 0f;
        _progressText.text = "데이터 불러오는 중...";

        // 실패하면 저장소가 3번까지 다시 해 본다.
        bool isLoaded = await PlayerDataManager.Instance.LoadAsync(AccountManager.Instance.Email)
            && await LoadGameTablesAsync();
        if (this == null)
        {
            return;
        }

        // 끝내 실패하면 게임 재시작을 안내한다.
        if (!isLoaded)
        {
            _loadingPanel.SetActive(false);
            _restartPopup.SetActive(true);
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다(씬이 바뀌므로 잠금은 풀지 않는다).
        StartCoroutine(LoadGameSceneRoutine());
    }

    // 모두가 같이 쓰는 기획 표를 서버에서 받는다. 3번 모두 실패하면 false다.
    private static async UniTask<bool> LoadGameTablesAsync()
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                await ServerGameTables.LoadAsync();
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"기획 표를 받지 못했습니다 ({attempt}/3): {exception.Message}");
            }

            // 다음 시도 전에 1초 기다린다.
            if (attempt < 3)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1), ignoreTimeScale: true);
            }
        }

        return false;
    }

    private void OnRestartButtonClicked()
    {
        // 로그아웃하고 로그인 씬을 처음부터 다시 연다.
        AccountManager.Instance.Logout();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetRequesting(bool isRequesting)
    {
        // 응답 대기 상태를 기록한다.
        _isRequesting = isRequesting;

        // 기다리는 동안에는 두 칸에 글자를 바꾸지 못하게 한다.
        _emailInput.interactable = !isRequesting;
        _passwordInput.interactable = !isRequesting;

        // 버튼은 대기 상태와 지금 글자를 함께 보고 정한다.
        _loginButton.interactable = !isRequesting && !_isLoading && _loginOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text);
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중임을 표시하고 버튼을 막아 두 번 불러오지 않게 한다.
        _isLoading = true;
        _loginButton.interactable = false;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0으로 맞춘다.
        SetProgress(0f);

        // 게임 씬을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 그린다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / LoadProgressMax));
            yield return null;
        }
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string ToFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 화면에 보일 한국어 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            case AuthFailReason.ServerUnavailable:
                return "서버에 연결할 수 없습니다. 잠시 후 다시 시도해 주세요.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
