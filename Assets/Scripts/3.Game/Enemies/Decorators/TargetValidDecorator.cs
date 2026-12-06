using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase))]
public sealed class TargetValidDecorator : EnemyDecorator
{
    private EnemyBase owner;

    private void Awake() => owner = GetComponent<EnemyBase>();

    public override bool IsMet() => owner != null && owner.HasTarget;
}
