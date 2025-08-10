using UnityEngine;
using Yarn.Unity;

public class ShopFunctions : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private PlayerStats playerStats;
    private int healPotionPrice = 5;

    private int playerCoins;

    [YarnCommand("buy_heal_potion")]
    public void BuyHealPotion()
    {
        playerCoins = playerStats.GetCoins();
        if (playerCoins >= 5)
        {
            playerStats.SpendCoins(healPotionPrice);
            playerStats.AddHealPotions(1);
            //Debug.Log("Зелье куплено, осталось монет: " + playerCoins);

            dialogueRunner.VariableStorage.SetValue("$buyHealPotion", true);
        }
        else
        {
            //Debug.Log("Недостаточно монет!");
            dialogueRunner.VariableStorage.SetValue("$buyHealPotion", false);
        }
    }
}
