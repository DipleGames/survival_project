using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

public class EnemyBase : EnemyStats, IDamageable, IKnockbackable
{
    protected Transform player;
    private Player playerComponent;
    public SpriteRenderer childSpriteRenderer;
    [SerializeField] protected bool defaultFacingRight;
    protected Color originalColor;
    protected HitFlashEffect hitFlashEffect;
    protected EnemyMotor motor;
    protected EnemyBrain brain;
    private EnemyAnimationModule animationModule;
    private MonoBehaviour dodgeProviderComponent;
    private IDodgeable dodgeProvider;
    private MonoBehaviour damageProviderComponent;
    private IEnemyDamageHandler damageProvider;

    public event Action OnEnemyDied;

    protected bool deathStarted;
    public bool IsDead => deathStarted;
    internal bool HasTarget => player != null;
    internal EnemyMotor Motor => motor;
    internal Color OriginalColor => originalColor;
    internal Transform Target => player;
    // 자체 판단 루프가 없는 몬스터만 Selector에 실행 권한을 준다.
    internal bool SupportsSelector =>
        damageProvider == null || !damageProvider.PreventsBehavior;
    protected virtual bool IsInvincible =>
        (damageProviderComponent != null && damageProviderComponent.isActiveAndEnabled &&
         damageProvider != null && damageProvider.IsInvincible) ||
        (dodgeProviderComponent != null && dodgeProviderComponent.isActiveAndEnabled &&
         dodgeProvider != null && dodgeProvider.IsInvincible);

    // 아직 Motor로 이전하지 않은 몬스터용 임시 넉백 처리.
    private Coroutine _knockbackRoutine;

    protected virtual void Awake()
    {
        InitializeStats();

        motor = GetComponent<EnemyMotor>();
        brain = GetComponent<EnemyBrain>();
        animationModule = GetComponent<EnemyAnimationModule>();
        CacheOptionalContracts();
        Rigidbody body = GetComponent<Rigidbody>();
        if (motor != null && body != null) motor.SetRigidbody(body);

        hitFlashEffect = GetComponent<HitFlashEffect>();

        if (childSpriteRenderer == null) childSpriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (childSpriteRenderer != null) originalColor = childSpriteRenderer.color;
    }

    // 선택 기능 계약은 초기화 때 한 번만 찾는다.
    private void CacheOptionalContracts()
    {
        MonoBehaviour[] components = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour component in components)
        {
            if (dodgeProvider == null && component is IDodgeable)
            {
                dodgeProviderComponent = component;
                dodgeProvider = (IDodgeable)component;
            }

            if (damageProvider == null && component is IEnemyDamageHandler)
            {
                damageProviderComponent = component;
                damageProvider = (IEnemyDamageHandler)component;
            }
        }
    }
    protected virtual void Start()
    {
        InitializePlayerReference();
    }

    protected void InitializePlayerReference()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Character");
            if (playerObject != null) player = playerObject.transform;
        }

        if (player != null && playerComponent == null)
            playerComponent = player.GetComponentInParent<Player>();
    }

    // 실제 충돌 대상이 현재 플레이어의 계층에 속하는지 확인한다.
    public bool IsPlayerHit(Collider hit)
    {
        if (hit == null || playerComponent == null) return false;
        return hit.transform == playerComponent.transform ||
            hit.transform.IsChildOf(playerComponent.transform);
    }

    // 공격 판정이 성립한 시점에만 호출한다.
    public bool TryDamagePlayer(float damage)
    {
        if (IsDead || !isActiveAndEnabled || !SupportsSelector ||
            playerComponent == null || playerComponent.Health == null || damage <= 0f)
            return false;

        float beforeHp = playerComponent.Health.CurrentHp; //디버그용(로그에 나온 데미지가 진짜로 플레이어에게 적용되었는지)
        playerComponent.Health.TakeDamage(damage); // 실제 플레이어의 Health 컴포넌트에 피해를 전달한다.
        float afterHp = playerComponent.Health.CurrentHp; //디버그용
        // 테스트용 로그
        Debug.Log($"[{name}] Player HP: {beforeHp} -> {afterHp}, " + $"실제 차감량: {beforeHp - afterHp}");

        return true;
    }

    // XZ 평면의 실제 위치 차이와 정규화된 이동 방향.
    protected internal Vector3 GetPlayerOffset()
    {
        if (player == null) return Vector3.zero;

        Vector3 offset = player.position - transform.position;
        offset.y = 0f;

        return offset;
    }

    protected internal Vector3 GetDirectionToPlayer()
    {
        return GetPlayerOffset().normalized;
    }

    protected internal bool IsPlayerInAttackRange()
    {
        if (player == null) return false;

        return GetPlayerOffset().sqrMagnitude <= attackRange * attackRange;
    }

    protected internal void UpdateFacingDirection(SpriteRenderer spriteRenderer)
    {
        if (player == null || spriteRenderer == null) return;

        bool playerIsRight = player.position.x > transform.position.x;
        bool flipX = playerIsRight != defaultFacingRight;
        if (animationModule != null) animationModule.SetFacingFlip(flipX);
        else spriteRenderer.flipX = flipX;
    }

    // 원본 스프라이트 방향과 flipX를 기준으로 좌우 방향을 반환.
    protected internal float GetFacingSign()
    {
        float facingSign = defaultFacingRight ? 1f : -1f;

        if (childSpriteRenderer != null && childSpriteRenderer.flipX) facingSign *= -1f;

        return facingSign;
    }

    protected internal Vector3 GetAwayFromPlayerDirection()
    {
        Vector3 direction = -GetPlayerOffset();

        if (direction.sqrMagnitude < 0.0001f) direction = new Vector3(-GetFacingSign(), 0f, 0f);

        return direction.normalized;
    }

    // 회피 능력이 없는 몬스터는 기본적으로 회피하지 않는다.
    protected virtual bool TryAvoidHit()
    {
        return dodgeProviderComponent != null && dodgeProviderComponent.isActiveAndEnabled &&
            dodgeProvider != null && dodgeProvider.TryAvoidHit(transform.position);
    }

    // 확률 및 공통 조건 검사와 회피 목표 위치 계산.
    protected internal bool TryGetDodgeTarget(float chance, float distance, float duration, Vector3 origin, out Vector3 targetPosition)
    {
        targetPosition = origin;

        if (!isActiveAndEnabled || IsDead || player == null || motor == null || !motor.isActiveAndEnabled || distance <= 0f || duration <= 0f) return false;

        if (chance <= 0f || (chance < 1f && UnityEngine.Random.value >= chance)) return false;

        targetPosition = origin + GetAwayFromPlayerDirection() * distance;
        return true;
    }

    protected bool ApplyDamageToHealth(float damage)
    {
        hp = Mathf.Max(0f, hp - damage);
        return hp <= 0f;
    }

    // 모든 일반 피격 요청은 이 메서드에서 공통 검사.
    public void Attacked(float damage, GameObject hitObject)
    {
        if (IsDead || damage <= 0f) return;

        if (IsInvincible)
        {
            Debug.Log($"[{name}] 피격 무시: 무적 상태");
            return;
        }

        if (TryAvoidHit())
        {
            Debug.Log($"[{name}] 회피 성공: 데미지 무시");
            return;
        }

        TakeDamage(damage);
    }

    public void RendDamageUI(float damage, Vector3 rendPos, bool canCri, bool isCri)
    {
        // 기존 IDamageable 인터페이스 호환용.
    }

    protected virtual void TakeDamage(float damage)
    {
        if (damageProviderComponent != null && damageProviderComponent.isActiveAndEnabled &&
            damageProvider != null && damageProvider.TryHandleDamage(damage)) return;

        bool isDead = ApplyDamageToHealth(damage);

        Debug.Log($"[{gameObject.name}] 피격! 남은 HP: {hp}");
        hitFlashEffect?.PlayHitFlash();

        if (isDead) Die();
    }

    protected virtual void Die()
    {
        if (deathStarted) return;

        deathStarted = true;

        // EnemyBrain에서 진행 중인 행동 중단
        brain?.StopBehavior();

        // EnemyBase 및 자식 Enemy에서 실행한 기존 코루틴 중단
        StopAllCoroutines();

        // 실제 이동 중단
        motor?.StopMovement();
        transform.DOKill();

        if (childSpriteRenderer != null)
        {
            childSpriteRenderer.DOKill();
            childSpriteRenderer.transform.DOKill();
        }

        OnEnemyDied?.Invoke();
        Destroy(gameObject);
    }

    public virtual void ApplyKnockback(Vector3 direction, float power)
    {
        if (!isActiveAndEnabled || IsDead || IsInvincible || power <= 0f) return;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f) return;

        if (motor != null)
        {
            motor.ApplyKnockback(direction, power);
            return;
        }

        // 미이전 몬스터의 기존 동작 유지.
        if (_knockbackRoutine != null) StopCoroutine(_knockbackRoutine);

        _knockbackRoutine = StartCoroutine(KnockbackRoutine(direction.normalized, power));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float distance)
    {
        const float duration = 0.15f;
        Vector3 start = transform.position;
        Vector3 end = start + direction * distance;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = 1f - (1f - t) * (1f - t);

            transform.position = Vector3.Lerp(start, end, easedT);
            yield return null;
        }

        _knockbackRoutine = null;
    }

    protected virtual void OnDisable()
    {
        brain?.StopBehavior();
        motor?.StopMovement();
    }
}
