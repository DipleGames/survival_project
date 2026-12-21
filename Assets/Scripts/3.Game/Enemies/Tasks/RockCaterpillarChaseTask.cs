using System.Collections;
using UnityEngine;

// 8자 행동이 끝나면 가속하며 추격하고, 재진입 가능할 때 행동 선택을 넘긴다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class RockCaterpillarChaseTask : EnemyTask
{
    [SerializeField] private RockCaterpillarFigureEightTask orbitTask;
    [SerializeField, Min(0f)] private float accelerationTime = 0.6f;

    private EnemyBase owner;

    private void Awake() => owner = GetComponent<EnemyBase>();

    public override bool CanRun() => owner != null && !owner.IsDead && owner.HasTarget &&
        owner.Motor != null && owner.Motor.isActiveAndEnabled && !owner.Motor.IsBusy &&
        orbitTask != null;

    public override IEnumerator Execute()
    {
        float elapsed = 0f;
        try
        {
            while (CanRun() && !orbitTask.CanRun())
            {
                Vector3 offset = owner.GetPlayerOffset();
                float speed = accelerationTime <= 0f ? owner.moveSpeed :
                    owner.moveSpeed * Mathf.Clamp01(elapsed / accelerationTime);
                owner.Motor.Move(offset.normalized, speed);
                if (Mathf.Abs(offset.x) > 0.1f)
                    owner.UpdateFacingDirection(owner.childSpriteRenderer);
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
        finally { if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest(); }
    }

    public override void Cancel()
    {
        if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest();
    }
}
