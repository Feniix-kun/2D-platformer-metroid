using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI healPotionText;

    [Header("StatsPanel")]
    [SerializeField] private TextMeshProUGUI maxHealthStats;
    [SerializeField] private TextMeshProUGUI currentHealthStats;
    [SerializeField] private TextMeshProUGUI defenseStats;
    [SerializeField] private TextMeshProUGUI attackStats;

    [SerializeField] private PlayerStats playerStats;

    public bool isDeathPanel { get; private set; } 
    private void Start()
    {
    }
    public void SetHealth(float normalizedValue)
    {
        fillImage.fillAmount = Mathf.Clamp01(normalizedValue);
    }

    public void SetCoin(int amount)
    {
        coinText.text = amount.ToString();
    }

    public void setPotionHeal(int amount)
    {
        healPotionText.text = amount.ToString();
    }

    public void SetPlayerStats()
    {
        PlayerStatsData playerStatsData = playerStats.GetPlayersData();
        maxHealthStats.text = playerStatsData.MaxHealth.ToString();
        currentHealthStats.text = playerStatsData.CurrentHealth.ToString();
        defenseStats.text = playerStatsData.Defense.ToString();
        attackStats.text = playerStatsData.Damage.ToString();
    }

    public void SetIsDeathPanel(bool isDead)
    {
        isDeathPanel = isDead;
    }
}
