using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public TMP_Text nameText;
    public TMP_Text qtyText;
    private string itemName;

    public void Setup(string name, Sprite sprite, int qty)
{
    itemName = name;  // store item name for OnClick
    if (icon != null) icon.sprite = sprite;
    if (nameText != null) nameText.text = name;
    if (qtyText != null) qtyText.text = "x" + qty;
}


    public void OnClickUse()
    {
        FindObjectOfType<InventoryUI>().UseItem(itemName);
    }
}
