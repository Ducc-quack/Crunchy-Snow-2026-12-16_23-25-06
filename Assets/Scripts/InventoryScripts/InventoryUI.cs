using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public GameObject slotPrefab; 
    public int maxSlots;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryManager.onInventoryChanged.AddListener(RefreshUI);
        RefreshUI();
    }

    // Update is called once per frame
    public void RefreshUI()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        int count = maxSlots > 0 ? Mathf.Min(maxSlots, inventoryManager.items.Count) : inventoryManager.items.Count;    

        foreach (InventorySlot slot in inventoryManager.items)
        {
            GameObject newSlot = Instantiate(slotPrefab, transform);
            newSlot.GetComponent<InventorySlotUI>().SetSlot(slot);
        }
    }
}
