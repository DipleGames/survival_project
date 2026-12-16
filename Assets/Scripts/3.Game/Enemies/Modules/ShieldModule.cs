using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class ShieldModule : MonoBehaviour, IEnemyDamageHandler
{
    [Header("방패 설정")]
    [SerializeField, Min(0f)] private float shieldHp = 3f;
    [Header("파괴 시 전환")]
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField, Min(0f)] private float knockbackDistance = 1.5f;
    [SerializeField, Min(0f)] private float knockbackDuration = 0.2f;

    private EnemyBase owner;
    private EnemyMotor motor;
    private EnemyBrain brain;
    private HitFlashEffect hitFlashEffect;
    private bool broken;
    private bool transitionStarted;
    private bool ownsBreakMovement;

    public float ShieldHp => shieldHp;
    public bool IsBroken => broken;
    public bool IsInvincible => broken;
    public bool PreventsBehavior => broken;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        brain = GetComponent<EnemyBrain>();
        hitFlashEffect = GetComponent<HitFlashEffect>();
    }

    // 이전 프리팹·Scene 오버라이드를 읽기 위한 호환 값만 양수일 때 적용한다.
    public bool TryHandleDamage(float damage)
    {
        if (!isActiveAndEnabled || broken || damage <= 0f) return false;
        hitFlashEffect?.PlayHitFlash();
        shieldHp = Mathf.Max(0f, shieldHp - damage);
        if (shieldHp <= 0f) BreakShield();
        return true;
    }

    private void BreakShield()
    {
        if (broken || !isActiveAndEnabled || owner == null || owner.IsDead) return;

        broken = true;
        brain?.StopBehavior();

        Vector3 targetPosition = owner.transform.position - owner.GetDirectionToPlayer() * knockbackDistance;
        bool started = motor != null && motor.TryKnockbackTo(targetPosition, knockbackDuration, OnBreakMovementFinished);
        ownsBreakMovement = started;
        if (!started) CompleteTransition();
    }

    private void OnBreakMovementFinished(bool completed)
    {
        ownsBreakMovement = false;
        // 비활성화로 취소된 파괴 이동은 기존 정책대로 전환하지 않는다.
        if (!isActiveAndEnabled || owner == null || !owner.isActiveAndEnabled || owner.IsDead ||
            motor == null || !motor.isActiveAndEnabled) return;

        if (!completed) Debug.Log("[" + owner.name + "] 방패 파괴 넉백 중단");
        CompleteTransition();
    }

    private void CompleteTransition()
    {
        if (transitionStarted || !isActiveAndEnabled || owner == null || !owner.isActiveAndEnabled || owner.IsDead) return;
        transitionStarted = true;

        if (normalEnemyPrefab != null)
            Instantiate(normalEnemyPrefab, owner.transform.position, Quaternion.Euler(90f, 0f, 0f));

        Destroy(owner.gameObject);
    }

    private void OnDisable()
    {
        brain?.StopBehavior();
        motor?.ClearMoveRequest();

        if (!ownsBreakMovement) return;
        ownsBreakMovement = false;
        if (motor != null && motor.isActiveAndEnabled && motor.IsKnockback)
            motor.StopMovement();
    }
}
