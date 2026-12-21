using UnityEngine;

// 여러 가시의 접촉 피해를 Player별 시계 하나로 제한한다.
[DisallowMultipleComponent]
[RequireComponent(typeof(Player))]
public sealed class RockCaterpillarSpikeDamageGate : MonoBehaviour
{
    private Player player;
    private float nextDamageTime;

    private void Awake() => player = GetComponent<Player>();

    public void TryDamage(float damage, float interval)
    {
        if (!isActiveAndEnabled || player == null || !player.isActiveAndEnabled ||
            player.Health == null || player.Health.CurrentHp <= 0f || damage <= 0f ||
            Time.time < nextDamageTime) return;

        float beforeHp = player.Health.CurrentHp;
        player.Health.TakeDamage(damage);
        nextDamageTime = Time.time + Mathf.Max(0.01f, interval);
        float afterHp = player.Health.CurrentHp;
        if (afterHp < beforeHp)
            Debug.Log($"[RockCaterpillarSpike] 요청 피해 {damage:0.##}, Player HP {beforeHp:0.##} → {afterHp:0.##}, 실제 감소 {beforeHp - afterHp:0.##}", this);
    }
}
