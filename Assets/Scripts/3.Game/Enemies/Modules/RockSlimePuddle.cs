using UnityEngine;

// 장판의 접촉 상태와 시각 표시만 관리한다. 피해 중복 제어는 Player 수신기가 맡는다.
public sealed class RockSlimePuddle : MonoBehaviour
{
    private Vector2 size;
    private float damage, interval, slow, afterExit;
    private LayerMask playerLayer;
    private Player touchingPlayer;

    public void Initialize(Vector2 areaSize, float lifetime, float contactDamage, float damageInterval,
        float slowMultiplier, float slowAfterExit, LayerMask targetLayer, Sprite visual)
    {
        size = areaSize; damage = contactDamage; interval = damageInterval;
        slow = slowMultiplier; afterExit = slowAfterExit; playerLayer = targetLayer;
        if (visual != null)
        {
            GameObject display = new GameObject("Sprite");
            display.transform.SetParent(transform, false);
            display.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            display.transform.localScale = new Vector3(size.x / visual.bounds.size.x, size.y / visual.bounds.size.y, 1f);
            SpriteRenderer renderer = display.AddComponent<SpriteRenderer>();
            renderer.sprite = visual;
            // 바닥(-2) 위, Player와 몬스터(0 이상) 뒤에 장판을 그린다.
            renderer.sortingLayerID = SortingLayer.NameToID("Default");
            renderer.sortingOrder = -1;
        }
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        Player found = null;
        Collider[] hits = Physics.OverlapBox(transform.position, new Vector3(size.x * 0.5f, 2f, size.y * 0.5f),
            Quaternion.identity, playerLayer, QueryTriggerInteraction.Collide);
        foreach (Collider hit in hits)
        {
            found = hit.GetComponentInParent<Player>();
            if (found != null && found.isActiveAndEnabled && found.Health != null && found.Health.CurrentHp > 0f) break;
            found = null;
        }
        if (touchingPlayer != null && touchingPlayer != found)
        {
            RockSlimePuddleReceiver previous = touchingPlayer.GetComponent<RockSlimePuddleReceiver>();
            if (previous != null) previous.Exit(this);
        }
        touchingPlayer = found;
        if (found == null) return;
        RockSlimePuddleReceiver receiver = found.GetComponent<RockSlimePuddleReceiver>();
        if (receiver == null) receiver = found.gameObject.AddComponent<RockSlimePuddleReceiver>();
        receiver.Touch(this, damage, interval, slow, afterExit);
    }

    private void OnDisable()
    {
        if (touchingPlayer == null) return;
        RockSlimePuddleReceiver receiver = touchingPlayer.GetComponent<RockSlimePuddleReceiver>();
        if (receiver != null) receiver.Exit(this);
    }
}
