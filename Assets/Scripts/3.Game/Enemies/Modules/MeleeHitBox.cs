using UnityEngine;

/// <summary>공격 Task가 호출하는 명시적 근접 판정 상자.</summary>
[DisallowMultipleComponent]
public sealed class MeleeHitBox : MonoBehaviour
{
    [SerializeField] private Vector3 boxSize = Vector3.one;
    [SerializeField] private float forwardOffset;
    [SerializeField] private LayerMask targetLayers;

    public Vector3 BoxSize => boxSize;
    public float ForwardOffset => forwardOffset;
    public LayerMask TargetLayers => targetLayers;

    public Vector3 GetCenter(Transform origin, float facingSign)
    {
        return GetCenter(origin, facingSign, forwardOffset);
    }

    public Vector3 GetCenter(Transform origin, float facingSign, float offset)
    {
        return origin.position + Vector3.right * (facingSign * offset);
    }

    public Collider[] Query(Vector3 center)
    {
        return Physics.OverlapBox(center, boxSize * 0.5f, Quaternion.identity, targetLayers);
    }

    // 기존 Archer Enemy 컴포넌트에 남은 유효한 Override를 전달한다.
}
