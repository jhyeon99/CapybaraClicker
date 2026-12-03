using DG.Tweening;
using UnityEngine;

// 맞은 자리에 반짝이 스프라이트를 띄워 커지고 돌면서 사라지게 하는 피드백.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 스프라이트")]
    [SerializeField] private Sprite _effectSprite;
    [SerializeField] private int _sortingOrder = 15;

    [Header("크기 (DOScale)")]
    [SerializeField] private float _startScale = 0.15f;
    [SerializeField] private float _endScale = 0.45f;

    [Header("회전 (DORotate, 도)")]
    [SerializeField] private float _rotateAngle = 90f;

    [Header("시간")]
    [SerializeField] private float _duration = 0.3f;

    private void Awake()
    {
        // 스프라이트 칸이 비어 있는지 확인한다.
        CheckSprite();
    }

    private void CheckSprite()
    {
        // 스프라이트 칸이 비어 있으면 오류로 알린다.
        if (_effectSprite == null)
        {
            Debug.LogError("HitEffectFeedback: EffectSprite 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 스프라이트가 없으면 띄우지 않는다.
        if (_effectSprite == null)
        {
            return;
        }

        // 맞은 자리에 랜덤한 각도로 이펙트 오브젝트를 만든다.
        GameObject effect = new GameObject("HitEffect");
        effect.transform.SetPositionAndRotation(clickInfo.HitPosition, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
        effect.transform.localScale = Vector3.one * _startScale;

        // 스프라이트를 그리고 카피바라보다 앞에 보이게 한다.
        SpriteRenderer spriteRenderer = effect.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = _effectSprite;
        spriteRenderer.sortingOrder = _sortingOrder;

        // 커지고 돌면서 투명해진 뒤 오브젝트를 지운다.
        DOTween.Sequence()
            .Join(effect.transform.DOScale(_endScale, _duration).SetEase(Ease.OutQuad))
            .Join(effect.transform.DORotate(new Vector3(0f, 0f, _rotateAngle), _duration, RotateMode.LocalAxisAdd))
            .Join(spriteRenderer.DOFade(0f, _duration).SetEase(Ease.InQuad))
            .SetLink(effect)
            .OnComplete(() => Destroy(effect));
    }
}
