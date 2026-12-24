using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI quantityText;
    public DraggableInventoryItem draggableItem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetSlot(InventorySlot slot)
    {
        iconImage.sprite = slot.item.icon;
        iconImage.enabled = true;
        quantityText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";

        if (draggableItem != null)
        {
            draggableItem.itemData = slot.item;
            draggableItem.sourceSlot = slot;
            draggableItem.fromHotbarIndex = -1;
        }
    }
}
