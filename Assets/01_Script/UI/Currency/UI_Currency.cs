using TMPro;
using UnityEngine;

// 상단 골드 칸에 현재 골드를 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;

    private void Start()
    {
        // 골드 변경을 구독하고 현재 골드를 표시한다.
        SubscribeGoldChanged();
    }

    private void OnDestroy()
    {
        // 골드 변경 구독을 해제한다.
        UnsubscribeGoldChanged();
    }

    private void SubscribeGoldChanged()
    {
        // 골드 변경 이벤트를 구독한다.
        GameManager.Instance.OnGoldChanged += Refresh;

        // 현재 골드로 표시를 한 번 맞춘다.
        Refresh();
    }

    private void UnsubscribeGoldChanged()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (GameManager.Instance == null)
        {
            return;
        }

        // 골드 변경 이벤트 구독을 해제한다.
        GameManager.Instance.OnGoldChanged -= Refresh;
    }

    private void Refresh()
    {
        // 현재 골드를 단위를 붙여 줄인 형식으로 텍스트에 넣는다.
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
    }
}
