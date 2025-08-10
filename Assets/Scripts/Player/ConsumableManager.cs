using UnityEngine;
using UnityEngine.InputSystem;

public class ConsumableManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerDamageHandler playerDamageHandler;
    private int healAmount = 15;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        playerDamageHandler = GetComponent<PlayerDamageHandler>();
    }

    public void UseHealPotion(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        int potionAmount = playerStats.GetHealPotions();
        if (potionAmount > 0)
        {
            playerStats.SpendHealPotion();
            playerDamageHandler.UsePotion(healAmount);
        }
    }
}
