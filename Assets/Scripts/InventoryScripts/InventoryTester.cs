using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public ItemData testItem;
    public KeyCode testKey = KeyCode.T;

    private void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            GiveTestItem();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GiveTestItem()
    {
        if (inventoryManager != null && testItem != null)
        {
            inventoryManager.AddItem(testItem, 1);
            Debug.Log("Added: " + testItem.ItemName);
        }
    }
}
