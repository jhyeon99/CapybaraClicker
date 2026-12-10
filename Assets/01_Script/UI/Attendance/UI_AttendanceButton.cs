using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 출석 창을 열고, 씬에 들어올 때 받을 보상이 있으면 한 번 저절로 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼을 잇고 오늘 받을 수 있으면 창을 한 번 연다.
        Initialize();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다.
        _button.onClick.RemoveListener(_popup.Open);
    }

    private void Initialize()
    {
        // 누르면 창이 열리게 한다.
        _button.onClick.AddListener(_popup.Open);

        // 이 접속에서 처음 들어왔을 때 받을 수 있으면 저절로 연다.
        if (AttendanceManager.Instance.CanClaim)
        {
            _popup.Open();
        }
    }
}
