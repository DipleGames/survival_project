using System.Collections;
using UnityEngine;

/// <summary>Player Sprite의 피격·감속 표시를 한 곳에서 선택한다.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerEffectReceiver))]
public sealed class PlayerEffectVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Color slowColor = new Color(0.6f, 0.35f, 0.85f, 1f);
    [SerializeField, Min(0f)] private float hitDuration = 0.2f;

    private Player player;
    private PlayerEffectReceiver effectReceiver;
    private PlayerHealth subscribedHealth;
    private Color originalColor;
    private float previousHp;
    private float previousMaxHp;
    private bool slowed;
    private bool hitActive;
    private Coroutine hitRoutine;

    private void Awake()
    {
        player = GetComponent<Player>();
        effectReceiver = GetComponent<PlayerEffectReceiver>();
        if (targetRenderer == null)
        {
            Transform sprite = transform.Find("Sprite");
            if (sprite != null) targetRenderer = sprite.GetComponent<SpriteRenderer>();
        }

        if (targetRenderer != null) originalColor = targetRenderer.color;
    }

    private void OnEnable()
    {
        if (effectReceiver != null)
        {
            effectReceiver.OnSlowStateChanged += HandleSlowStateChanged;
            slowed = effectReceiver.HasActiveSlow;
        }

        SubscribeHealth();
        RefreshColor();
    }

    private void Start()
    {
        // Player.Awake 이후 생성된 Health를 연결한다.
        SubscribeHealth();
    }

    private void SubscribeHealth()
    {
        if (player == null || player.Health == null || subscribedHealth == player.Health) return;

        UnsubscribeHealth();
        subscribedHealth = player.Health;
        previousHp = subscribedHealth.CurrentHp;
        previousMaxHp = subscribedHealth.MaxHp;
        subscribedHealth.OnHealthChanged += HandleHealthChanged;
        subscribedHealth.OnDied += HandleDeath;
    }

    private void UnsubscribeHealth()
    {
        if (subscribedHealth == null) return;

        subscribedHealth.OnHealthChanged -= HandleHealthChanged;
        subscribedHealth.OnDied -= HandleDeath;
        subscribedHealth = null;
    }

    private void HandleSlowStateChanged(bool active)
    {
        slowed = active;
        RefreshColor();
    }

    private void HandleHealthChanged(float currentHp, float maxHp)
    {
        bool tookDamage = currentHp > 0f && currentHp < previousHp &&
            Mathf.Approximately(maxHp, previousMaxHp);
        previousHp = currentHp;
        previousMaxHp = maxHp;
        if (!tookDamage) return;

        if (hitRoutine != null) StopCoroutine(hitRoutine);
        hitActive = true;
        RefreshColor();
        hitRoutine = StartCoroutine(ShowHitColor());
    }

    private IEnumerator ShowHitColor()
    {
        yield return new WaitForSeconds(hitDuration);
        hitRoutine = null;
        hitActive = false;
        RefreshColor();
    }

    private void HandleDeath()
    {
        StopHitColor();
        slowed = false;
        RefreshColor();
    }

    private void StopHitColor()
    {
        if (hitRoutine != null) StopCoroutine(hitRoutine);
        hitRoutine = null;
        hitActive = false;
    }

    private void RefreshColor()
    {
        if (targetRenderer == null) return;

        Color color = hitActive ? Color.Lerp(originalColor, Color.red, 0.5f) : slowed ? slowColor : originalColor;
        color.a = originalColor.a;
        targetRenderer.color = color;
    }

    private void OnDisable()
    {
        if (effectReceiver != null) effectReceiver.OnSlowStateChanged -= HandleSlowStateChanged;
        UnsubscribeHealth();
        StopHitColor();
        slowed = false;
        if (targetRenderer != null) targetRenderer.color = originalColor;
    }
}
