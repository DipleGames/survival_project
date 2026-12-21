using UnityEngine;

// EnemyBase의 공통 사망 이벤트에서 독립 실행 오브젝트로 폭발을 인계한다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class RockSlimeDeathBurst : MonoBehaviour
{
    [SerializeField] private float delay = 1.5f;
    [SerializeField] private float explosionDamage = 3f;
    [SerializeField] private Vector2 areaSize = new Vector2(4f, 4f);
    [SerializeField] private float puddleLifetime = 3f;
    [SerializeField] private float puddleDamage = 1f;
    [SerializeField] private float puddleDamageInterval = 1f;
    [SerializeField, Range(0f, 1f)] private float slowMultiplier = 0.7f;
    [SerializeField] private float slowAfterExit = 0.3f;
    [SerializeField] private LayerMask playerLayer = 1 << 6;
    [SerializeField] private Sprite deathWaitSprite;
    [SerializeField] private Sprite puddleSprite;

    private EnemyBase owner;

    private void Awake() => owner = GetComponent<EnemyBase>();
    private void OnEnable() { if (owner != null) owner.OnEnemyDied += SpawnBurst; }
    private void OnDisable() { if (owner != null) owner.OnEnemyDied -= SpawnBurst; }

    private void SpawnBurst()
    {
        GameObject objectAtDeath = new GameObject("RockSlimeDeathBurst");
        objectAtDeath.transform.position = transform.position;
        objectAtDeath.transform.rotation = transform.rotation;
        objectAtDeath.transform.localScale = transform.lossyScale;
        RockSlimeBurstRuntime burst = objectAtDeath.AddComponent<RockSlimeBurstRuntime>();
        burst.Initialize(delay, explosionDamage, areaSize, puddleLifetime, puddleDamage,
            puddleDamageInterval, slowMultiplier, slowAfterExit, playerLayer,
            deathWaitSprite, puddleSprite, owner.childSpriteRenderer, owner.OriginalColor);
    }
}
