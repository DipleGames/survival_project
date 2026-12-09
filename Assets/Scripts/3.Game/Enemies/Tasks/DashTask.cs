using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class DashTask : EnemyTask
{
    [Header("돌진(집중) 설정")]
    public float chargeTime = 2f;
    public float dashHoldTime = 0.3f;
    public float maxDashRange = 6f;
    public float dashDuration = 1f;
    public float cooldownTime = 2f;

    [Header("아종 설정")]
    public bool isVariant;
    public float variantDashDuration = 1.5f;
    public float zigzagWidth = 1f;

    [Header("돌진 경고")]
    public Transform warningIndicator;

    [Header("돌진 피해 판정")]
    [SerializeField] private Collider dashBodyCollider;
    [SerializeField] private LayerMask dashTargetLayers = ~0;

    private Vector3 previousHitCenter;
    private bool hasDashHitPlayer;
    private EnemyBase owner;
    private WarningIndicatorModule warningModule;
    private bool ownsDash;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        if (dashBodyCollider == null) dashBodyCollider = GetComponent<Collider>();
        warningModule = GetComponent<WarningIndicatorModule>();
        if (warningModule != null) warningModule.ConfigureIfMissing(warningIndicator);
        ClearWarningIndicator();
    }

    public override bool CanRun()
    {
        return owner != null && owner.HasTarget && owner.Motor.isActiveAndEnabled && !owner.Motor.IsBusy;
    }

    // 준비 시작 위치에서 목표를 고정한다. 돌진과 쿨타임은 같은 실행 슬롯을 사용한다.
    public override IEnumerator Execute()
    {
        if (!owner.HasTarget) yield break;

        Vector3 direction = owner.GetDirectionToPlayer();
        Vector3 target = transform.position + direction * maxDashRange;
        owner.UpdateFacingDirection(owner.childSpriteRenderer);
        Debug.Log($"[{name}] 공격 준비");
        ShowWarningIndicator(direction);

        yield return new WaitForSeconds(chargeTime);
        yield return new WaitForSeconds(dashHoldTime);

        ClearWarningIndicator();
        hasDashHitPlayer = false;
        if (dashBodyCollider != null) previousHitCenter = dashBodyCollider.bounds.center;
        ownsDash = isVariant ? StartVariantDash(target) :
            owner.Motor.TryDash(target, dashDuration, onMoved: CheckDashHit);
        if (ownsDash)
        {
            Debug.Log($"[{name}] 돌진 시작");
            CheckDashHit();
            while (owner.Motor.IsDashing) yield return null;
            ownsDash = false;
        }

        // 넉백 등으로 돌진이 끝난 경우에도 기존 쿨타임을 적용한다.
        Debug.Log($"[{name}] 공격 쿨타임");
        yield return new WaitForSeconds(cooldownTime);
    }

    private bool StartVariantDash(Vector3 target)
    {
        Vector3 start = transform.position;
        Vector3 forward = target - start;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f) return false;

        forward.Normalize();
        Vector3 side = Vector3.Cross(Vector3.up, forward).normalized;
        float first = Random.Range(0.20f, 0.40f);
        float second = Random.Range(0.60f, 0.80f);
        float width = Random.value < 0.5f ? -zigzagWidth : zigzagWidth;
        Vector3[] path =
        {
            start + forward * (maxDashRange * first) + side * width,
            start + forward * (maxDashRange * second) - side * width,
            target
        };
        return owner.Motor.TryDashPath(path, variantDashDuration, CheckDashHit);
    }

    // 이동 Tween 갱신 시 이전 위치에서 현재 위치까지의 충돌을 검사한다.
    private void CheckDashHit()
    {
        if (!ownsDash || hasDashHitPlayer || owner.IsDead ||
            !owner.Motor.IsDashing || dashBodyCollider == null ||
            !dashBodyCollider.enabled || !dashBodyCollider.gameObject.activeInHierarchy)
            return;

        Bounds bounds = dashBodyCollider.bounds;
        Vector3 center = bounds.center;
        Vector3 step = center - previousHitCenter;
        Vector3 start = previousHitCenter;
        previousHitCenter = center;

        // 시작/종료 위치에서 이미 겹치는 대상과 이동 경로의 대상을 모두 검사한다.
        foreach (Collider hit in Physics.OverlapBox(start, bounds.extents,
            Quaternion.identity, dashTargetLayers, QueryTriggerInteraction.Collide))
            if (ApplyDashHit(hit)) return;

        if (step.sqrMagnitude > 0.000001f)
        {
            foreach (RaycastHit hit in Physics.BoxCastAll(start, bounds.extents,
                step.normalized, Quaternion.identity, step.magnitude,
                dashTargetLayers, QueryTriggerInteraction.Collide))
                if (ApplyDashHit(hit.collider)) return;

            foreach (Collider hit in Physics.OverlapBox(center, bounds.extents,
                Quaternion.identity, dashTargetLayers, QueryTriggerInteraction.Collide))
                if (ApplyDashHit(hit)) return;
        }
    }

    private bool ApplyDashHit(Collider hit)
    {
        if (!owner.IsPlayerHit(hit)) return false;

        hasDashHitPlayer = true;
        owner.TryDamagePlayer(owner.attckDamege);
        Debug.Log($"[{owner.name}] 돌진 적중: {hit.name}, 피해 요청: {owner.attckDamege}");
        return true;
    }

    private void ShowWarningIndicator(Vector3 direction)
    {
        warningModule?.Show(direction, maxDashRange, chargeTime);
    }

    private void ClearWarningIndicator()
    {
        warningModule?.Clear();
    }

    public override void Cancel()
    {
        ClearWarningIndicator();
        // 현재 Motor가 외부 넉백으로 넘어갔다면 그 이동은 건드리지 않는다.
        if (ownsDash && owner.Motor.IsDashing) owner.Motor.StopMovement();
        ownsDash = false;
    }
}
