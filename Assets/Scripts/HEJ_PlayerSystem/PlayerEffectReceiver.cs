using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

[DisallowMultipleComponent]
[RequireComponent(typeof(Player))]
public class PlayerEffectReceiver : MonoBehaviour
{
    private readonly Dictionary<Object, float> slowSources = new Dictionary<Object, float>();
    private readonly List<Object> expiredSources = new List<Object>();
    private Player player;
    private PlayerMove playerMove;
    private PlayerHealth subscribedHealth;
    private bool slowActive;
    private Coroutine knockbackRoutine;
    private bool knockbackActive;

    public event Action<bool> OnSlowStateChanged;
    public bool HasActiveSlow => MoveSpeedMultiplier < 1f;
    public bool IsKnockbackActive => knockbackActive;

    public float MoveSpeedMultiplier => CalculateMoveSpeedMultiplier();

    private float CalculateMoveSpeedMultiplier()
    {
        if (!isActiveAndEnabled) return 1f;

        float multiplier = 1f;
        expiredSources.Clear();
        foreach (KeyValuePair<Object, float> entry in slowSources)
        {
            if (!IsSourceActive(entry.Key))
                expiredSources.Add(entry.Key);
            else
                multiplier = Mathf.Min(multiplier, entry.Value);
        }

        foreach (Object source in expiredSources)
            slowSources.Remove(source);

        SetSlowState(multiplier < 1f);
        return multiplier;
    }

    private void SetSlowState(bool active)
    {
        if (slowActive == active) return;
        slowActive = active;
        OnSlowStateChanged?.Invoke(active);
    }

    private void Awake()
    {
        player = GetComponent<Player>();
        playerMove = GetComponent<PlayerMove>();
    }

    // power는 EnemyMotor와 같은 XZ 월드 이동 거리로 해석한다.
    public void ApplyKnockback(Vector3 direction, float power)
    {
        if (!isActiveAndEnabled || playerMove == null || !playerMove.isActiveAndEnabled ||
            player == null || player.Health == null || player.Health.CurrentHp <= 0f || power <= 0f)
            return;

        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        StopKnockback();
        knockbackActive = true;
        knockbackRoutine = StartCoroutine(KnockbackRoutine(direction.normalized, power));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float distance)
    {
        const float duration = 0.15f;
        float elapsed = 0f;
        float previousProgress = 0f;

        while (elapsed < duration && playerMove != null && playerMove.isActiveAndEnabled)
        {
            elapsed = Mathf.Min(duration, elapsed + Time.deltaTime);
            float t = elapsed / duration;
            float progress = 1f - (1f - t) * (1f - t);
            playerMove.ApplyExternalDisplacement(direction * (distance * (progress - previousProgress)));
            previousProgress = progress;
            yield return null;
        }

        knockbackRoutine = null;
        knockbackActive = false;
    }

    private void StopKnockback()
    {
        if (knockbackRoutine != null) StopCoroutine(knockbackRoutine);
        knockbackRoutine = null;
        knockbackActive = false;
    }

    private void OnEnable()
    {
        SubscribeToDeath();
    }

    private void Start()
    {
        // Player.Awake 이후 생성된 Health에도 구독한다.
        SubscribeToDeath();
    }

    // 동일 원인의 재등록은 기존 배율만 갱신한다.
    public void RegisterSlow(Object source, float multiplier)
    {
        if (!isActiveAndEnabled || !IsSourceActive(source) ||
            float.IsNaN(multiplier) || multiplier < 0f || multiplier > 1f ||
            (player != null && player.Health != null && player.Health.CurrentHp <= 0f))
            return;

        slowSources[source] = multiplier;
        CalculateMoveSpeedMultiplier();
    }

    public void UnregisterSlow(Object source)
    {
        if (!ReferenceEquals(source, null))
            slowSources.Remove(source);
        CalculateMoveSpeedMultiplier();
    }

    private void SubscribeToDeath()
    {
        if (player == null || player.Health == null || subscribedHealth == player.Health) return;

        UnsubscribeFromDeath();
        subscribedHealth = player.Health;
        subscribedHealth.OnDied += ClearEffects;
    }

    private void UnsubscribeFromDeath()
    {
        if (subscribedHealth == null) return;

        subscribedHealth.OnDied -= ClearEffects;
        subscribedHealth = null;
    }

    private void ClearEffects()
    {
        StopKnockback();
        slowSources.Clear();
        expiredSources.Clear();
        SetSlowState(false);
    }

    private void OnDisable()
    {
        ClearEffects();
        UnsubscribeFromDeath();
    }

    private void OnDestroy()
    {
        ClearEffects();
        UnsubscribeFromDeath();
    }

    private static bool IsSourceActive(Object source)
    {
        if (source == null) return false;
        if (source is GameObject sourceObject) return sourceObject.activeInHierarchy;
        if (source is Component sourceComponent)
        {
            if (!sourceComponent.gameObject.activeInHierarchy) return false;
            if (sourceComponent is Behaviour sourceBehaviour) return sourceBehaviour.isActiveAndEnabled;
        }

        return true;
    }
}
