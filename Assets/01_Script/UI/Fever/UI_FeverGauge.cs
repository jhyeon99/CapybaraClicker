using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지 바와 발동 중 남은 시간을 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _label;

    private void Start()
    {
        // 이벤트를 구독하고 한 번 그린다.
        FeverManager.Instance.OnFeverChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다.
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 바의 길이를 게이지 비율(발동 중에는 남은 시간 비율)로 맞춘다.
        FeverManager manager = FeverManager.Instance;
        _fill.fillAmount = (float)manager.DisplayRatio;

        // 발동 중에는 남은 시간을, 아니면 FEVER 글자만 보여 준다.
        _label.text = manager.IsActive ? $"FEVER {manager.RemainingTime:0.0}s" : "FEVER";
    }
}
