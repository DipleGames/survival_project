using DG.Tweening;
using UnityEngine;

/// <summary>Rock Golem 돌진 중 화면용 스프라이트 회전과 선택적 먼지를 제어한다.</summary>
[DisallowMultipleComponent]
public sealed class RollingVisualModule : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField, Min(1f)] private float degreesPerSecond = 720f;
    [SerializeField] private ParticleSystem rollDust;

    private Quaternion initialLocalRotation;
    private Tween rotationTween;
    private bool hasInitialRotation;

    private void Awake()
    {
        if (visual == null)
        {
            SpriteRenderer renderer = GetComponentInChildren<SpriteRenderer>(true);
            if (renderer != null) visual = renderer.transform;
        }

        CacheInitialRotation();
    }

    private void CacheInitialRotation()
    {
        if (visual == null || hasInitialRotation) return;
        initialLocalRotation = visual.localRotation;
        hasInitialRotation = true;
    }

    public void BeginRoll(Vector3 worldDirection)
    {
        EndRoll();
        Vector3 localDirection = transform.InverseTransformDirection(worldDirection);
        float dominantDirection = Mathf.Abs(localDirection.x) > Mathf.Abs(localDirection.y)
            ? localDirection.x
            : localDirection.y;
        float sign = dominantDirection >= 0f ? -1f : 1f;

        if (visual != null)
        {
            CacheInitialRotation();
            float duration = 360f / Mathf.Max(1f, degreesPerSecond);
            rotationTween = visual.DOLocalRotate(
                    initialLocalRotation.eulerAngles + Vector3.forward * (360f * sign),
                    duration, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart)
                .SetRecyclable(false);
        }

        if (rollDust != null) rollDust.Play(true);
    }

    public void EndRoll()
    {
        rotationTween?.Kill();
        rotationTween = null;
        if (visual != null && hasInitialRotation) visual.localRotation = initialLocalRotation;
        if (rollDust != null) rollDust.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnDisable() => EndRoll();
}
