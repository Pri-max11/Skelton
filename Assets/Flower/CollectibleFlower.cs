using UnityEngine;

public class CollectibleFlower: MonoBehaviour
{
    private bool canCollect = false;

    void Update()
    {
        if (canCollect && Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            canCollect = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            canCollect = false;
    }

    private void Collect()
    {
        // Give points via ScoreManager
        if (ScoreManager.instance != null)
            ScoreManager.instance.AddPoint();

        // Tell GameManager a flower was collected
        if (GameManager.instance != null)
            GameManager.instance.FlowerCollected();
        else
            Debug.LogWarning("[CollectibleFlowerE] GameManager.instance is null");

        Destroy(gameObject);
    }
}
