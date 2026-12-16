using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class ChaseTask : EnemyTask
{
    [SerializeField] private TargetInRangeDecorator stopRange;
    private EnemyBase owner;
    private EnemyAnimationModule animationModule;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        animationModule = GetComponent<EnemyAnimationModule>();
    }

    public override bool CanRun()
    {
        return owner != null && owner.HasTarget && owner.Motor != null &&
            owner.Motor.isActiveAndEnabled && !owner.Motor.IsBusy;
    }

    // 목표가 사라지거나 사거리 안에 들어오면 Brain이 다시 선택한다.
    public override IEnumerator Execute()
    {
        try
        {
            while (CanRun() && stopRange != null && !stopRange.IsTargetInRange(owner))
            {
                Vector3 direction = owner.GetDirectionToPlayer();
                owner.Motor.Move(direction, owner.moveSpeed);
                if (animationModule != null) animationModule.PlayMovement(direction);
                else owner.UpdateFacingDirection(owner.childSpriteRenderer);
                yield return null;
            }
        }
        finally
        {
            owner.Motor.ClearMoveRequest();
            if (animationModule != null) animationModule.PlayIdle();
        }
    }

    public override void Cancel()
    {
        if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest();
        if (animationModule != null) animationModule.PlayIdle();
    }

    public void SetStopRange(TargetInRangeDecorator value) => stopRange = value;
}
