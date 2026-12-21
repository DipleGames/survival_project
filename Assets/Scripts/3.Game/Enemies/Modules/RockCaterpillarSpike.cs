using UnityEngine;

// 비차단 Trigger가 Player와 닿은 경우에만 피해 게이트로 전달한다.
public sealed class RockCaterpillarSpike : MonoBehaviour
{
    private LayerMask playerLayer;
    private float damage, interval;

    public void Initialize(Sprite visual, Vector2 visualSize, Vector3 rotation, Vector2 contactSize,
        LayerMask targetLayer, float hitDamage, float damageInterval, float lifetime)
    {
        playerLayer = targetLayer;
        damage = hitDamage;
        interval = damageInterval;

        BoxCollider trigger = gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(contactSize.x, 2f, contactSize.y);
        Rigidbody body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        if (visual != null)
        {
            GameObject display = new GameObject("Sprite");
            display.transform.SetParent(transform, false);
            SpriteRenderer renderer = display.AddComponent<SpriteRenderer>();
            renderer.sprite = visual;
            display.transform.localRotation = Quaternion.Euler(rotation);
            display.transform.localScale = new Vector3(visualSize.x / visual.bounds.size.x,
                visualSize.y / visual.bounds.size.y, 1f);
        }

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider hit) => TryDamage(hit);
    private void OnTriggerStay(Collider hit) => TryDamage(hit);

    private void TryDamage(Collider hit)
    {
        if (hit == null || (playerLayer.value & (1 << hit.gameObject.layer)) == 0) return;
        Player player = hit.GetComponentInParent<Player>();
        if (player == null || !player.isActiveAndEnabled || player.Health == null ||
            player.Health.CurrentHp <= 0f) return;

        RockCaterpillarSpikeDamageGate gate = player.GetComponent<RockCaterpillarSpikeDamageGate>();
        if (gate == null) gate = player.gameObject.AddComponent<RockCaterpillarSpikeDamageGate>();
        gate.TryDamage(damage, interval);
    }
}
