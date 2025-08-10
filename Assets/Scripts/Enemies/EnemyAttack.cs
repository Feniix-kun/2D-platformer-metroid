using UnityEngine;
using static EnemiesController;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private EnemiesData enemiesData;
    private float knockbackDamage;
    private float hitDamage;

    [SerializeField] private float attackRange = 1f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask playerLayer;

    public bool IsAttack {  get; private set; }
    private void Awake()
    {
        knockbackDamage = enemiesData.knockbackDamage;
        hitDamage = enemiesData.damage;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsAttack = true;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsAttack = true;
        }
    }

    public void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);

        foreach (Collider2D enemy in hits)
        {
            PlayerDamageHandler playerDamage = enemy.GetComponent<PlayerDamageHandler>();
            if (playerDamage != null && !playerDamage.IsDead)
            {
                playerDamage.TakeDamage(hitDamage);
            }
        }
    }

    public float GetknockbackDamage()
    {
        return knockbackDamage;
    }

    public void OnAttackEnd() 
    {
        IsAttack = false;
    }


    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
