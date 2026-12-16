using DG.Tweening;
using UnityEngine;

// 기존 스프라이트 전조의 색상과 크기 Tween만 소유한다.
[DisallowMultipleComponent]
public sealed class SpriteTelegraphModule : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Transform scaleTarget;
    [SerializeField] private Color telegraphColor = Color.gray;
    [SerializeField] private Vector3 scaleMultiplier = new Vector3(1.2f, 0.8f, 1f);
    [SerializeField] private Ease scaleEase = Ease.OutQuad;
    [SerializeField] private Ease colorEase = Ease.InQuad;
    [SerializeField] private Color fallbackWarningColor = Color.yellow;

    private Tween colorTween;
    private Tween scaleTween;
    private Vector3 originalScale;
    private Color restoreColor;
    private Color temporaryColor;
    private bool scaleActive;
    private bool colorActive;
    private bool temporaryColorActive;

    public bool IsActive => scaleActive || colorActive || temporaryColorActive;
    public SpriteRenderer TargetRenderer => targetRenderer;

    public void ConfigureIfMissing(SpriteRenderer renderer, Transform target)
    {
        if (targetRenderer == null) targetRenderer = renderer;
        if (scaleTarget == null) scaleTarget = target;
    }

    public void Begin(Color baseColor, float duration)
    {
        Restore();
        if (scaleTarget != null)
        {
            originalScale = scaleTarget.localScale;
            scaleActive = true;
            scaleTween = scaleTarget.DOScale(Vector3.Scale(originalScale, scaleMultiplier), duration)
                .SetEase(scaleEase).SetRecyclable(false);
        }

        if (targetRenderer != null)
        {
            restoreColor = baseColor;
            colorActive = true;
            targetRenderer.color = baseColor;
            colorTween = targetRenderer.DOColor(telegraphColor, duration).SetEase(colorEase).SetRecyclable(false);
        }
    }

    public void ShowFallbackWarningColor()
    {
        if (targetRenderer == null) return;
        RestoreTemporaryColor();
        temporaryColor = targetRenderer.color;
        temporaryColorActive = true;
        targetRenderer.color = fallbackWarningColor;
    }

    public void RestoreTemporaryColor()
    {
        if (!temporaryColorActive) return;
        if (targetRenderer != null) targetRenderer.color = temporaryColor;
        temporaryColorActive = false;
    }

    public void Restore()
    {
        scaleTween?.Kill();
        colorTween?.Kill();
        scaleTween = null;
        colorTween = null;

        if (scaleActive && scaleTarget != null) scaleTarget.localScale = originalScale;
        if (colorActive && targetRenderer != null) targetRenderer.color = restoreColor;
        scaleActive = false;
        colorActive = false;
        RestoreTemporaryColor();
    }

    private void OnDisable() => Restore();
}
