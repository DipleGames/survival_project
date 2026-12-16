using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor), typeof(EnemyBrain))]
public sealed class DodgeTask : EnemyTask, IDodgeable
{
    [Range(0f, 1f)] public float dodgeChance = 0.6f;
    public float dodgeCooldown = 3f;
    public float dodgeDistance = 2.5f;
    public float dodgeDuration = 0.25f;
    [SerializeField] private bool allowMovementCancel;
    [SerializeField] private bool useRigidbodyPosition;

    private EnemyBase owner;
    private EnemyBrain brain;
    private Rigidbody body;
    private Vector3? requestedTarget;
    private float cooldownEndsAt;
    public bool IsInvincible { get; private set; }

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        brain = GetComponent<EnemyBrain>();
        body = GetComponent<Rigidbody>();
    }

    // 확률은 피격 요청에서만 판정한다. 호출자가 취소 가능한 이동인지 확인한다.
    public bool TryAvoidHit(Vector3 origin, bool canCancelMovement = false)
    {
        if (useRigidbodyPosition && body != null) origin = body.position;
        if (!isActiveAndEnabled || !brain.isActiveAndEnabled || requestedTarget.HasValue ||
            IsInvincible || Time.time < cooldownEndsAt || owner.Motor.IsKnockback ||
            (owner.Motor.IsBusy && !(canCancelMovement || allowMovementCancel))) return false;

        if (!owner.TryGetDodgeTarget(dodgeChance, dodgeDistance, dodgeDuration, origin, out Vector3 target))
            return false;

        requestedTarget = target;
        try
        {
            return brain.TryInterrupt(this);
        }
        finally
        {
            requestedTarget = null;
        }
    }

    public override bool CanRun()
    {
        return requestedTarget.HasValue && owner.HasTarget && !IsInvincible &&
            Time.time >= cooldownEndsAt && dodgeDuration > 0f;
    }

    public override bool TryBegin()
    {
        if (!CanRun() || !owner.Motor.TryDodge(requestedTarget.Value, dodgeDuration)) return false;
        IsInvincible = true;
        return true;
    }

    public override IEnumerator Execute()
    {
        while (owner.Motor.IsDodging) yield return null;
        IsInvincible = false;
        cooldownEndsAt = Time.time + dodgeCooldown;
    }

    public override void Cancel()
    {
        if (IsInvincible && owner.Motor.IsDodging) owner.Motor.StopMovement();
        IsInvincible = false;
    }

    private void OnDisable()
    {
        if (IsInvincible) brain.StopBehavior();
        ResetCooldown();
    }

    internal void ResetCooldown() => cooldownEndsAt = 0f;
}
