using UnityEngine;

[RequireComponent(typeof(EnemyBase))]
public sealed class TargetOutOfRangeDecorator : EnemyDecorator
{
    [SerializeField] private TargetInRangeDecorator range;
    private EnemyBase owner;

    private void Awake() => owner = GetComponent<EnemyBase>();

    public override bool IsMet() => owner != null && owner.HasTarget && range != null &&
        range.isActiveAndEnabled && range.gameObject == gameObject && !range.IsTargetInRange(owner);

    public void SetRange(TargetInRangeDecorator value) => range = value;
}
