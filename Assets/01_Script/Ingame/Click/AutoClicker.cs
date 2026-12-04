using UnityEngine;

// 오리가 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        // 때릴 카피바라를 찾아 둔다.
        FindCapybara();
    }

    private void FindCapybara()
    {
        // 씬에 있는 카피바라를 찾아 저장한다.
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 시간을 쌓고 간격이 차면 카피바라를 때린다.
        TickAutoHit();
    }

    private void TickAutoHit()
    {
        // 때릴 카피바라가 없으면 넘어간다.
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 쌓고 간격이 차지 않았으면 기다린다.
        _elapsed += Time.deltaTime;
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 0으로 돌리고 자동 파워만큼 때린다.
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
