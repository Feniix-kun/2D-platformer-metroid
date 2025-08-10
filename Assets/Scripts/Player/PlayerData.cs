using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player", menuName = "Game/Player")]
public class PlayerData : ScriptableObject
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public float jumpPower = 5f;
    public float maxHealth;
    public int damage;
    public int defense;
    public int coinAmount;
    public int healPotionAmount;
}

