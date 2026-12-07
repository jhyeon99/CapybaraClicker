using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력 칸과 안내 글을 들고 로그인 버튼 클릭을 받는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 안내 글을 비우고 버튼 클릭을 구독한다.
        Initialize();
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        Unsubscribe();
    }

    private void Initialize()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 받는다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void Unsubscribe()
    {
        // 버튼이 남아 있으면 클릭 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 처리는 나중에 만든다.
    }
}
