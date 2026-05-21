using UnityEngine;

public class Coin : MonoBehaviour
{
    public int scoreValue = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
          
            if (Logic.instance != null)
            {
                Logic.instance.AddScore(scoreValue);
            }

            // Destroy the coin
            Destroy(gameObject);
        }
    }
}
