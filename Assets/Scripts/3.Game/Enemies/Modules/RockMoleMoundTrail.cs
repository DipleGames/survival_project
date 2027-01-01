using UnityEngine;

// 실제 지하 이동 거리에 따라 수명이 독립적인 둔덕 표시를 남긴다.
[DisallowMultipleComponent]
[RequireComponent(typeof(BurrowModule), typeof(EnemyBase))]
public sealed class RockMoleMoundTrail : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float spacing = 0.35f;
    [SerializeField, Min(0.01f)] private float lifetime = 1f;
    [SerializeField] private Sprite moundSprite;

    private BurrowModule burrow;
    private SpriteRenderer sourceRenderer;
    private Vector3 previousPosition;
    private float distanceSinceMound;

    private void Awake()
    {
        burrow = GetComponent<BurrowModule>();
        sourceRenderer = GetComponent<EnemyBase>().childSpriteRenderer;
        previousPosition = transform.position;
    }

    private void LateUpdate()
    {
        Vector3 current = transform.position;
        if (burrow == null || burrow.State != BurrowModule.BurrowState.BurrowChase)
        {
            previousPosition = current;
            distanceSinceMound = 0f;
            return;
        }

        Vector3 delta = current - previousPosition;
        delta.y = 0f;
        float remaining = delta.magnitude;
        if (remaining < 0.0001f) return;

        Vector3 direction = delta / remaining;
        Vector3 cursor = previousPosition;
        float step = Mathf.Max(0.01f, spacing);
        while (distanceSinceMound + remaining >= step)
        {
            float advance = step - distanceSinceMound;
            cursor += direction * advance;
            remaining -= advance;
            SpawnMound(cursor);
            distanceSinceMound = 0f;
        }

        distanceSinceMound += remaining;
        previousPosition = current;
    }

    private void SpawnMound(Vector3 position)
    {
        if (moundSprite == null || sourceRenderer == null) return;

        GameObject mound = new GameObject("RockMoleUndergroundMound");
        mound.transform.position = position;
        mound.transform.rotation = transform.rotation;
        mound.transform.localScale = transform.lossyScale;

        GameObject display = new GameObject("Sprite");
        display.transform.SetParent(mound.transform, false);
        display.transform.localPosition = sourceRenderer.transform.localPosition;
        display.transform.localRotation = sourceRenderer.transform.localRotation;
        display.transform.localScale = sourceRenderer.transform.localScale;
        SpriteRenderer renderer = display.AddComponent<SpriteRenderer>();
        renderer.sprite = moundSprite;
        renderer.flipX = sourceRenderer.flipX;
        renderer.sortingLayerID = sourceRenderer.sortingLayerID;
        renderer.sortingOrder = sourceRenderer.sortingOrder - 1;
        renderer.color = Color.white;

        Destroy(mound, lifetime);
    }
}
