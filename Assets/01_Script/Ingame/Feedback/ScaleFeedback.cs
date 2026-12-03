using DG.Tweening;
using UnityEngine;

public class ScaleFeedback : MonoBehaviour, IFeedback
{
    [Header("움찔 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    public void Play(ClickInfo clickInfo)
    {
        // 이전 크기 Tween을 끊고 원래 크기에서 다시 튕긴다.
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}
