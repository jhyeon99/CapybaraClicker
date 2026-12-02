using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 눌렀다 뗀 위치에 카피바라가 있으면 때린다.
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 이번 프레임에 누름이 끝났을 때만 처리한다.
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 뗀 자리의 카피바라를 때린다.
        HitCapybaraAt(pointer.position.ReadValue());
    }

    private void HitCapybaraAt(Vector2 screenPosition)
    {
        // 화면 좌표를 월드 좌표로 바꿔 그 자리의 콜라이더를 찾는다.
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Collider2D hitCollider2D = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider2D == null)
        {
            return;
        }

        // 맞은 것이 카피바라면 1만큼 때린다.
        if (hitCollider2D.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(1);
        }
    }
}
