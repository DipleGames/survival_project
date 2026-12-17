using UnityEngine;

// 저장된 월드 위치에 XZ 정사각형 경고를 표시한다.
[DisallowMultipleComponent]
public sealed class FixedAreaWarningModule : MonoBehaviour
{
    [SerializeField] private SpriteRenderer indicator;
    [SerializeField] private float groundOffset = 0.05f;

    public void Show(Vector3 center, Vector3 boxSize)
    {
        if (indicator == null || indicator.sprite == null) return;

        indicator.transform.position = center + Vector3.up * groundOffset;
        indicator.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Vector2 spriteSize = indicator.sprite.bounds.size;
        indicator.transform.localScale = new Vector3(
            boxSize.x / spriteSize.x, boxSize.z / spriteSize.y, 1f);
        indicator.enabled = true;
    }

    public void Hide()
    {
        if (indicator != null) indicator.enabled = false;
    }

    private void OnDisable() => Hide();
}
