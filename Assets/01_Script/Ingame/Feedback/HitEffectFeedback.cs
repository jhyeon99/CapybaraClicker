using DG.Tweening;
using Lean.Pool;
using UnityEngine;

// 맞은 자리에 반짝이 이펙트를 풀에서 꺼내 띄우고, 커지고 돌면서 사라지면 풀로 돌려보내는 피드백.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 프리팹")]
    [SerializeField] private SpriteRenderer _effectPrefab;

    [Header("크기 (DOScale)")]
    [SerializeField] private float _startScale = 0.15f;
    [SerializeField] private float _endScale = 0.45f;

    [Header("회전 (DORotate, 도)")]
    [SerializeField] private float _rotateAngle = 90f;

    [Header("시간")]
    [SerializeField] private float _duration = 0.3f;

    private void Awake()
    {
        // 프리팹 칸이 비어 있는지 확인한다.
        CheckPrefab();
    }

    private void CheckPrefab()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: EffectPrefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 띄우지 않는다.
        if (_effectPrefab == null)
        {
            return;
        }

        // 맞은 자리에 랜덤한 각도로 풀에서 이펙트를 꺼낸다.
        SpriteRenderer effect = LeanPool.Spawn(_effectPrefab, clickInfo.HitPosition, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));

        // 재사용한 오브젝트에 남은 Tween을 끊고 크기와 투명도를 처음 상태로 되돌린다.
        effect.transform.DOKill();
        effect.DOKill();
        effect.transform.localScale = Vector3.one * _startScale;
        Color color = effect.color;
        color.a = 1f;
        effect.color = color;

        // 커지고 돌면서 투명해진 뒤 풀로 돌려보낸다.
        DOTween.Sequence()
            .Join(effect.transform.DOScale(_endScale, _duration).SetEase(Ease.OutQuad))
            .Join(effect.transform.DORotate(new Vector3(0f, 0f, _rotateAngle), _duration, RotateMode.LocalAxisAdd))
            .Join(effect.DOFade(0f, _duration).SetEase(Ease.InQuad))
            .SetLink(effect.gameObject)
            .OnComplete(() => LeanPool.Despawn(effect));
    }
}
