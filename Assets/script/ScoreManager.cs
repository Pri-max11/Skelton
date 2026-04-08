using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public int scoreMultiplier = 1;
    public static ScoreManager instance;
    private TMP_Text scoreText;
    private int score = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; // Subscribe to scene load
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Unsubscribe
    }

    // Called automatically when a new scene is loaded
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find the ScoreText in the new scene
        scoreText = GameObject.Find("ScoreText")?.GetComponent<TMP_Text>();

        // Update the UI with the current score
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void AddPoint(int basePoints = 2)
    {
        int pointsToAdd = basePoints * scoreMultiplier;
        score += pointsToAdd;

        // Update UI dynamically in case scoreText is not yet assigned
        if (scoreText == null)
            scoreText = GameObject.Find("ScoreText")?.GetComponent<TMP_Text>();

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        Debug.Log($"Added {pointsToAdd} points. Total score: {score}");

        FindObjectOfType<BugSwarmSpawner>()?.TriggerSwarm();
    }

    public IEnumerator ScoreMultiplier(float duration, int multiplier)
    {
        scoreMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        scoreMultiplier = 1;
    }
}
