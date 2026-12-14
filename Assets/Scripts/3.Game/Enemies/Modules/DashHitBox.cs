using System;
using UnityEngine;

/// <summary>Motor의 돌진 이동 콜백에서 경로 충돌과 1회 적중을 관리한다.</summary>
[DisallowMultipleComponent]
public sealed class DashHitBox : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float width = 1f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private bool debugDraw;

    private EnemyBase owner;
    private Collider bodyCollider;
    private Vector3 previousCenter;
    private Action<Collider> onPlayerHit;
    private bool isActive;
    private bool hitPlayer;
    private int activeTargetLayers;

    public float Width => width;
    public LayerMask TargetLayers => targetLayers;
    public bool IsActive => isActive;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        bodyCollider = GetComponent<Collider>();
    }

    public void Begin(Action<Collider> hitCallback)
    {
        onPlayerHit = hitCallback;
        hitPlayer = false;
        activeTargetLayers = targetLayers.value;
        // 프로젝트 Player Collider가 Player와 다른 Layer에 배치된 경우도 계층 검사까지 전달한다.
        if (owner != null && owner.Target != null)
        {
            foreach (Collider playerCollider in owner.Target.GetComponentsInChildren<Collider>())
                activeTargetLayers |= 1 << playerCollider.gameObject.layer;
        }
        previousCenter = bodyCollider != null ? bodyCollider.bounds.center : transform.position;
        isActive = true;
        if (debugDraw) Debug.Log($"[{name}] DashHitBox 시작: center={previousCenter}, layers={activeTargetLayers}");
        CheckMovement();
    }

    public void CheckMovement()
    {
        if (!isActive || hitPlayer || owner == null) return;

        Vector3 center = bodyCollider != null ? bodyCollider.bounds.center : transform.position;
        Vector3 halfExtents = new Vector3(width * 0.5f, bodyCollider != null ? bodyCollider.bounds.extents.y : 0.5f, width * 0.5f);
        Vector3 step = center - previousCenter;
        Vector3 start = previousCenter;
        previousCenter = center;

        foreach (Collider hit in Physics.OverlapBox(start, halfExtents, Quaternion.identity, activeTargetLayers, QueryTriggerInteraction.Collide))
            if (TryHitPlayer(hit)) return;

        if (step.sqrMagnitude < 0.000001f) return;
        foreach (RaycastHit hit in Physics.BoxCastAll(start, halfExtents, step.normalized, Quaternion.identity,
                     step.magnitude, activeTargetLayers, QueryTriggerInteraction.Collide))
            if (TryHitPlayer(hit.collider)) return;

        foreach (Collider hit in Physics.OverlapBox(center, halfExtents, Quaternion.identity, activeTargetLayers, QueryTriggerInteraction.Collide))
            if (TryHitPlayer(hit)) return;
    }

    public void End()
    {
        isActive = false;
        onPlayerHit = null;
    }

    private bool TryHitPlayer(Collider hit)
    {
        if (!owner.IsPlayerHit(hit)) return false;
        hitPlayer = true;
        if (debugDraw) Debug.Log($"[{name}] Player collider 적중: {hit.name}, layer={hit.gameObject.layer}");
        onPlayerHit?.Invoke(hit);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (!debugDraw || !isActive) return;
        Vector3 center = bodyCollider != null ? bodyCollider.bounds.center : transform.position;
        float halfY = bodyCollider != null ? bodyCollider.bounds.extents.y : 0.5f;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, new Vector3(width, halfY * 2f, width));
        Gizmos.DrawLine(previousCenter, center);
    }

    private void OnDisable() => End();
}
