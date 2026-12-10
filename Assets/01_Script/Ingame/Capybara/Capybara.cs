using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 데미지만큼 골드를 올리고, 붙어 있는 피드백을 모두 재생한다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    [Header("그림")]
    [SerializeField] private Transform _visual;

    private void Awake()
    {
        // 자식까지 붙어 있는 피드백을 모두 찾아 둔다.
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 데미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 데미지를 골드 재화로 만들어 더한다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 타격마다 피버 게이지를 충전한다.
        FeverManager.Instance.AddHitCharge();

        // 이번 타격 정보를 묶어 모든 피드백에 전달한다.
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
