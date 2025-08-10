using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]private PlayerData playerData;

    private float damage;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;
    public bool IsAttacking { get; private set; }

    private Animator animator;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        damage = playerData.damage;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed && !IsAttacking && playerMovement != null && playerMovement.IsGrounded && 
            !playerMovement.isDie && !playerMovement.isJump && !playerMovement.IsKnockedback && !playerMovement.GetIsDialogue())
        {
            IsAttacking = true;
            animator.ResetTrigger("takeDamage");
            animator.SetTrigger("Attack");
        }
    }

    public void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hits)
        {
            EnemyDamageHandler enemyHealth = enemy.GetComponent<EnemyDamageHandler>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    public void OnAttackEnd() 
    {
        IsAttacking = false;
    }

    public void CancelAttack()
    {
        IsAttacking = false;
        animator.ResetTrigger("Attack");
    }
}
