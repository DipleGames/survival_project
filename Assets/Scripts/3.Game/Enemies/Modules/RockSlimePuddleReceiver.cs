using System.Collections.Generic;
using UnityEngine;

// Player별 장판 피해 시계와 감속 원인을 하나로 합친다.
[DisallowMultipleComponent]
[RequireComponent(typeof(Player))]
public sealed class RockSlimePuddleReceiver : MonoBehaviour
{
    private readonly HashSet<RockSlimePuddle> touching = new HashSet<RockSlimePuddle>();
    private Player player;
    private PlayerEffectReceiver effects;
    private float damage = 1f, interval = 1f, slow = 0.7f, afterExit = 0.3f;
    private float nextDamageTime, releaseTime;

    private void Awake()
    {
        player = GetComponent<Player>();
        effects = GetComponent<PlayerEffectReceiver>();
    }

    public void Touch(RockSlimePuddle source, float contactDamage, float damageInterval,
        float slowMultiplier, float slowAfterExit)
    {
        if (source == null) return;
        if (touching.Add(source) && touching.Count == 1) nextDamageTime = Time.time;
        damage = contactDamage;
        interval = Mathf.Max(0.01f, damageInterval);
        slow = slowMultiplier;
        afterExit = slowAfterExit;
        releaseTime = float.PositiveInfinity;
        if (effects != null) effects.RegisterSlow(this, slow);

        // 감속이 확인된 같은 접촉 경로에서 PlayerHealth까지 피해를 전달한다.
        if (isActiveAndEnabled && player != null && player.isActiveAndEnabled &&
            player.Health != null && player.Health.CurrentHp > 0f && damage > 0f &&
            Time.time >= nextDamageTime)
        {
            float beforeHp = player.Health.CurrentHp;
            player.Health.TakeDamage(damage);
            nextDamageTime = Time.time + interval;
            float afterHp = player.Health.CurrentHp;
            if (afterHp < beforeHp)
                Debug.Log($"[RockSlimePuddle] Player HP {beforeHp:0.##} → {afterHp:0.##} (장판 피해 {beforeHp - afterHp:0.##})", this);
        }
    }

    public void Exit(RockSlimePuddle source)
    {
        touching.Remove(source);
        if (touching.Count == 0) releaseTime = Time.time + afterExit;
    }

    private void LateUpdate()
    {
        if (player == null || !player.isActiveAndEnabled || player.Health == null || player.Health.CurrentHp <= 0f)
        {
            touching.Clear();
            if (effects != null) effects.UnregisterSlow(this);
            return;
        }
        if (touching.Count == 0 && Time.time >= releaseTime && effects != null)
            effects.UnregisterSlow(this);
    }

    private void OnDisable() { if (effects != null) effects.UnregisterSlow(this); }
}
