using UnityEngine;

[CreateAssetMenu(fileName = "DA_Enemy", menuName = "Enemy/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("기본 능력치")]

    [SerializeField, Min(1f)]
    private float maxHp = 5f;

    [SerializeField, Min(0f)]
    private float moveSpeed = 3f;

    [SerializeField, Min(0)]
    private int attackDamage = 1;

    [SerializeField, Min(0f)]
    private float attackRange = 4f;

    // 외부에서는 기본 능력치를 조회만 할 수 있도록 제공
    public float MaxHp => maxHp;
    public float MoveSpeed => moveSpeed;
    public int AttackDamage => attackDamage;
    public float AttackRange => attackRange;
}