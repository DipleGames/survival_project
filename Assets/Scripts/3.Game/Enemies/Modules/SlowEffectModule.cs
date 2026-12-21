using System.Collections.Generic;
using UnityEngine;

/// <summary>Enemy의 접촉 범위에 있는 Player에게 조건 지속형 감속을 요청한다.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class SlowEffectModule : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float slowMultiplier = 0.7f;
    [SerializeField] private LayerMask targetLayers = 1 << 6;
    [SerializeField] private Collider contactCollider;

    private readonly HashSet<Collider> touchingColliders = new HashSet<Collider>();
    private readonly List<Collider> staleColliders = new List<Collider>();
    private EnemyBase owner;
    private Player currentPlayer;
    private PlayerEffectReceiver currentReceiver;
    private PlayerEffectReceiver registeredReceiver;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        if (contactCollider == null) contactCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        if (owner != null) owner.OnEnemyDied += HandleEnemyDied;
    }

    private void OnTriggerEnter(Collider other) => TrackContact(other);

    private void OnTriggerStay(Collider other) => TrackContact(other);

    private void OnTriggerExit(Collider other)
    {
        if (!touchingColliders.Remove(other)) return;
        if (touchingColliders.Count == 0) ClearContacts("범위 이탈");
    }

    private void TrackContact(Collider other)
    {
        if (!isActiveAndEnabled || owner == null || owner.IsDead || !owner.isActiveAndEnabled ||
            contactCollider == null || !contactCollider.enabled ||
            !contactCollider.gameObject.activeInHierarchy || other == null ||
            !other.enabled || !other.gameObject.activeInHierarchy ||
            (targetLayers.value & (1 << other.gameObject.layer)) == 0 ||
            !owner.IsPlayerHit(other)) return;

        Player hitPlayer = other.GetComponentInParent<Player>();
        if (hitPlayer == null || !hitPlayer.isActiveAndEnabled ||
            hitPlayer.Health == null || hitPlayer.Health.CurrentHp <= 0f) return;

        if (currentPlayer != null && currentPlayer != hitPlayer)
            ClearContacts("대상 변경");

        currentPlayer = hitPlayer;
        touchingColliders.Add(other);

        if (currentReceiver == null)
            currentReceiver = hitPlayer.GetComponent<PlayerEffectReceiver>();

        if (currentReceiver == null || !currentReceiver.isActiveAndEnabled)
        {
            ReleaseSlow("수신기 비활성화");
            return;
        }

        // Stay 재요청은 수신기의 동일 source 등록을 갱신하며, 재활성화 후 누락도 복구한다.
        currentReceiver.RegisterSlow(this, slowMultiplier);
        if (registeredReceiver == currentReceiver) return;

        registeredReceiver = currentReceiver;
        Debug.Log($"[{name}] 감속 등록: 원인 {name}, 배율 {slowMultiplier:0.##}");
    }

    private void FixedUpdate()
    {
        if (touchingColliders.Count == 0) return;

        if (owner == null || owner.IsDead || !owner.isActiveAndEnabled ||
            currentPlayer == null || !currentPlayer.isActiveAndEnabled ||
            currentPlayer.Health == null || currentPlayer.Health.CurrentHp <= 0f ||
            contactCollider == null || !contactCollider.enabled ||
            !contactCollider.gameObject.activeInHierarchy)
        {
            ClearContacts("대상 또는 접촉 범위 소실");
            return;
        }

        // Exit가 누락된 Collider 파괴·비활성화·원거리 이동을 정리한다.
        staleColliders.Clear();
        Bounds contactBounds = contactCollider.bounds;
        foreach (Collider hit in touchingColliders)
        {
            if (hit == null || !hit.enabled || !hit.gameObject.activeInHierarchy ||
                !contactBounds.Intersects(hit.bounds))
                staleColliders.Add(hit);
        }

        foreach (Collider hit in staleColliders)
            touchingColliders.Remove(hit);

        if (touchingColliders.Count == 0)
            ClearContacts("마지막 접촉 소실");
        else if (registeredReceiver != null && !registeredReceiver.isActiveAndEnabled)
            ReleaseSlow("수신기 비활성화");
    }

    private void ReleaseSlow(string reason)
    {
        if (registeredReceiver == null) return;

        registeredReceiver.UnregisterSlow(this);
        Debug.Log($"[{name}] 감속 해제: 원인 {name}, 사유 {reason}, 배율 {slowMultiplier:0.##}");
        registeredReceiver = null;
    }

    private void ClearContacts(string reason)
    {
        ReleaseSlow(reason);
        touchingColliders.Clear();
        staleColliders.Clear();
        currentPlayer = null;
        currentReceiver = null;
    }

    private void HandleEnemyDied() => ClearContacts("Enemy 사망");

    private void OnDisable()
    {
        if (owner != null) owner.OnEnemyDied -= HandleEnemyDied;
        ClearContacts("Module 비활성화");
    }

    private void OnDestroy() => ClearContacts("Module 파괴");
}
