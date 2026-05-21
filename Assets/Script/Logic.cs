using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class Logic : MonoBehaviour
{
    public static Logic instance;
    public Text scoreText; 
    public GameObject pauseCanvas; 
    private int score = 0; 
    private bool isPaused = false; 
    public AudioSource audioSource;
    public AudioClip scoreSound; 

    private void Awake()
    {
      
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
     
        UpdateScoreText();

       
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
        else
        {
            Debug.LogError("PauseCanvas is not assigned!");
        }
    }

    private void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();

        
        if (audioSource != null && scoreSound != null)
        {
            audioSource.PlayOneShot(scoreSound);
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString(); 
        }
    }

    public void PauseGame()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(true); 
        }
        Time.timeScale = 0f; 
    }

    public void ResumeGame()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
        Time.timeScale = 1f; 
        isPaused = false;
    }

    public void ReloadScene()
    {
        
        if (audioSource != null && scoreSound != null)
        {
            audioSource.PlayOneShot(scoreSound);
        }

      
        Scene currentScene = SceneManager.GetActiveScene();
      
        SceneManager.LoadScene(currentScene.name);
        Time.timeScale = 1f; 
    }
    public void LoadGameScene()
    {

        SceneManager.LoadScene("Menu");
    }
}
