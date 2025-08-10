using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamageHandler : MonoBehaviour
{
    [SerializeField] private UIManager manager;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private PlayerStats stats;
    [SerializeField] private DeathUIManager deathUI;
    private PlayerMovement playerMovement;
    private Rigidbody2D rb;

    private float currentHealth;
    private float maxHealth;
    public bool shortHit {  get; private set; }
    public bool IsDead { get; private set; }
    private bool IsKnockedback = false;
    //private bool isDie = false;
    private readonly float deathDelay = 1.5f;

    public void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = playerData.maxHealth;
        maxHealth = playerData.maxHealth;
    }

    void Start()
    {
        if(manager == null)
        {
            manager = FindAnyObjectByType<UIManager>();
        }
        //currentHealth = maxHealth;
        //healthBar.SetHealth(currentHealth / maxHealth);
        manager.SetHealth(currentHealth / maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead) return;
        int defense = stats.GetDefenseCount();
        if(defense >= damage)
        {
            currentHealth -= 1;
        }
        else
        {
            currentHealth -= damage;
        }
        manager.SetHealth(currentHealth / maxHealth);
        if (currentHealth <= 0f)
        {
            //playerMovement.isDie = true;
            //IsDead = true;
            //StartCoroutine(DelayedDeath());
            Die();
            return;
        }
        if (IsKnockedback)
        {
            IsKnockedback = false;
            return;
        }
        shortHit = true;
        playerMovement.GetHit();

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playerMovement.isDie) return;
        if (collision.CompareTag("Enemy"))
        {
            EnemyAttack enemyDamage = collision.GetComponentInChildren<EnemyAttack>();
            if (enemyDamage != null)
            {
                IsKnockedback = true;
                TakeDamage(enemyDamage.GetknockbackDamage());
            }
            Vector2 knockbackDirection = (rb.position - (Vector2)collision.transform.position);
            knockbackDirection.y = 0;
            knockbackDirection = knockbackDirection.normalized;

            float knockbackForce = 7f;

            playerMovement.ApplyKnockback(knockbackDirection, knockbackForce);
        }
        if (collision.CompareTag("DeathZone"))
        {
            currentHealth = 0f;
            //playerMovement.isDie = true;
            //IsDead = true;
            manager.SetHealth(currentHealth / maxHealth);
            Die();
        }
    }

    public void OnEndShortHit()
    {
        shortHit = false;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public void SetData(float health, float maxHealth)
    {
        this.maxHealth = maxHealth;
        currentHealth = health;
        manager.SetHealth(currentHealth / maxHealth);
    }

    private void Die()
    {
        playerMovement.isDie = true;
        IsDead = true;
        StartCoroutine(DelayedDeath());
    }

    private IEnumerator DelayedDeath()
    {
        Debug.Log("deahtpanel");
        // Ждём на игровом таймере deathDelay секунд
        yield return new WaitForSeconds(deathDelay);

        // Показываем панель
        if (deathUI != null)
            deathUI.ShowDeathPanel();
        else
            Debug.LogWarning("DeathUIManager не назначен в PlayerStats");
    }

    public void UsePotion(int healAount)
    {
        currentHealth += healAount;
        manager.SetHealth(currentHealth / maxHealth);
    }
}
