using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨·이름·설명·비용을 그리고 구매 버튼을 잇는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        // 유스케이스를 만들고 이벤트를 구독한 뒤 한 번 그린다.
        Initialize();
    }

    private void OnDestroy()
    {
        // 버튼과 이벤트 구독을 해제한다.
        Unsubscribe();
    }

    private void Initialize()
    {
        // 구매 유스케이스를 만든다.
        _purchaseUseCase = new PurchaseUpgradeUseCase();

        // 업그레이드 변경 이벤트를 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        // 재화 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 구매 버튼 클릭을 받는다.
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 현재 상태로 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void Unsubscribe()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        // 업그레이드 매니저가 남아 있으면 변경 이벤트 구독을 해제한다.
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        // 재화 매니저가 남아 있으면 변경 이벤트 구독을 해제한다.
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 재화가 바뀌면 살 수 있는지가 달라질 수 있으니 다시 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 종류가 아니면 다시 그리지 않는다.
        if (upgrade.Type != _type)
        {
            return;
        }

        // 바뀐 업그레이드로 다시 그린다.
        Refresh(upgrade);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = upgrade.Spec.DisplayName;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적는다.
        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();

        // 유스케이스가 살 수 있다고 할 때만 버튼을 켠다.
        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }

    private void OnBuyButtonClicked()
    {
        // 유스케이스로 산다. 화면은 변경 이벤트를 받아 다시 그린다.
        _purchaseUseCase.Execute(_type);
    }
}
