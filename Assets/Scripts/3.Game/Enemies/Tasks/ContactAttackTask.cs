using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class ContactAttackTask : EnemyTask
{
    private EnemyBase owner;
    private EnemyMotor motor;

    [SerializeField] private TargetInRangeDecorator attackRange;
    [Header("공격 판정")]
    [SerializeField] private MeleeHitBox hitBox;
    [Header("공격 표시")]
    [SerializeField] private AttackVisualModule attackVisualModule;
    [Header("공격 쿨타임")]
    [SerializeField] private CooldownDecorator attackCooldown;

    public void SetAttackRange(TargetInRangeDecorator value) => attackRange = value;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        if (hitBox == null) hitBox = GetComponent<MeleeHitBox>();
        if (attackVisualModule == null) attackVisualModule = GetComponent<AttackVisualModule>();
        if (attackCooldown == null) attackCooldown = GetComponent<CooldownDecorator>();
        attackVisualModule?.ClearSlash();
    }

    public override bool CanRun()
    {
        return owner != null && owner.HasTarget && motor != null && motor.isActiveAndEnabled &&
            !motor.IsBusy && hitBox != null && attackCooldown != null && attackCooldown.IsMet();
    }

    public override IEnumerator Execute()
    {
        if (attackRange == null || !attackRange.IsTargetInRange(owner) || !attackCooldown.IsMet()) yield break;
        // 공격 방향 및 판정 중심 계산
        owner.UpdateFacingDirection(owner.childSpriteRenderer);
        float facingSign = owner.GetFacingSign();
        Vector3 center = hitBox.GetCenter(transform, facingSign);
        // 공격 표시
        attackVisualModule?.ShowSlash(center, facingSign);
        // 실제 공격 판정
        foreach (Collider hit in hitBox.Query(center))
        {
            if (!owner.IsPlayerHit(hit)) continue;
            owner.TryDamagePlayer(owner.attckDamege);
            Debug.Log($"[{owner.name}] 근접 공격 적중: {hit.name}, 피해 요청: {owner.attckDamege}");
            break;
        }

        // 적중 여부와 무관하게 쿨타임 시작
        attackCooldown.StartCooldown();
        yield break;
    }

    public override void Cancel()
    {
        attackVisualModule?.ClearSlash();
    }

    // 실제 공격 판정 영역을 Scene View에 표시
    private void OnDrawGizmosSelected()
    {
        var enemy = GetComponent<EnemyBase>();
        var box = GetComponent<MeleeHitBox>();

        if (enemy == null || box == null) return;

        Vector3 center = box.GetCenter(transform, enemy.GetFacingSign());
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, box.BoxSize);
    }
}