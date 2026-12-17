using System.Collections.Generic;
using UnityEngine;

// Rock Mole의 잠입 상태와 임시 Sprite 표시를 한곳에서 관리한다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class BurrowModule : MonoBehaviour, IEnemyDamageHandler
{
    public enum BurrowState
    {
        Idle,
        Burrow,
        BurrowChase,
        AttackPreparation,
        Emerge,
        ExposedCooldown
    }

    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField, Range(0f, 1f)] private float burrowAlpha = 0.35f;

    private Color colorBeforeBurrow;
    private bool hasSavedColor;
    private Collider bodyCollider;
    private readonly List<Collider> ignoredPlayerColliders = new List<Collider>();
    private BurrowState state = BurrowState.Idle;

    public BurrowState State => state;
    public bool AllowsContactDamage => state == BurrowState.Idle ||
        state == BurrowState.ExposedCooldown;
    public bool IsInvincible => state == BurrowState.Burrow ||
        state == BurrowState.BurrowChase || state == BurrowState.AttackPreparation;
    public bool PreventsBehavior => false;
    public bool TryHandleDamage(float damage) => IsInvincible;

    private void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponent<EnemyBase>().childSpriteRenderer;
        bodyCollider = GetComponent<Collider>();
    }

    public void BeginBurrow()
    {
        if (!hasSavedColor && targetRenderer != null)
        {
            colorBeforeBurrow = targetRenderer.color;
            hasSavedColor = true;
        }

        state = BurrowState.Burrow;
        IgnorePlayerCollision();
        if (targetRenderer != null && hasSavedColor)
        {
            Color color = colorBeforeBurrow;
            color.a *= burrowAlpha;
            targetRenderer.color = color;
        }
    }

    public void BeginChase() => state = BurrowState.BurrowChase;

    public void BeginAttackPreparation() => state = BurrowState.AttackPreparation;

    // 출현 순간부터 피격과 물리 충돌을 다시 허용한다.
    public void Emerge()
    {
        state = BurrowState.Emerge;
        RestoreAppearanceAndCollision();
    }

    public void BeginExposedCooldown() => state = BurrowState.ExposedCooldown;

    // 행동 중단·사망·비활성화에서 같은 원복 경로를 사용한다.
    public void ResetState()
    {
        state = BurrowState.Idle;
        RestoreAppearanceAndCollision();
    }

    private void IgnorePlayerCollision()
    {
        if (bodyCollider == null || ignoredPlayerColliders.Count > 0) return;

        EnemyBase owner = GetComponent<EnemyBase>();
        if (owner == null || !owner.HasTarget) return;

        foreach (Collider other in owner.Target.GetComponentsInChildren<Collider>())
        {
            // 공격 조회에 쓰는 Player Trigger는 유지한다.
            if (other == null || other.isTrigger || !other.enabled) continue;
            Physics.IgnoreCollision(bodyCollider, other, true);
            ignoredPlayerColliders.Add(other);
        }
    }

    private void RestoreAppearanceAndCollision()
    {
        if (targetRenderer != null && hasSavedColor) targetRenderer.color = colorBeforeBurrow;
        hasSavedColor = false;

        foreach (Collider other in ignoredPlayerColliders)
            if (bodyCollider != null && other != null && bodyCollider.enabled && other.enabled &&
                bodyCollider.gameObject.activeInHierarchy && other.gameObject.activeInHierarchy)
                Physics.IgnoreCollision(bodyCollider, other, false);
        ignoredPlayerColliders.Clear();
    }

    private void OnDisable() => ResetState();
}
