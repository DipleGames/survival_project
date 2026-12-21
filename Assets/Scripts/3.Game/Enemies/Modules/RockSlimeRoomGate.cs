using UnityEngine;

// 지정한 방 감지 범위에 Player가 들어올 때 추격과 접촉 피해를 켠다.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class RockSlimeRoomGate : MonoBehaviour
{
    [SerializeField] private Vector2 roomSize = new Vector2(16f, 16f);
    [SerializeField] private LayerMask playerLayer = 1 << 6;
    [SerializeField] private ContactDamageModule contactDamage;
    public bool IsAwake { get; private set; }

    private void Awake()
    {
        if (contactDamage == null) contactDamage = GetComponent<ContactDamageModule>();
        if (contactDamage != null) contactDamage.enabled = false;
    }

    private void Update()
    {
        if (IsAwake) return;
        Collider[] hits = Physics.OverlapBox(transform.position, new Vector3(roomSize.x * 0.5f, 2f, roomSize.y * 0.5f),
            Quaternion.identity, playerLayer, QueryTriggerInteraction.Collide);
        foreach (Collider hit in hits)
        {
            Player player = hit.GetComponentInParent<Player>();
            if (player == null || !player.isActiveAndEnabled || player.Health == null || player.Health.CurrentHp <= 0f) continue;
            IsAwake = true;
            if (contactDamage != null) contactDamage.enabled = true;
            break;
        }
    }
}
