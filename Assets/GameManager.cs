using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Level Progression")]
    public string[] levelOrder = new string[]
    {
"Stage-1-1", // Level 1 - Collect
        "Stage-1-2", // Level 1 - Form
        "Stage-2-1", // Level 2 - Collect
      "Stage-2-2", // Level 2 - Form
        "Stage-3-1", // Level 3 - Collect
   "Stage-3-2"  // Level 3 - Form
    };

    private int currentLevelIndex = 0;

// Store collected ingredients between scenes
    public static string[] CollectedIngredients { get; private set; }

    private void Awake()
 {
        // Singleton pattern - persist between scenes
      if (Instance == null)
    {
Instance = this;
       DontDestroyOnLoad(gameObject);
        }
        else
   {
   Destroy(gameObject);
   }
    }

    /// <summary>
    /// Call this when a collection stage is complete
  /// </summary>
    public void OnCollectionComplete(string[] collectedIngredients)
    {
        CollectedIngredients = collectedIngredients;
        LoadNextScene();
    }

    /// <summary>
    /// Call this when a forming stage is complete
    /// </summary>
    public void OnFormingComplete()
    {
      LoadNextScene();
    }

    /// <summary>
 /// Load the next scene in the level order
    /// </summary>
    public void LoadNextScene()
 {
        currentLevelIndex++;
        
 if (currentLevelIndex >= levelOrder.Length)
        {
            Debug.Log("Game Complete! All levels finished!");
       // Load main menu or credits
   // SceneManager.LoadScene("MainMenu");
            return;
        }

        string nextScene = levelOrder[currentLevelIndex];
        Debug.Log($"Loading scene: {nextScene}");
        SceneManager.LoadScene(nextScene);
    }

    /// <summary>
    /// Load a specific scene by name
    /// </summary>
    public void LoadScene(string sceneName)
    {
  // Update currentLevelIndex to match
   for (int i = 0; i < levelOrder.Length; i++)
   {
            if (levelOrder[i] == sceneName)
 {
                currentLevelIndex = i;
     break;
            }
     }
        SceneManager.LoadScene(sceneName);
  }

    /// <summary>
    /// Restart the current scene
    /// </summary>
    public void RestartCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
  /// Get the current level number (1, 2, or 3)
    /// </summary>
    public int GetCurrentLevel()
    {
        return (currentLevelIndex / 2) + 1;
    }

    /// <summary>
    /// Check if current scene is a collection stage
    /// </summary>
    public bool IsCollectionStage()
    {
        return currentLevelIndex % 2 == 0;
    }

    /// <summary>
    /// Check if current scene is a forming stage
    /// </summary>
  public bool IsFormingStage()
    {
        return currentLevelIndex % 2 == 1;
    }
}
