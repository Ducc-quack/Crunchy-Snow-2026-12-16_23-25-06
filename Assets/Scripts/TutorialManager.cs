using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] popUps;
    public KeyCode inventoryKey;
    public HotbarManager hotbarManager;
    public ItemData flashlightItem;
    private int popUpIndex = 0;

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < popUps.Length; i++)
        {
            popUps[i].SetActive(i == popUpIndex);
        }

        if (popUpIndex == 0)
        {
            if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 1)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 2)
        {
            if (isItemInHotbar(flashlightItem))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 3)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 4)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Alpha5))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 5)
        {
            if (hotbarManager.GetSelectedItem() == flashlightItem && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F)))
            {
                popUpIndex++;
            }
        }
    }
    public void OnPlayerExitedBus()
    {
        if (popUpIndex == 6)
        {
            popUpIndex++;
        }
    }

    private bool isItemInHotbar(ItemData targetItem)
    {
        if (hotbarManager == null || targetItem == null) return false;

        foreach (InventorySlot slot in hotbarManager.hotbarSlots)
        {
            if (slot != null && slot.item == targetItem)
            {
                return true;
            }
        }
        return false;
    }
}
