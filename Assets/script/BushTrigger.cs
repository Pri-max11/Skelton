using UnityEngine;
using System.Collections;

public class BushTrigger : MonoBehaviour
{
    public GameObject bossPrefab;      // Assign boss bug prefab in Inspector
    public Transform spawnPoint;       // Where boss should appear
    public int touchesNeeded = 3;      // How many times player must touch
    public float cooldownTime = 20f;   // Cooldown in seconds

    private int touchCount = 0;
    private bool onCooldown = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (onCooldown) return;

        if (other.CompareTag("Player"))
        {
            touchCount++;

            if (touchCount >= touchesNeeded)
            {
                SpawnBoss();
                StartCoroutine(Cooldown());
            }
        }
    }

    void SpawnBoss()
    {
        Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);
        touchCount = 0;  // reset touch count
    }

    IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCooldown = false;
    }
}
