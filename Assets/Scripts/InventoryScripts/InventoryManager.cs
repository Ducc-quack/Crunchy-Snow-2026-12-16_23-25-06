using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int quantity;
}

public class InventoryManager : MonoBehaviour
{
    public List<ItemData> startingItems = new List<ItemData>();
    public List<InventorySlot> items = new List<InventorySlot>();
    public UnityEvent onInventoryChanged;

    private void Start()
    {
        foreach (ItemData item in startingItems)
        {
            if (item != null)
            {
                AddItem(item, 1);
            }
        }
    }
    public void AddItem(ItemData itemToAdd, int amount = 1)
    {
        if (itemToAdd.isStackable)
        {
            InventorySlot existingSlot = items.Find(slot => slot.item == itemToAdd);
            if (existingSlot != null)
            {
                existingSlot.quantity += amount;
                onInventoryChanged.Invoke();
                return;
            }
        }

        items.Add(new InventorySlot { item = itemToAdd, quantity = amount });
        onInventoryChanged.Invoke();
    }
    public void RemoveSlot(InventorySlot slotToRemove)
    {
        if (items.Remove(slotToRemove))
        {
            onInventoryChanged.Invoke();
        }
    }

    public void AddSlot(InventorySlot slotToAdd)
    {
        if (slotToAdd == null || slotToAdd.item == null) return;
        if (slotToAdd.item.isStackable)
        {
            InventorySlot existingSlot = items.Find(s => s.item == slotToAdd.item);
            if (existingSlot != null)
            {
                existingSlot.quantity += slotToAdd.quantity;
                onInventoryChanged.Invoke();
                return;
            }
        }

        items.Add(slotToAdd);
        onInventoryChanged.Invoke();
    }
}
