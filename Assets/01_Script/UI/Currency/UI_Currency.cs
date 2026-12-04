using TMPro;
using UnityEngine;

// 상단 골드·젬 칸에 현재 잔액을 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경을 구독하고 현재 잔액을 표시한다.
        SubscribeCurrencyChanged();
    }

    private void OnDestroy()
    {
        // 재화 변경 구독을 해제한다.
        UnsubscribeCurrencyChanged();
    }

    private void SubscribeCurrencyChanged()
    {
        // 재화 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 모든 종류를 현재 잔액으로 한 번 맞춘다.
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gold));
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gem));
    }

    private void UnsubscribeCurrencyChanged()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 재화 변경 이벤트 구독을 해제한다.
        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    private void Refresh(Currency currency)
    {
        // 바뀐 종류에 맞는 텍스트를 고른다.
        TextMeshProUGUI text = currency.Type == CurrencyType.Gold ? _goldText : _gemText;

        // 1.50K 같은 줄임 형식으로 잔액을 넣는다.
        text.text = currency.ToFormattedString();
    }
}
