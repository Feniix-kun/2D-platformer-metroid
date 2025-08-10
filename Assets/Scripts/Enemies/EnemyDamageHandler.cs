using UnityEngine;

public class EnemyDamageHandler : MonoBehaviour
{
    [SerializeField] private EnemiesData enemiesData;
    [SerializeField] private EnemiesController enemiesController;

    private float health;
    private float damage;
    private float defense;

    public void Awake()
    {
        health = enemiesData.health;
        damage = enemiesData.damage;
        defense = enemiesData.defense;
    }

    public void TakeDamage(float damage)
    {
        if(defense >= damage)
        {
            health -= 1;
        }
        else
        {
            health -= damage;
        }
        if (health <= 0f)
        {
            enemiesController.IsDead = true;
            return;
        }
        enemiesController.IsHit = true;
    }
}
