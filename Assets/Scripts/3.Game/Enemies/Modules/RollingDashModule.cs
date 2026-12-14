using UnityEngine;

/// <summary>Rock Golem의 Roll 구간에 한해 일반 피격을 막는다.</summary>
[DisallowMultipleComponent]
public sealed class RollingDashModule : MonoBehaviour, IEnemyDamageHandler
{
    public bool IsInvincible { get; private set; }
    public bool PreventsBehavior => false;

    public void BeginRoll() => IsInvincible = true;
    public void EndRoll() => IsInvincible = false;

    public bool TryHandleDamage(float damage) => IsInvincible;

    private void OnDisable() => EndRoll();
}
