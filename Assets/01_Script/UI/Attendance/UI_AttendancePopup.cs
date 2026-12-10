using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 7칸과 버튼·안내문을 그리고 보상 수령을 잇는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "내일 다시 오세요.";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    private ClaimAttendanceUseCase _claimUseCase;
    private bool _isInitialized;

    private void Awake()
    {
        // 유스케이스를 만들고 버튼을 잇는다.
        Initialize();
    }

    private void OnEnable()
    {
        // 열릴 때 이벤트를 구독하고 현재 날짜로 다시 그린다.
        Subscribe();
    }

    private void OnDisable()
    {
        // 닫히면 이벤트 구독을 해제한다.
        Unsubscribe();
    }

    public void Open()
    {
        // 창을 켠다. 그리기는 OnEnable이 한다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void Initialize()
    {
        // 한 번만 초기화한다.
        if (_isInitialized)
        {
            return;
        }

        _isInitialized = true;
        _claimUseCase = new ClaimAttendanceUseCase();
        _claimButton.onClick.AddListener(OnClaimClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void Subscribe()
    {
        // 비활성 상태로 시작한 창도 첫 열림에서 초기화되도록 보장한다.
        Initialize();
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();
    }

    private void Unsubscribe()
    {
        // 매니저가 남아 있으면 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnClaimClicked()
    {
        // 보상을 받는다. 화면은 변경 이벤트가 다시 그린다.
        _claimUseCase.Execute();
    }

    private void Refresh()
    {
        // 칸마다 보상과 상태를 그린다.
        AttendanceManager manager = AttendanceManager.Instance;
        int checkedCount = manager.CheckedCount;
        int? claimableDay = manager.ClaimableDay;
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = manager.GetReward(day);
            Sprite coin = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
            _slots[i].Render(day, reward, coin, day <= checkedCount, claimableDay == day);
        }

        // 버튼과 안내문을 유스케이스 판정에 맞춘다.
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? ClaimableMessage : ClaimedMessage;
    }
}
