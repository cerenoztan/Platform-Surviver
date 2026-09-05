using UnityEngine;

public class ScenePersist : MonoBehaviour
{
    //gained score from the coins persist when player dies
   //when player kills the enemy and dies the scene persists so enemy is still dead
    void Awake()
    {
        //SINGLETON
        int numberScenePersist=FindObjectsByType<ScenePersist>(FindObjectsSortMode.None).Length;
        // we want only one Scene Persist
        if (numberScenePersist > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        
    }

    public void ResetScenePersist()
    {
        Destroy(gameObject);
    }
}
