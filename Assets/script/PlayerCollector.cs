using UnityEngine;
using System.Collections;  // 👈 Needed for IEnumerator and Coroutines

public class PlayerCollector : MonoBehaviour
{
    private GameObject flowerNearby;

    void Update()
    {
        if (flowerNearby != null && Input.GetKeyDown(KeyCode.E))
        {
            // Add score
            ScoreManager.instance.AddPoint();

            // Check if this flower has a bug child
            Transform bug = flowerNearby.transform.Find("Bug");
            if (bug != null)
            {
                bug.SetParent(null);              // first detach from flower
                bug.gameObject.SetActive(true);   // then activate bug
            }

            // Now destroy only the flower
            Destroy(flowerNearby);
            flowerNearby = null;
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Flower"))
        {
            flowerNearby = other.gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Flower") && flowerNearby == other.gameObject)
        {
            flowerNearby = null;
        }
    }
    

}
