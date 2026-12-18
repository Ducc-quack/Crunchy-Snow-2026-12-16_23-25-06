using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI quantityText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetSlot(InventorySlot slot)
    {
        iconImage.sprite = slot.item.icon;
        iconImage.enabled = true;
        quantityText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";
    }
}
