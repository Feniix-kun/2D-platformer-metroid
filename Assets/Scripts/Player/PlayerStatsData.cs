[System.Serializable]
public struct PlayerStatsData
{
    public int Damage;
    public int Defense;
    public float CurrentHealth;
    public float MaxHealth;

    public int Coin;
    public int Potion;

    public PlayerStatsData(int damage, int defense, float currentHealth, float maxHealth, int coin, int potion)
    {
        Damage = damage;
        Defense = defense;
        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
        Coin = coin;
        Potion = potion;
    }

    public PlayerStatsData(int damage, int defense, float currentHealth, float maxHealth)
        : this(damage, defense, currentHealth, maxHealth, 0, 0) { }

}
