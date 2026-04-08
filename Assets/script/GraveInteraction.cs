using UnityEngine;
using System.Collections;

public class GraveInteraction : MonoBehaviour
{
    public GameObject shovelPrefab;
    public GameObject holePrefab;
    private bool dug = false;

    public void StartDigging()
    {
        if (!dug) 
            StartCoroutine(DiggingSequence());
    }

    IEnumerator DiggingSequence()
    {
        dug = true;

        // Spawn shovel animation at grave position
        GameObject shovel = Instantiate(shovelPrefab, transform.position, Quaternion.identity);

        // Wait for animation duration (5 sec)
        yield return new WaitForSeconds(5f);

        Destroy(shovel);

        // Replace grave with hole
        Instantiate(holePrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);

        // End level
        
    }
}
