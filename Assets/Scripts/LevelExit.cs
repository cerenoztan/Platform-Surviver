using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelDelay=1f;
    void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(LoadNextLevel());

    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(levelDelay);
        //current scene index
        int currentIndex=SceneManager.GetActiveScene().buildIndex;
        int nextIndex=currentIndex+1;
        //SceneManager.sceneCountInBuildSettings=the total number of levels
        if(nextIndex==SceneManager.sceneCountInBuildSettings)
        {
            //returning to index 0 that is level 1 (index level index+1 )
            nextIndex=0;
        }
        // when player goes to the next level the coin and enemy arrangement reset
        FindFirstObjectByType<ScenePersist>().ResetScenePersist();
        //loading the next scene 
        SceneManager.LoadScene(nextIndex);
    }
}
