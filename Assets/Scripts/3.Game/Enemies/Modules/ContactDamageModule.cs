using UnityEngine;

/// <summary>Enemy 본체와 Player Trigger Collider의 접촉 피해를 수동 처리한다.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class ContactDamageModule : MonoBehaviour
{
    [Header("일반 접촉 피해")]
    [SerializeField, Min(0f)] private float contactDamage = 1f;
    [Header("기획 미확정 임시 설정")]
    [SerializeField, Min(0.01f), Tooltip("1초 간격은 프로토타입용 임시값입니다.")]
    private float damageInterval = 1f;
    [SerializeField] private LayerMask targetLayers = 1 << 6;
    [SerializeField] private Collider contactCollider;

    private EnemyBase owner;
    private RollingDashModule rollingDashModule;
    private BurrowModule burrowModule;
    private float nextDamageTime;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        rollingDashModule = GetComponent<RollingDashModule>();
        burrowModule = GetComponent<BurrowModule>();
        if (contactCollider == null) contactCollider = GetComponent<Collider>();
    }

    // 범위 공격 발동 직후에도 기존 접촉 간격 시각을 사용한다.
    public void SuppressFor(float seconds)
    {
        nextDamageTime = Mathf.Max(nextDamageTime, Time.time + Mathf.Max(0f, seconds));
    }

    private void OnTriggerEnter(Collider other) => TryApplyContactDamage(other);

    private void OnTriggerStay(Collider other) => TryApplyContactDamage(other);

    private void TryApplyContactDamage(Collider other)
    {
        if (owner == null || owner.IsDead || !owner.isActiveAndEnabled ||
            contactCollider == null || !contactCollider.enabled ||
            !contactCollider.gameObject.activeInHierarchy || other == null ||
            !other.enabled || !other.gameObject.activeInHierarchy)
            return;

        int layerBit = 1 << other.gameObject.layer;
        if ((targetLayers.value & layerBit) == 0 || !owner.IsPlayerHit(other)) return;

        if (burrowModule != null && burrowModule.isActiveAndEnabled &&
            !burrowModule.AllowsContactDamage) return;

        // Roll 중에는 DashHitBox만 피해를 주고, 유지 접촉의 직후 추가 피해도 막는다.
        if (rollingDashModule != null && rollingDashModule.isActiveAndEnabled &&
            rollingDashModule.IsInvincible)
        {
            nextDamageTime = Mathf.Max(nextDamageTime, Time.time + damageInterval);
            return;
        }

        if (Time.time < nextDamageTime) return;

        if (!owner.TryDamagePlayer(contactDamage)) return;

        nextDamageTime = Time.time + damageInterval;
        Debug.Log($"[{name}] 일반 접촉 피해 적중: {other.name}, 피해 요청: {contactDamage}");
    }
}
