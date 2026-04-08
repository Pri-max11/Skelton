using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public string itemName;
    public int amount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InventoryUI inv = FindObjectOfType<InventoryUI>();
            if (inv != null)
                inv.AddItem(itemName, amount);

            Destroy(gameObject); // remove collectible
        }
    }
}
