using Lean.Pool;
using UnityEngine;

// 맞은 자리에서 랜덤하게 조금 벗어난 곳에 데미지 숫자(DamageFloater)를 띄우는 피드백.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("데미지 숫자 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (월드 단위, 좌우·상하 최대 거리)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.4f, 0.3f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있는지 확인한다.
        CheckPrefab();
    }

    private void CheckPrefab()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloaterPrefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 띄우지 않는다.
        if (_damageFloaterPrefab == null)
        {
            return;
        }

        // 맞은 자리에 랜덤 오프셋을 더한다.
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));
        Vector2 spawnPosition = clickInfo.HitPosition + offset;

        // 옮긴 자리로 타격 정보를 다시 묶고, 풀에서 숫자를 꺼내 띄운다.
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, spawnPosition, clickInfo.ClickType);
        DamageFloater damageFloater = LeanPool.Spawn(_damageFloaterPrefab, spawnPosition, Quaternion.identity);
        damageFloater.Show(offsetInfo);
    }
}
