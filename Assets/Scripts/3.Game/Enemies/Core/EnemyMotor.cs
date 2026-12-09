using System;
using UnityEngine;
using DG.Tweening;

public class EnemyMotor : MonoBehaviour
{
    public enum MovementState
    {
        Idle,
        Dashing,
        Knockback,
        PullBack,
        Dodging
    }

    private MovementState currentState = MovementState.Idle;
    private Tween movementTween;
    private Rigidbody rb;
    private bool isStoppingMovement;
    private Vector3 requestedDirection;
    private float requestedSpeed;
    private bool hasMoveRequest;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField, Min(0f)] private float obstacleCheckDistance = 0.6f;
    [SerializeField, Range(0f, 90f)] private float sideStepAngle = 55f;

    public bool IsBusy => isStoppingMovement || currentState != MovementState.Idle;
    public bool IsDashing => currentState == MovementState.Dashing;
    public bool IsKnockback => currentState == MovementState.Knockback;
    public bool IsDodging => currentState == MovementState.Dodging;

    // Rigidbody를 사용하는 몬스터의 실제 이동 기준 위치.
    private Vector3 CurrentPosition => rb != null ? rb.position : transform.position;

    public void SetRigidbody(Rigidbody rigidbody)
    {
        rb = rigidbody;
    }

    public void Move(Vector3 direction, float speed)
    {
        if (rb != null)
        {
            if (IsBusy) return;
            requestedDirection = direction;
            requestedSpeed = speed;
            hasMoveRequest = true;
            return;
        }

        TryMoveStep(direction * speed * Time.deltaTime);
    }

    public void ClearMoveRequest()
    {
        hasMoveRequest = false;
        requestedDirection = Vector3.zero;
        requestedSpeed = 0f;
    }

    private void FixedUpdate()
    {
        if (rb == null || !hasMoveRequest || IsBusy) return;

        Vector3 direction = requestedDirection;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f || requestedSpeed <= 0f) return;
        direction.Normalize();

        Vector3 step = direction * requestedSpeed * Time.fixedDeltaTime;
        if (!IsMovementBlocked(direction * Mathf.Max(step.magnitude, obstacleCheckDistance)))
        {
            rb.MovePosition(rb.position + step);
            return;
        }

        Vector3 sideA = Quaternion.Euler(0f, sideStepAngle, 0f) * direction;
        Vector3 sideB = Quaternion.Euler(0f, -sideStepAngle, 0f) * direction;
        // 좁은 장애물 모서리에 양쪽 긴 검사선이 함께 걸려 멈추지 않도록 현재 이동 폭만큼 우회 방향을 확인한다.
        float sideProbeDistance = Mathf.Min(step.magnitude, obstacleCheckDistance);
        if (!IsMovementBlocked(sideA * sideProbeDistance))
            rb.MovePosition(rb.position + sideA * requestedSpeed * Time.fixedDeltaTime);
        else if (!IsMovementBlocked(sideB * sideProbeDistance))
            rb.MovePosition(rb.position + sideB * requestedSpeed * Time.fixedDeltaTime);
        else
        {
            // 대각선 진입이 양쪽 모서리에 막히면 우선 옆으로 이동해 장애물 앞을 벗어난다.
            Vector3 lateral = Vector3.Cross(Vector3.up, direction).normalized;
            float lateralDistance = step.magnitude;
            float clearanceDistance = Mathf.Max(lateralDistance, obstacleCheckDistance);
            if (!IsPositionBlocked(lateral * clearanceDistance))
            {
                rb.MovePosition(rb.position + lateral * lateralDistance);
            }
            else if (!IsPositionBlocked(-lateral * clearanceDistance))
                rb.MovePosition(rb.position - lateral * lateralDistance);
        }
    }

    private bool IsMovementBlocked(Vector3 displacement)
    {
        if (obstacleLayer.value == 0 || displacement.sqrMagnitude < 0.0001f) return false;
        Collider ownCollider = GetComponent<Collider>();
        Vector3 origin = ownCollider != null ? ownCollider.bounds.center : transform.position;
        float distance = displacement.magnitude;
        Vector3 direction = displacement.normalized;
        float radius = ownCollider != null
            ? Mathf.Max(0.1f, Mathf.Min(ownCollider.bounds.extents.x, ownCollider.bounds.extents.z) * 0.8f)
            : 0.3f;
        return Physics.SphereCast(origin, radius, direction, out _, Mathf.Min(distance, obstacleCheckDistance),
            obstacleLayer, QueryTriggerInteraction.Ignore);
    }

    private bool IsPositionBlocked(Vector3 offset)
    {
        if (obstacleLayer.value == 0) return false;
        Collider ownCollider = GetComponent<Collider>();
        Vector3 origin = ownCollider != null ? ownCollider.bounds.center : transform.position;
        float radius = ownCollider != null
            ? Mathf.Max(0.1f, Mathf.Min(ownCollider.bounds.extents.x, ownCollider.bounds.extents.z) * 0.8f)
            : 0.3f;
        return Physics.CheckSphere(origin + offset, radius, obstacleLayer, QueryTriggerInteraction.Ignore);
    }

    public bool TryMoveStep(Vector3 displacement)
    {
        if (!isActiveAndEnabled || IsBusy) return false;

        displacement.y = 0f;

        if (rb != null) rb.MovePosition(rb.position + displacement);

        else transform.position += displacement;

        return true;
    }

    public bool TryDash(Vector3 targetPosition, float duration, Action<bool> onFinished = null, Action onMoved = null)
    {
        return TryMoveTo(targetPosition, duration, Ease.OutQuad, MovementState.Dashing, onFinished, onMoved);
    }

    public bool TryPullBack(Vector3 targetPosition, float duration, Action<bool> onFinished = null)
    {
        return TryMoveTo(targetPosition, duration, Ease.OutQuad, MovementState.PullBack, onFinished);
    }

    public bool TryDodge(Vector3 targetPosition, float duration)
    {
        return TryMoveTo(targetPosition, duration, Ease.OutSine, MovementState.Dodging);
    }

    // 직선 이동은 Rigidbody와 Transform 경로를 구분.
    private bool TryMoveTo(Vector3 targetPosition, float duration, Ease ease, MovementState state, Action<bool> onFinished = null, Action onMoved = null)
    {
        if (!isActiveAndEnabled || IsBusy || duration <= 0f) return false;

        ClearMoveRequest();

        Tween tween;

        if (rb != null)
        {
            tween = rb.DOMove(targetPosition, duration).SetEase(ease).SetUpdate(UpdateType.Fixed);
        }

        else
        {
            tween = transform.DOMove(targetPosition, duration).SetEase(ease);
        }

        BeginMovement(tween, state, onFinished, onMoved);
        return true;
    }

    // 지그재그 돌진도 동일한 이동 주체를 사용.
    public bool TryDashPath(Vector3[] path, float duration, Action onMoved = null)
    {
        if (!isActiveAndEnabled || IsBusy || duration <= 0f || path == null || path.Length == 0) return false;

        ClearMoveRequest();

        Tween tween;

        if (rb != null)
        {
            tween = rb.DOPath(path, duration, PathType.Linear, PathMode.Full3D).SetEase(Ease.OutQuad).SetUpdate(UpdateType.Fixed);
        }
        else
        {
            tween = transform.DOPath(path, duration, PathType.Linear, PathMode.Full3D).SetEase(Ease.OutQuad);
        }

        BeginMovement(tween, MovementState.Dashing, onMoved: onMoved);
        return true;
    }

    public void ApplyKnockback(Vector3 direction, float distance)
    {
        direction.y = 0f;

        if (distance <= 0f || direction.sqrMagnitude < 0.0001f) return;

        Vector3 targetPosition = CurrentPosition + direction.normalized * distance;
        TryKnockbackTo(targetPosition, 0.15f);
    }

    // 넉백은 현재 진행 중인 이동을 중단하고 실행.
    public bool TryKnockbackTo(Vector3 targetPosition, float duration, Action<bool> onFinished = null)
    {
        if (!isActiveAndEnabled || isStoppingMovement || duration <= 0f) return false;

        StopMovement();

        return TryMoveTo(targetPosition, duration, Ease.OutQuad, MovementState.Knockback, onFinished);
    }

    // 정상 완료와 강제 중단을 구분하여 종료 콜백에 전달.
    private void BeginMovement(Tween tween, MovementState state, Action<bool> onFinished = null, Action onMoved = null)
    {
        currentState = state;
        bool completed = false;
        if (onMoved != null) tween.OnUpdate(() => onMoved());

        movementTween = tween.SetAutoKill(true).SetRecyclable(false).OnComplete(() => completed = true)
            .OnKill(() =>
            {
                if (movementTween == tween)
                {
                    movementTween = null;
                    currentState = MovementState.Idle;
                }

                onFinished?.Invoke(completed);
            });
    }

    // Kill 콜백이 실행되는 동안 새 이동이 시작되지 않도록 제어.
    public void StopMovement()
    {
        ClearMoveRequest();
        if (isStoppingMovement) return;

        isStoppingMovement = true;

        Tween previousTween = movementTween;
        movementTween = null;
        currentState = MovementState.Idle;

        try
        {
            if (previousTween != null && previousTween.IsActive())
                previousTween.Kill();
        }
        finally
        {
            isStoppingMovement = false;
        }
    }

    private void OnDisable()
    {
        StopMovement();
    }

}
