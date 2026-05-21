using UnityEngine;
using UnityEngine.SceneManagement; 
public class MenuLogic : MonoBehaviour
{
    public AudioSource audioSource;
   

    
    void Start()
    {
       
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    
    public void LoadGameScene()
    {
       
        SceneManager.LoadScene("Game"); 
    }

    
    public void Quit()
    {
        Application.Quit();
    }
}
