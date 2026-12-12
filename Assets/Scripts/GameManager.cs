using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject LivesHolder;

    public GameObject gameOverPanel;

    int lives = 3;

    int score = 0;

    bool GameOver = false;

    public TextMeshProUGUI scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void IncreaseScore()
    {
        if ( !GameOver )
        {
            score++;
            scoreText.text = score.ToString();
            //Debug.Log("Score: " + score);
        }

    }

    public void DecreaseLife()
    {
        if ( lives > 0 )
        {
            lives--;
            Debug.Log("Lives: " + lives);
            LivesHolder.transform.GetChild(lives).gameObject.SetActive(false);
        }

        if ( lives == 0 )
        {
            GameOver = true;

            Debug.Log("Game Over!");

            GameOverScreen();


        }
    }

    public void GameOverScreen()
    {
        CandySpwan.instance.StopSpawning();


        GameObject.Find("Player").GetComponent<PlayerController>().canMove = false;
        
        gameOverPanel.SetActive(true);

        Debug.Log("Game Over");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("Menu");
        Application.Quit();
        Debug.Log("Quit Game");
    }
}

