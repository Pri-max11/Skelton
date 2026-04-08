using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class ItemData
{
    public string itemName;
    public Sprite icon;
    public string description;
}

public class InventoryUI : MonoBehaviour
{
    public Transform inventoryPanel;   // Panel (Vertical Layout Group)
    public GameObject slotPrefab;      // InventorySlot prefab
    public List<ItemData> itemDatabase; // All items in the game

    // Local inventory storage
    Dictionary<string, int> items = new Dictionary<string, int>();

    // Add item into inventory
    public void AddItem(string itemName, int amount = 1)
    {
        if (items.ContainsKey(itemName))
            items[itemName] += amount;
        else
            items[itemName] = amount;

        UpdateInventoryUI();
    }

    public void UpdateInventoryUI()
    {
        // Clear old slots
        foreach (Transform child in inventoryPanel)
            Destroy(child.gameObject);

        // Add slots for each item
        foreach (var entry in items)
        {
            if (entry.Value <= 0) continue;

            GameObject slot = Instantiate(slotPrefab, inventoryPanel);

            ItemData data = itemDatabase.Find(x => x.itemName == entry.Key);

            InventorySlot slotScript = slot.GetComponent<InventorySlot>();
            if (data != null)
            {
                slotScript.Setup(entry.Key, data.icon, entry.Value);  // (string, Sprite, int)
            }
            else
            {
                slotScript.Setup(entry.Key, null, entry.Value);       // fallback without icon
            }
        }
    }

    public void UseItem(string itemName)
    {
        if (!items.ContainsKey(itemName) || items[itemName] <= 0)
            return;

        // Decrease item count
        items[itemName]--;

        // Trigger effect
        switch (itemName)
        {
            case "HealthPotion":
                FindObjectOfType<PlayerHealth>().Heal(20);
                break;

            case "Size2x":
                StartCoroutine(FindObjectOfType<playerMovement>().SizePowerUp(30f));
                break;

            case "Score2x":
                StartCoroutine(FindObjectOfType<ScoreManager>().ScoreMultiplier(30f, 2));
                break;

            case "Shovel":
                GraveInteraction grave = FindObjectOfType<GraveInteraction>();
                if (grave != null)
                    grave.StartDigging();
                break;
        }

        UpdateInventoryUI();
    }
}
