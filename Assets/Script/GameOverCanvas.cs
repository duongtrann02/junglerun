using UnityEngine;

public class GameOverCanvas : MonoBehaviour
{
    public GameObject gameOverCanvas; 

    void Start()
    {
       
        gameOverCanvas.SetActive(false);
    }

   
    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            GameOver(other.gameObject); 
        }
    }

  
    void GameOver(GameObject player)
    {
       

     
        gameOverCanvas.SetActive(true);

      
        Destroy(player);

        
    }
}
