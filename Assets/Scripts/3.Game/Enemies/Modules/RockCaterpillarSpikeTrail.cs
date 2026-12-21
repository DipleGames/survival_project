using UnityEngine;

// 실제 이동 거리 한 칸마다 독립 수명의 가시를 남긴다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(RockSlimeRoomGate))]
public sealed class RockCaterpillarSpikeTrail : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float stepDistance = 1f;
    [SerializeField] private Sprite spikeSprite;
    [SerializeField] private Vector2 spikeVisualSize = new Vector2(0.8f, 0.8f);
    [SerializeField] private Vector3 spikeRotation = new Vector3(90f, 0f, 0f);
    [SerializeField] private Vector2 spikeHitSize = new Vector2(0.6f, 0.6f);
    [SerializeField] private LayerMask playerLayer = 1 << 6;
    [SerializeField, Min(0f)] private float spikeDamage = 1f;
    [SerializeField, Min(0.01f)] private float damageInterval = 1f;
    [SerializeField, Min(0.01f)] private float spikeLifetime = 1f;

    private EnemyBase owner;
    private RockSlimeRoomGate gate;
    private Vector3 previousPosition;
    private float distanceSinceSpike;
    private bool tracking;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        gate = GetComponent<RockSlimeRoomGate>();
    }

    private void LateUpdate()
    {
        if (owner == null || owner.IsDead || gate == null || !gate.IsAwake)
        {
            tracking = false;
            return;
        }

        Vector3 current = transform.position;
        if (!tracking)
        {
            previousPosition = current;
            distanceSinceSpike = 0f;
            tracking = true;
            return;
        }

        Vector3 delta = current - previousPosition;
        delta.y = 0f;
        float remaining = delta.magnitude;
        if (remaining < 0.0001f) return;

        Vector3 direction = delta / remaining;
        Vector3 cursor = previousPosition;
        float spacing = Mathf.Max(0.01f, stepDistance);
        while (distanceSinceSpike + remaining >= spacing)
        {
            float advance = spacing - distanceSinceSpike;
            cursor += direction * advance;
            remaining -= advance;
            SpawnSpike(cursor);
            distanceSinceSpike = 0f;
        }

        distanceSinceSpike += remaining;
        previousPosition = current;
    }

    private void SpawnSpike(Vector3 position)
    {
        GameObject spikeObject = new GameObject("RockCaterpillarSpike");
        spikeObject.transform.position = position;
        RockCaterpillarSpike spike = spikeObject.AddComponent<RockCaterpillarSpike>();
        spike.Initialize(spikeSprite, spikeVisualSize, spikeRotation, spikeHitSize,
            playerLayer, spikeDamage, damageInterval, spikeLifetime);
    }
}
