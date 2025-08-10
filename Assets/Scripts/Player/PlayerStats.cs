using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private UIManager manager;
    [SerializeField] private PlayerDamageHandler playerDamageHandler;
    [SerializeField] private PlayerQuestLog playerQuestLog;
    [SerializeField] private UpgradeManager upgradeManager;

    private int coinAmount;
    private int healPotionAmount;
    private int damageCount;
    private int defenseCount;
    private float maxHealth;
    private float currentHealth;

    private bool isDataLoad = false;
    

    private void Awake()
    {
    }
    void Start()
    {
        if (manager == null)
        {
            manager = FindAnyObjectByType<UIManager>();
        }
        //if (PlayerDataTransfer.Instance != null && PlayerDataTransfer.Instance.HasLoadedData)
        //{
        //    Debug.Log("test загрузки");
        //    return;
        //}
        if (PlayerDataTransfer.Instance != null && PlayerDataTransfer.Instance.HasLoadedData)
        {
            Debug.Log("test загрузки");
            PlayerDataTransfer.Instance.ApplyDataToPlayer();
            return;
        }
        if (!isDataLoad)
        {
            coinAmount = playerData.coinAmount;
            healPotionAmount = playerData.healPotionAmount;
            manager.setPotionHeal(healPotionAmount);
            manager.SetCoin(coinAmount);
            damageCount = playerData.damage;
            defenseCount = playerData.defense;
            maxHealth = playerData.maxHealth;
            if (upgradeManager != null)
            {
                upgradeManager.SetArmorUpgradeLevel(defenseCount);
                upgradeManager.SetWeaponUpgradeLevel(damageCount);
            }
        }
        //coinAmount = playerData.coinAmount;
        //healPotionAmount = playerData.healPotionAmount;
        //manager.setPotionHeal(healPotionAmount);
        //manager.SetCoin(coinAmount);
        //damageCount = playerData.damage;
        //defenseCount = playerData.defense;
        //maxHealth = playerData.maxHealth;
        //if (upgradeManager != null)
        //{
        //    upgradeManager.SetArmorUpgradeLevel(defenseCount);
        //    upgradeManager.SetWeaponUpgradeLevel(damageCount);
        //}
        Debug.Log("second");
        //upgradeManager.SetArmorUpgradeLevel(defenseCount);
        //upgradeManager.SetWeaponUpgradeLevel(damageCount);
    }

    public void AddCoins(int amount)
    {
        coinAmount += amount;
        manager.SetCoin(coinAmount);
    }

    public void SpendCoins(int amount)
    {
        coinAmount -= amount;
        manager.SetCoin(coinAmount);
    }

    public int GetCoins()
    {
        return coinAmount;
    }

    public void AddHealPotions(int amount)
    {
        healPotionAmount += amount;
        manager.setPotionHeal(healPotionAmount);
    }

    public void SpendHealPotion()
    {
        healPotionAmount--;
        manager.setPotionHeal(healPotionAmount);
    }

    public int GetHealPotions()
    {
        return healPotionAmount;
    }

    public void SetDamageCount(int amount)
    {
        damageCount += amount;
    }

    public int GetDamageCount()
    {
        return damageCount;
    }

    public void SetDefenseCount(int amount)
    {
        defenseCount += amount;
    }

    public int GetDefenseCount()
    {
        return defenseCount;
    }

    public PlayerStatsData GetPlayersData()
    {
        currentHealth = playerDamageHandler.GetCurrentHealth();
        return new PlayerStatsData(damageCount, defenseCount, currentHealth, maxHealth, coinAmount, healPotionAmount);
    }

    public void SetPlayersData(PlayerStatsData data, List<Quest> quests)
    {
        currentHealth = data.CurrentHealth;
        maxHealth = data.MaxHealth;
        defenseCount = data.Defense;
        damageCount = data.Damage;
        coinAmount = data.Coin;
        healPotionAmount = data.Potion;
        playerDamageHandler.SetData(currentHealth, maxHealth);
        playerQuestLog.SetPlayerQuestLog(quests);
        manager.setPotionHeal(healPotionAmount);
        manager.SetCoin(coinAmount);
        if (upgradeManager == null)
            upgradeManager = FindFirstObjectByType<UpgradeManager>();
        if(upgradeManager != null)
        {
            upgradeManager.SetArmorUpgradeLevel(defenseCount);
            upgradeManager.SetWeaponUpgradeLevel(damageCount);
        }
        isDataLoad = true;
        Debug.Log(data.Coin.ToString());
    }

    public List<Quest> GetQuestList()
    {
        return playerQuestLog.GetPlayerQuestLog();
    }
}
