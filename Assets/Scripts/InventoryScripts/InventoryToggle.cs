using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public KeyCode inventoryKey;
    public GameObject inventoryPanel;
    public playerController player;
    public bool inventoryOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        inventoryPanel.SetActive(false);
        inventoryOpen = false;
        player.Focused = true;
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            inventoryOpen = !inventoryOpen;
            player.Focused = !inventoryOpen;
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }
}
