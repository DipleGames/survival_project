using DG.Tweening;
using UnityEngine;

// 돌진 준비 중 표시되는 기존 범위 경고를 관리한다.
[DisallowMultipleComponent]
public sealed class WarningIndicatorModule : MonoBehaviour
{
    [SerializeField] private Transform indicator;
    [SerializeField] private Ease fillEase = Ease.InQuad;

    private Tween scaleTween;

    public bool IsVisible => indicator != null && indicator.gameObject.activeSelf;
    public Transform Indicator => indicator;

    public void ConfigureIfMissing(Transform value)
    {
        if (indicator == null) indicator = value;
    }

    public void Show(Vector3 direction, float width, float duration)
    {
        if (indicator == null) return;

        Clear();
        indicator.gameObject.SetActive(true);
        indicator.localPosition = Vector3.zero;
        if (direction != Vector3.zero)
            indicator.rotation = Quaternion.LookRotation(direction, Vector3.up) * Quaternion.Euler(90f, -90f, 0f);

        indicator.localScale = new Vector3(0f, 1f, 1f);
        scaleTween = indicator.DOScaleX(width, duration).SetEase(fillEase).SetRecyclable(false);
    }

    public void Clear()
    {
        scaleTween?.Kill();
        scaleTween = null;
        if (indicator == null) return;

        indicator.localScale = new Vector3(0f, 1f, 1f);
        indicator.gameObject.SetActive(false);
    }

    private void OnDisable() => Clear();
}
