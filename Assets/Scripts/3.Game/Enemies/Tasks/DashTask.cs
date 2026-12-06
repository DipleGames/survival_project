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

    private EnemyBase owner;
    private WarningIndicatorModule warningModule;
    private bool ownsDash;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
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
        ownsDash = isVariant ? StartVariantDash(target) : owner.Motor.TryDash(target, dashDuration);
        if (ownsDash)
        {
            Debug.Log($"[{name}] 돌진 시작");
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
        return owner.Motor.TryDashPath(path, variantDashDuration);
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
