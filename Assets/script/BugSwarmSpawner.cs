using UnityEngine;
using System.Collections;

public class BugSwarmSpawner : MonoBehaviour
{
    public GameObject bugPrefab;
    public float minDistance = 3f;
    public float maxDistance = 7f;
    public int swarmCount = 10;
    public float cooldown = 20f;

    private bool onCooldown = false;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void TriggerSwarm()
    {
        if (onCooldown) return;
        StartCoroutine(SpawnSwarm());
    }

    IEnumerator SpawnSwarm()
    {
        onCooldown = true;

        // 1. Spawn from random grave(s)
        GameObject[] graves = GameObject.FindGameObjectsWithTag("Grave");
        if (graves.Length > 0)
        {
            GameObject grave = graves[Random.Range(0, graves.Length)];
            for (int i = 0; i < 3; i++) // 3 bugs from grave
            {
                Instantiate(bugPrefab, grave.transform.position, Quaternion.identity);
                yield return new WaitForSeconds(0.2f); // small delay for effect
            }
        }

        // 2. Spawn rest around player
        for (int i = 3; i < swarmCount; i++)
        {
            Vector2 spawnPos = (Vector2)player.position + 
                               (Random.insideUnitCircle.normalized * Random.Range(minDistance, maxDistance));

            Instantiate(bugPrefab, spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(0.1f); // staggered spawn
        }

        // 3. Start cooldown
        yield return new WaitForSeconds(cooldown);
        onCooldown = false;
    }
}
