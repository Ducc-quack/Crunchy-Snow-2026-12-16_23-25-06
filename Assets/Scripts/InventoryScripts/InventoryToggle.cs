using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public KeyCode inventoryKey;
    public GameObject inventoryPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        inventoryPanel.SetActive(false);
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }
}
