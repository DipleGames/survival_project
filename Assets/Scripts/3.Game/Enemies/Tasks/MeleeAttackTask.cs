using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class MeleeAttackTask : EnemyTask
{
    [SerializeField] private TargetInRangeDecorator daggerRange;
    [SerializeField] private MeleeHitBox hitBox;
    [SerializeField] private float daggerHitDuration = 0.15f;
    [SerializeField] private float daggerRecoveryDuration = 0.5f;
    [SerializeField] private float daggerWarningDuration = 0.4f;
    [SerializeField] private float fastRetreatSpeed = 6f;
    [SerializeField] private float postDaggerRetreatDistance = 5f;
    // 기존 Prefab Override 호환용 참조. 표시 수명은 AttackVisualModule이 소유한다.

    private EnemyBase owner;
    private EnemyMotor motor;
    [SerializeField] private AttackVisualModule attackVisualModule;
    [SerializeField] private SpriteTelegraphModule telegraphModule;
    private bool hasDaggerHitPlayer;
    public bool IsRetreating { get; private set; }
    public bool IsWarningActive => attackVisualModule != null && attackVisualModule.IsDaggerVisible;

    public Vector3 DaggerBoxSize => hitBox != null ? hitBox.BoxSize : Vector3.zero;
    public float DaggerForwardOffset => hitBox != null ? hitBox.ForwardOffset : 0f;
    public void SetDaggerRange(TargetInRangeDecorator value) => daggerRange = value;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        attackVisualModule = GetComponent<AttackVisualModule>();
        telegraphModule = GetComponent<SpriteTelegraphModule>();
        if (hitBox == null) hitBox = GetComponent<MeleeHitBox>();
    }

    public override bool CanRun()
    {
        return owner.HasTarget && !motor.IsBusy;
    }

    public override IEnumerator Execute()
    {
        try
        {
            motor.ClearMoveRequest();
            hasDaggerHitPlayer = false;
            owner.UpdateFacingDirection(owner.childSpriteRenderer);
            ShowDaggerWarning();
            yield return new WaitForSeconds(daggerWarningDuration);
            if (!CanContinue()) yield break;

            BeginDaggerHitVisual();
            float elapsed = 0f;
            while (elapsed < daggerHitDuration && CanContinue())
            {
                PerformDaggerHitCheck();
                elapsed += Time.deltaTime;
                yield return null;
            }

            ClearDaggerWarning();
            if (!CanContinue()) yield break;
            yield return new WaitForSeconds(daggerRecoveryDuration);
            if (!CanContinue()) yield break;

            Vector3 away = owner.GetAwayFromPlayerDirection();
            float retreatDuration = postDaggerRetreatDistance / Mathf.Max(0.01f, fastRetreatSpeed);
            float retreatElapsed = 0f;
            IsRetreating = true;
            while (retreatElapsed < retreatDuration && CanContinue())
            {
                motor.Move(away, fastRetreatSpeed);
                retreatElapsed += Time.deltaTime;
                yield return null;
            }
        }
        finally
        {
            motor.ClearMoveRequest();
            ClearDaggerWarning();
            hasDaggerHitPlayer = false;
            IsRetreating = false;
        }
    }

    public override void Cancel()
    {
        if (motor != null) motor.ClearMoveRequest();
        ClearDaggerWarning();
        hasDaggerHitPlayer = false;
        IsRetreating = false;
    }

    private bool CanContinue()
    {
        return !owner.IsDead && owner.HasTarget && !motor.IsBusy;
    }

    private void PerformDaggerHitCheck()
    {
        if (hasDaggerHitPlayer || hitBox == null) return;
        Vector3 center = hitBox.GetCenter(owner.transform, owner.GetFacingSign());
        Collider[] hits = hitBox.Query(center);
        foreach (Collider hit in hits)
        {
            if (!owner.IsPlayerHit(hit)) continue;
            hasDaggerHitPlayer = true;
            // 공격력의 50%를 단검 피해로 적용, 기존 공격력은 그대로 유지하여 기존 공격 판정과 중첩 가능
            float damage = owner.attckDamege * 0.5f;
            owner.TryDamagePlayer(damage);
            Debug.Log($"[{owner.name}] 단검 적중: {hit.name}, 피해 요청: {damage}");
            break;
        }
    }

    private void ShowDaggerWarning()
    {
        if (attackVisualModule == null || !attackVisualModule.ShowDaggerWarning())
            telegraphModule?.ShowFallbackWarningColor();
    }

    private void BeginDaggerHitVisual()
    {
        telegraphModule?.RestoreTemporaryColor();
        attackVisualModule?.BeginDaggerVisual(owner.GetFacingSign());
    }

    private void ClearDaggerWarning()
    {
        attackVisualModule?.ClearDaggerVisual();
        telegraphModule?.RestoreTemporaryColor();
    }
}
