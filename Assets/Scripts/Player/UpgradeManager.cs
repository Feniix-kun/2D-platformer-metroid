using UnityEngine;
using Yarn.Unity;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private DialogueRunner dialogueRunner;
    private int weaponUpgradeLevel = 0;
    private int armorUpgradeLevel = 0;

    public int GetWeaponUpgradeCost()
    {
        return 10 * (int)Mathf.Pow(2, weaponUpgradeLevel);
    }

    public int GetArmorUpgradeCost()
    {
        return 10 * (int)Mathf.Pow(2, armorUpgradeLevel);
    }

    [YarnCommand("get_upgrade_cost")]
    public void GetUpgeadeCost()
    {
        dialogueRunner.VariableStorage.SetValue("$weaponUpgradeCost", GetWeaponUpgradeCost());
        dialogueRunner.VariableStorage.SetValue("$armorUpgradeCost", GetArmorUpgradeCost());
    }

    [YarnCommand("upgrade_armor")]
    public void UpgradeArmor()
    {
        if (playerStats.GetCoins() >= GetArmorUpgradeCost())
        {
            playerStats.SetDefenseCount(1);
            playerStats.SpendCoins(GetArmorUpgradeCost());
            armorUpgradeLevel++;
            dialogueRunner.VariableStorage.SetValue("$isUpgrade", true);
        }
        else
        {
            dialogueRunner.VariableStorage.SetValue("$isUpgrade", false);
        }
    }

    [YarnCommand("upgrade_weapon")]
    public void UpgradeWeapon()
    {
        if(playerStats.GetCoins() >= GetWeaponUpgradeCost())
        {
            playerStats.SetDamageCount(1);
            playerStats.SpendCoins(GetWeaponUpgradeCost());
            weaponUpgradeLevel++;
            dialogueRunner.VariableStorage.SetValue("$isUpgrade", true);
        }
        else
        {
            dialogueRunner.VariableStorage.SetValue("$isUpgrade", false);
        }
    }

    public void SetWeaponUpgradeLevel(int lvl)
    {
        weaponUpgradeLevel = lvl - 1;
    }

    public void SetArmorUpgradeLevel(int lvl)
    {
        armorUpgradeLevel = lvl - 1;
    }
}
