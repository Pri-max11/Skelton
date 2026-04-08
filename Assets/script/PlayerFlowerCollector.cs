using UnityEngine;

public class PlayerFlowerCollector : MonoBehaviour
{
    private Collider2D flowerInRange;
    private ScoreManager scoreManager;

    void Update()
    {
        if (flowerInRange != null && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("flower found");
            FindObjectOfType<FlowerManager>().CollectFlower();
            // Add score when flower collected
            if (ScoreManager.instance != null){
                ScoreManager.instance.AddPoint(2);} // or whatever value you want

            // Remove flower
            Destroy(flowerInRange.gameObject);
            flowerInRange = null;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Flower"))
        {
            flowerInRange = col;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Flower") && flowerInRange == col)
        {
            flowerInRange = null;
        }
    }
}
