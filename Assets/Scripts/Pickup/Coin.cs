using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField]private int value;
    
    public void SetValue(int value)
    {
        this.value = value;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerStats>()?.AddCoins(value);
            Destroy(gameObject);
        }
    }
}
