using UnityEngine;

public class FlowerManager : MonoBehaviour
{
    private int totalFlowers;
    private int collected = 0;

    public GameObject grave;  // assign your grave object in Inspector

    void Start()
    {
        // Count all flowers in the scene at start
        totalFlowers = GameObject.FindGameObjectsWithTag("Flower").Length;
        Debug.Log("Total flowers in scene: " + totalFlowers);

        // Make sure grave is hidden at start
        if (grave != null)
        {
            grave.SetActive(false);
            Debug.Log("Grave disabled at start.");
        }
        else
        {
            Debug.LogWarning("Grave is not assigned in Inspector!");
        }
    }

    public void CollectFlower()
    {
        collected++;
        Debug.Log("Collected: " + collected + " / " + totalFlowers);

        if (collected >= totalFlowers)
        {
            ShowGrave();
        }
    }

    void ShowGrave()
    {
        if (grave != null)
        {
            grave.SetActive(true);
            Debug.Log("All flowers collected → Grave enabled!");
        }
    }
}
