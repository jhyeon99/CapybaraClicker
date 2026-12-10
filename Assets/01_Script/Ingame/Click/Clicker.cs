using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 누른 자리의 카피바라를 찾아 때리는 클래스.
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 이번 프레임에 누른 자리의 카피바라를 때린다.
        HandlePointerPress();
    }

    private void HandlePointerPress()
    {
        // 포인터가 없거나 이번 프레임에 누르지 않았으면 끝낸다.
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        // 누른 자리의 카피바라를 때린다.
        HitCapybaraAt(pointer.position.ReadValue());
    }

    private void HitCapybaraAt(Vector2 screenPosition)
    {
        // 누른 화면 좌표를 월드 좌표로 바꾼다.
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리의 Collider2D를 찾는다.
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Capybara가 붙어 있으면 클릭 파워에 피버 배율을 곱해 때린다.
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            double damage = UpgradeManager.Instance.ClickPower * FeverManager.Instance.ClickMultiplier;
            capybara.Hit(damage, worldPosition, ClickType.Manul);
        }
    }
}
