using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class RangedAttackTask : EnemyTask
{
    [SerializeField] private float aimDuration = 0.5f;
    [SerializeField] private ProjectileModule projectileModule;
    [SerializeField] private TargetInRangeDecorator daggerRange;
    [SerializeField] private CooldownDecorator shotCooldown;

    private EnemyBase owner;
    private EnemyMotor motor;
    public void SetRanges(TargetInRangeDecorator meleeRange, CooldownDecorator cooldown)
    {
        daggerRange = meleeRange;
        shotCooldown = cooldown;
    }

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        if (projectileModule == null) projectileModule = GetComponent<ProjectileModule>();
    }

    public override bool CanRun()
    {
        return owner != null && owner.HasTarget && !motor.IsBusy && daggerRange != null && shotCooldown != null;
    }

    public override IEnumerator Execute()
    {
        if (owner.HasTarget) owner.UpdateFacingDirection(owner.childSpriteRenderer);
        motor.ClearMoveRequest();
        yield return new WaitForSeconds(aimDuration);

        if (owner.IsDead || !owner.HasTarget || motor.IsBusy || daggerRange == null || daggerRange.IsTargetInRange(owner))
            yield break;

        if (projectileModule != null)
            projectileModule.TryFire(owner.Target.position, owner.GetFacingSign(), owner.attckDamege, owner.gameObject);
        else
            Debug.LogWarning("[" + owner.gameObject.name + "] ProjectileModule이 없습니다.");
        shotCooldown.StartCooldown();
    }
}
