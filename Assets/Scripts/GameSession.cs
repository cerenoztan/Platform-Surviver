using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives=3;

    [SerializeField] int score=0;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;

    void Awake()
    {
        //creating the SINGLETON
        //when player dies do certain things = reduce number of lives, if there is no lives left then restart 
        //FindObjectsSortMode.None=don't worry about the sorting
        int numberGameSession=FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;

        //only one game session
        if (numberGameSession > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        
    }
    void Start()
    {
        //int to string
        // .text accepts string
        livesText.text=playerLives.ToString();
        scoreText.text=score.ToString();
    }

    public void ProcessPlayerDeath()
    {
        if (playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            ResetGameSession();
        }


    }

    void ResetGameSession()
    {
        //for the game to not remember the previous games coin and enemy arrangement we reset the persist by a public method at scene persist class
        FindFirstObjectByType<ScenePersist>().ResetScenePersist();
        //loads the level 1
        SceneManager.LoadScene(0);
        //destroying the particular game session then singleton will create a game session at awake()
        Destroy(gameObject);
    }

    void TakeLife()
    {
        playerLives--;
        int currentIndex=SceneManager.GetActiveScene().buildIndex;
        //reloading the same current scene
        SceneManager.LoadScene(currentIndex);
        //when life is reduced 
        livesText.text=playerLives.ToString();

    }

    //different coins have different values
    public void AddToScore(int value)
    {
        score+=value;
        //to display the updated score
        scoreText.text=score.ToString();

    }




}
