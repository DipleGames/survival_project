using UnityEngine;

/// <summary>기존 ArcherArrow 생성 및 소유자 초기화를 담당한다.</summary>
[DisallowMultipleComponent]
public sealed class ProjectileModule : MonoBehaviour
{
    [SerializeField] private ArcherArrow projectilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private LayerMask targetLayers;

    public ArcherArrow ProjectilePrefab => projectilePrefab;
    public Transform SpawnPoint => spawnPoint;
    public float ProjectileSpeed => projectileSpeed;
    public LayerMask TargetLayers => targetLayers;

    public bool TryFire(Vector3 targetPosition, float facingSign, int damage, GameObject owner)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("[" + owner.name + "] Arrow Prefab이 지정되지 않았습니다.");
            return false;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : owner.transform.position;
        Vector3 aimPoint = targetPosition;
        aimPoint.y = position.y;
        Vector3 direction = aimPoint - position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) direction = new Vector3(facingSign, 0f, 0f);
        direction.Normalize();

        ArcherArrow projectile = Instantiate(projectilePrefab, position, projectilePrefab.transform.rotation);
        if (!projectile.gameObject.activeSelf) projectile.gameObject.SetActive(true);
        projectile.Initialize(direction, projectileSpeed, damage, owner, targetLayers);
        return true;
    }
}
