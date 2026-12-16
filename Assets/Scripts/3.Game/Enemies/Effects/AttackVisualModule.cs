using DG.Tweening;
using UnityEngine;

// 기존 베기 및 단검 표시 오브젝트와 그 Tween의 수명을 관리한다.
[DisallowMultipleComponent]
public sealed class AttackVisualModule : MonoBehaviour
{
    [Header("베기 표시")]
    [SerializeField] private Transform slashIndicator;
    [SerializeField, Min(0f)] private float slashDuration = 0.3f;
    [Header("단검 표시")]
    [SerializeField] private GameObject daggerVisual;
    [SerializeField] private Transform daggerWarningPoint;
    [SerializeField] private Ease slashFadeEase = Ease.OutQuad;

    private Tween slashTween;
    private GameObject activeWarning;
    private Transform daggerTransform;
    private Vector3 daggerBaseLocalPosition;
    private Quaternion daggerBaseLocalRotation;

    public bool IsSlashVisible => slashIndicator != null && slashIndicator.gameObject.activeSelf;
    public bool IsDaggerVisible => daggerVisual != null && daggerVisual.activeSelf;
    public bool HasActiveWarning => activeWarning != null;
    public Transform SlashIndicator => slashIndicator;
    public float SlashDuration => slashDuration;
    public GameObject DaggerVisual => daggerVisual;
    public Transform DaggerWarningPoint => daggerWarningPoint;

    private void Awake()
    {
        CacheDaggerVisual();
        HideSlash();
    }

    public void ShowSlash(Vector3 center, float facingSign)
    {
        if (slashIndicator == null) return;

        ClearSlash();
        SpriteRenderer sprite = slashIndicator.GetComponentInChildren<SpriteRenderer>(true);
        Transform visual = sprite != null ? sprite.transform :
            slashIndicator.childCount > 0 ? slashIndicator.GetChild(0) : null;
        if (visual != null) visual.position = center;
        slashIndicator.gameObject.SetActive(true);

        if (sprite != null)
        {
            sprite.flipX = facingSign > 0f;
            Color color = sprite.color;
            color.a = 1f;
            sprite.color = color;
            slashTween = sprite.DOFade(0f, slashDuration).SetEase(slashFadeEase).SetRecyclable(false)
                .OnComplete(HideSlash);
        }
        else
        {
            slashTween = DOVirtual.DelayedCall(slashDuration, HideSlash).SetRecyclable(false);
        }
    }

    public void ClearSlash()
    {
        slashTween?.Kill();
        slashTween = null;
        HideSlash();
    }

    public bool ShowDaggerWarning()
    {
        if (daggerVisual == null) return false;
        Vector3 position = daggerWarningPoint != null ? daggerWarningPoint.position : transform.position;
        activeWarning = Instantiate(daggerVisual, position, Quaternion.identity);
        activeWarning.SetActive(true);
        return true;
    }

    public void BeginDaggerVisual(float facingSign)
    {
        ClearActiveWarning();
        if (!IsDaggerChild()) return;

        UpdateDaggerDirection(facingSign);
        daggerVisual.SetActive(true);
    }

    public void ClearDaggerVisual()
    {
        ClearActiveWarning();
        if (IsDaggerChild()) daggerVisual.SetActive(false);
    }

    private void CacheDaggerVisual()
    {
        if (!IsDaggerChild())
        {
            daggerTransform = null;
            return;
        }

        daggerTransform = daggerVisual.transform;
        daggerBaseLocalPosition = daggerTransform.localPosition;
        daggerBaseLocalRotation = daggerTransform.localRotation;
        daggerVisual.SetActive(false);
    }

    private bool IsDaggerChild()
    {
        return daggerVisual != null && daggerVisual.transform.IsChildOf(transform) &&
            daggerVisual.transform != transform;
    }

    private void UpdateDaggerDirection(float facingSign)
    {
        if (daggerTransform == null) return;
        Vector3 localPosition = daggerBaseLocalPosition;
        localPosition.x = Mathf.Abs(daggerBaseLocalPosition.x) * (facingSign < 0f ? -1f : 1f);
        daggerTransform.localPosition = localPosition;
        Quaternion directionRotation = facingSign < 0f ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
        daggerTransform.localRotation = directionRotation * daggerBaseLocalRotation;
    }

    private void ClearActiveWarning()
    {
        if (activeWarning == null) return;
        Destroy(activeWarning);
        activeWarning = null;
    }

    private void HideSlash()
    {
        if (slashIndicator != null) slashIndicator.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ClearSlash();
        ClearDaggerVisual();
    }
}
