using System.Collections;
using UnityEngine;

// 잠입 추격부터 출현 공격과 지상 대기까지 Brain 코루틴 하나로 실행한다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor), typeof(BurrowModule))]
public sealed class BurrowAttackTask : EnemyTask
{
    [SerializeField] private MeleeHitBox attackArea;
    [SerializeField] private FixedAreaWarningModule warning;
    [SerializeField] private ContactDamageModule contactDamage;
    [SerializeField, Min(0f)] private float burrowEntryDuration = 0.5f;
    [SerializeField, Min(0f)] private float burrowStopDistance = 0.3f;
    [SerializeField, Min(0f)] private float attackPreparationTime = 0.5f;
    [SerializeField, Min(0f)] private float exposedCooldown = 4f;

    private EnemyBase owner;
    private EnemyMotor motor;
    private BurrowModule burrow;
    private Vector3 attackCenter;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        burrow = GetComponent<BurrowModule>();
    }

    public override bool CanRun() => owner != null && !owner.IsDead && owner.HasTarget &&
        owner.Target.gameObject.activeInHierarchy &&
        motor != null && motor.isActiveAndEnabled && !motor.IsBusy &&
        burrow != null && burrow.isActiveAndEnabled && attackArea != null &&
        attackArea.isActiveAndEnabled && warning != null && warning.isActiveAndEnabled &&
        contactDamage != null && contactDamage.isActiveAndEnabled;

    public override bool TryBegin()
    {
        if (!CanRun()) return false;
        motor.ClearMoveRequest();
        burrow.BeginBurrow();
        return true;
    }

    public override IEnumerator Execute()
    {
        try
        {
            // 잠입 프레임이 재생되는 동안 제자리에서 대기한다.
            yield return new WaitForSeconds(burrowEntryDuration);
            if (!CanRun()) yield break;

            burrow.BeginChase();
            while (CanRun())
            {
                Vector3 offset = owner.GetPlayerOffset();
                float distance = offset.magnitude;
                // 경계에서 위치 변화가 사라져도 준비 단계로 넘어간다.
                if (distance <= burrowStopDistance + 0.001f) break;

                // 남은 거리만큼만 이동해 목표 중심을 지나치지 않는다.
                float speed = Mathf.Min(owner.moveSpeed,
                    (distance - burrowStopDistance) / Mathf.Max(Time.deltaTime, 0.0001f));
                motor.Move(offset.normalized, speed);
                owner.UpdateFacingDirection(owner.childSpriteRenderer);

                yield return null;
            }

            if (!CanRun()) yield break;

            motor.ClearMoveRequest();
            attackCenter = transform.position;
            burrow.BeginAttackPreparation();
            warning.Show(attackCenter, attackArea.BoxSize);
            yield return new WaitForSeconds(attackPreparationTime);

            // 출현 공격 직후의 Trigger 접촉 피해를 기존 간격 시각으로 제한한다.
            contactDamage.SuppressFor(1f);
            burrow.Emerge();
            warning.Hide();
            ApplyAttackOnce();
            burrow.BeginExposedCooldown();
            yield return new WaitForSeconds(exposedCooldown);
        }
        finally
        {
            Cleanup();
        }
    }

    public override void Cancel() => Cleanup();

    private void ApplyAttackOnce()
    {
        // Player 자식 Collider가 여러 개여도 피해 요청은 한 번만 한다.
        foreach (Collider hit in attackArea.Query(attackCenter))
        {
            if (!owner.IsPlayerHit(hit)) continue;
            owner.TryDamagePlayer(owner.attckDamege);
            break;
        }
    }

    private void Cleanup()
    {
        if (motor != null) motor.ClearMoveRequest();
        if (warning != null) warning.Hide();
        if (burrow != null) burrow.ResetState();
        attackCenter = Vector3.zero;
    }
}
