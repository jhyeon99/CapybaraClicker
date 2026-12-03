using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 맞은 자리에 데미지 숫자를 튀어나오게 띄우고, 위로 오르며 흐려진 뒤 풀로 돌아가는 클래스.
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("손 클릭 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격 모양")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오르기와 흐려지기")]
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 글자 칸이 비어 있는지 확인한다.
        CheckDamageText();
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다.
        KillSequence();
    }

    private void CheckDamageText()
    {
        // 글자 칸이 비어 있으면 오류로 알린다.
        if (_damageText == null)
        {
            Debug.LogError("DamageFloater: DamageText 칸이 비어 있습니다.", this);
        }
    }

    public void Show(ClickInfo clickInfo)
    {
        // 글자가 없으면 띄울 수 없으므로 풀로 돌려보낸다.
        if (_damageText == null)
        {
            LeanPool.Despawn(this);
            return;
        }

        // 맞은 자리로 옮기고 데미지를 줄인 숫자로 적는다.
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();

        // 손 클릭인지 오리 공격인지에 따라 색과 목표 크기를 고른다.
        bool isManual = clickInfo.ClickType == ClickType.Manul;
        _damageText.color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 재사용한 오브젝트는 흐려진 채로 남아 있으므로 다시 또렷하게 만든다.
        _damageText.alpha = 1f;

        // 작은 크기에서 시작해 연출을 재생한다.
        transform.localScale = Vector3.one * (targetScale * _popStartScale);
        PlaySequence(targetScale);
    }

    private void PlaySequence(float targetScale)
    {
        // 이전 연출이 남아 있으면 끊고 새로 만든다.
        KillSequence();
        _sequence = DOTween.Sequence();

        // 목표 크기로 튀어나온다.
        _sequence.Append(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));

        // 처음부터 위로 오른다.
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));

        // 정해진 시간부터 떠오르기가 끝날 때까지 흐려진다.
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeStartTime);
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, fadeDuration));

        // 끝나면 오브젝트를 풀로 돌려보낸다.
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }

    private void KillSequence()
    {
        // 재생 중인 연출이 있으면 끊는다.
        if (_sequence != null && _sequence.IsActive())
        {
            _sequence.Kill();
        }

        _sequence = null;
    }
}
