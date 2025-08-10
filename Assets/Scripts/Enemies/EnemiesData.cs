using UnityEngine;

[CreateAssetMenu(fileName = "EnemiesData", menuName = "Game/Enemies")]
public class EnemiesData : ScriptableObject
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public float jumpPower = 5f;
    public float health;
    public float damage;
    public float defense;
    public float knockbackDamage;
    public int coinValue;
}
