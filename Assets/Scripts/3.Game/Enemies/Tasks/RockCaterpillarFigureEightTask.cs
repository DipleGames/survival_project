using System.Collections;
using UnityEngine;

// Player 중심을 가로지르는 작은 8자 경로로 가시를 남긴다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class RockCaterpillarFigureEightTask : EnemyTask
{
    [SerializeField] private TargetInRangeDecorator enterRange;
    [SerializeField, Min(0f)] private float playerExitDistance = 1.5f;
    [SerializeField, Min(0f)] private float orbitWidth = 0.55f;
    [SerializeField, Min(0f)] private float orbitHeight = 0.35f;
    [SerializeField, Min(0f)] private float angularSpeed = 3f;
    [SerializeField, Min(0f)] private float orbitMoveSpeed = 7f;
    [SerializeField, Min(0.01f)] private float maxDuration = 2.1f;
    [SerializeField, Min(0f)] private float reentryCooldown = 0.7f;

    private EnemyBase owner;
    private Vector3 orbitCenter;
    private float nextEntryTime;
    private bool orbitActive;

    private void Awake() => owner = GetComponent<EnemyBase>();

    public override bool CanRun()
    {
        return owner != null && !owner.IsDead && owner.HasTarget && owner.Motor != null &&
            owner.Motor.isActiveAndEnabled && !owner.Motor.IsBusy &&
            enterRange != null && enterRange.IsTargetInRange(owner) &&
            Time.time >= nextEntryTime;
    }

    public override bool TryBegin()
    {
        if (!CanRun()) return false;
        // 행동 시작 시점의 Player 위치를 고정해 이동하는 Player를 따라 궤도가 끌려가지 않게 한다.
        orbitCenter = owner.Target.position;
        orbitActive = true;
        return true;
    }

    public override IEnumerator Execute()
    {
        float phase = 0f;
        float elapsed = 0f;

        try
        {
            while (owner != null && !owner.IsDead && owner.HasTarget &&
                owner.Motor != null && owner.Motor.isActiveAndEnabled &&
                elapsed < maxDuration)
            {
                Vector3 playerDisplacement = owner.Target.position - orbitCenter;
                playerDisplacement.y = 0f;
                if (playerDisplacement.sqrMagnitude >= playerExitDistance * playerExitDistance)
                    break;

                phase += angularSpeed * Time.deltaTime;
                elapsed += Time.deltaTime;
                Vector3 targetPosition = orbitCenter +
                    new Vector3(orbitWidth * Mathf.Sin(phase), 0f,
                        orbitHeight * Mathf.Sin(2f * phase));
                Vector3 toWaypoint = targetPosition - transform.position;
                toWaypoint.y = 0f;
                // 목표점을 지나치지 않도록 남은 거리까지만 Motor에 이동을 요청한다.
                owner.Motor.TryMoveStep(Vector3.ClampMagnitude(toWaypoint, orbitMoveSpeed * Time.deltaTime));
                // 중심 교차 구간에는 기존 방향을 유지해 flip 반복을 막는다.
                yield return null;
            }
        }
        finally { FinishOrbit(); }
    }

    public override void Cancel()
    {
        FinishOrbit();
    }

    private void FinishOrbit()
    {
        if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest();
        if (!orbitActive) return;
        orbitActive = false;
        nextEntryTime = Time.time + reentryCooldown;
    }
}
