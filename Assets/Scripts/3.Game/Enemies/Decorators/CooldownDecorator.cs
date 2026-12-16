using UnityEngine;

public sealed class CooldownDecorator : EnemyDecorator
{
    [SerializeField, Min(0f)] private float duration;
    private float readyAt;

    public float Duration => duration;
    public override bool IsMet() => Time.time >= readyAt;

    public void StartCooldown()
    {
        readyAt = Time.time + Mathf.Max(0f, duration);
    }

    public void Configure(float seconds) => duration = Mathf.Max(0f, seconds);
}
