using UnityEngine;
using UnityEngine.EventSystems;

public class HotbarDropSlot : MonoBehaviour, IDropHandler
{
    public HotbarManager hotbarManager;
    public int slotIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrop(PointerEventData eventData)
    {
        DraggableInventoryItem draggedItem = eventData.pointerDrag?.GetComponent<DraggableInventoryItem>();

        if (draggedItem != null && draggedItem.itemData != null)
        {
            hotbarManager.HandleDropOnSlot(slotIndex, draggedItem);
        }
    }
}
