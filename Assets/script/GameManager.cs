using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private int remainingFlowers = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CountFlowersInScene();
    }

    private void CountFlowersInScene()
    {
        // Count active GameObjects tagged "Flower"
        remainingFlowers = GameObject.FindGameObjectsWithTag("Flower").Length;
        Debug.Log($"[GameManager] Flowers in scene: {remainingFlowers}");
    }

    // Call this whenever a flower is collected
    public void FlowerCollected()
    {
        remainingFlowers = Mathf.Max(0, remainingFlowers - 1);
        Debug.Log($"[GameManager] Flower collected. Remaining: {remainingFlowers}");

        if (remainingFlowers <= 0)
        {
            LoadNextLevel();
        }
    }

    public void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("[GameManager] Loading next level: " + nextIndex);
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.Log("[GameManager] No more levels in Build Settings.");
        }
    }
}
