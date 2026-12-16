using UnityEngine;

/// <summary>선택적으로 Animator가 있는 Enemy의 이동 및 요청 애니메이션을 제어한다.</summary>
[DisallowMultipleComponent]
public sealed class EnemyAnimationModule : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string walkForwardState = "Walk_F";
    [SerializeField] private string walkRightState = "Walk_R";
    [SerializeField] private string walkBackState = "Walk_B";
    [SerializeField] private string curlForwardState = "Curl_F";
    [SerializeField] private string curlRightState = "Curl_R";
    [SerializeField] private string curlBackState = "Curl_B";
    [SerializeField] private string uncurlForwardState = "Uncurl_F";
    [SerializeField] private string uncurlRightState = "Uncurl_R";
    [SerializeField] private string uncurlBackState = "Uncurl_B";

    private int currentState;
    private bool actionLocked;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<SpriteRenderer>(true);
    }

    private void OnEnable()
    {
        actionLocked = false;
        PlayState(idleState);
    }

    private void OnDisable()
    {
        actionLocked = false;
        currentState = 0;
        if (targetRenderer != null) targetRenderer.flipX = false;
        if (animator != null && animator.isActiveAndEnabled)
        {
            int idleHash = Animator.StringToHash(idleState);
            if (animator.HasState(0, idleHash)) animator.Play(idleHash, 0, 0f);
        }
    }

    public void PlayMovement(Vector3 worldDirection)
    {
        if (actionLocked || animator == null) return;
        Vector3 local = transform.InverseTransformDirection(worldDirection);
        if (Mathf.Abs(local.x) > Mathf.Abs(local.y))
        {
            if (targetRenderer != null) targetRenderer.flipX = local.x < 0f;
            PlayState(walkRightState);
        }
        else
        {
            if (targetRenderer != null) targetRenderer.flipX = false;
            PlayState(local.y >= 0f ? walkBackState : walkForwardState);
        }
    }

    public void PlayIdle()
    {
        if (!actionLocked) PlayState(idleState);
    }

    /// <summary>행동 Task에서 명시적으로 요청한 State를 재생하고 이동 State의 덮어쓰기를 막는다.</summary>
    public bool PlayAction(string stateName, bool flipX = false)
    {
        if (string.IsNullOrEmpty(stateName) || animator == null) return false;
        bool wasLocked = actionLocked;
        actionLocked = true;
        if (targetRenderer != null) targetRenderer.flipX = flipX;
        bool played = PlayState(stateName);
        if (!played) actionLocked = wasLocked;
        return played;
    }

    public bool PlayCurl(Vector3 worldDirection) => PlayDirectionalAction(
        worldDirection, curlForwardState, curlRightState, curlBackState);

    public bool PlayRoll() => PlayAction("Roll");

    public bool PlayUncurl(Vector3 worldDirection) => PlayDirectionalAction(
        worldDirection, uncurlForwardState, uncurlRightState, uncurlBackState);

    public void EndAction()
    {
        actionLocked = false;
        PlayState(idleState);
    }

    public void SetFacingFlip(bool flipX)
    {
        // 액션이 고정한 방향은 일반 Facing 요청으로 덮어쓰지 않는다.
        if (actionLocked) return;
        if (targetRenderer != null) targetRenderer.flipX = flipX;
    }

    private bool PlayDirectionalAction(Vector3 worldDirection, string forward, string right, string back)
    {
        Vector3 local = transform.InverseTransformDirection(worldDirection);
        bool horizontal = Mathf.Abs(local.x) > Mathf.Abs(local.y);
        if (targetRenderer != null) targetRenderer.flipX = horizontal && local.x < 0f;
        return PlayAction(horizontal ? right : (local.y >= 0f ? back : forward),
            horizontal && local.x < 0f);
    }

    private bool PlayState(string stateName)
    {
        if (animator == null || string.IsNullOrEmpty(stateName)) return false;
        int hash = Animator.StringToHash(stateName);
        if (currentState == hash) return true;
        if (!animator.HasState(0, hash)) return false;
        animator.Play(hash, 0, 0f);
        currentState = hash;
        return true;
    }
}
