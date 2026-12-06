using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("Enemy Data")]
    [SerializeField] private EnemyData enemyData;

    public EnemyData Data => enemyData;

    [Header("런타임 능력치")]
    // EnemyData가 연결되지 않았다면 기존 설정값 사용
    public float moveSpeed = 3f;
    public float hp = 5f;
    public int attckDamege = 1;
    public float attackRange = 4f;

    [SerializeField] private float maxHp;
    public float MaxHp => maxHp;

    // EnemyData의 기본 능력치를 개별 몬스터에 적용
    protected void InitializeStats()
    {
        if (enemyData != null)
        {
            moveSpeed = enemyData.MoveSpeed;
            hp = enemyData.MaxHp;
            attckDamege = enemyData.AttackDamage;
            attackRange = enemyData.AttackRange;
        }

        // 최대 체력과 현재 체력을 구분
        maxHp = hp;
    }
}