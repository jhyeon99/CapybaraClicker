using DG.Tweening;
using UnityEngine;

public class FlashFeedback : MonoBehaviour, IFeedback
{
    [Header("번쩍임 (DOColor)")]
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 이전 색 Tween을 끊고 빨간색으로 바꾼 뒤 원래 색으로 되돌린다.
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
