
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class HotbarManager : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Transform hotbarContainer;
    public TextMeshProUGUI selectedItemText;
    public int selectedIndex = 0;
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;
    public float textSlideSpeed = 15f;

    private void Start()
    {
        inventoryManager.onInventoryChanged.AddListener(UpdateSelectionHighlight);
        UpdateSelectionHighlight();
    }
    // Update is called once per frame
    private void Update()
    {
        for (int i = 0; i < 5; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                selectedIndex = i;
                UpdateSelectionHighlight();
            }
        }
    }

    private void LateUpdate()
    {
        if (hotbarContainer == null || selectedItemText == null) return;

        if (selectedIndex < hotbarContainer.childCount)
        {
            Transform selectedSlot = hotbarContainer.GetChild(selectedIndex);
            Vector3 targetPos  = selectedItemText.rectTransform.position;
            targetPos.x = selectedSlot.position.x;

            selectedItemText.rectTransform.position = Vector3.Lerp(selectedItemText.rectTransform.position, targetPos, Time.deltaTime * textSlideSpeed);
        }
    }

    public void UpdateSelectionHighlight()
    {
        for (int i = 0; i < hotbarContainer.childCount; i++)
        {
            Image slotBg = hotbarContainer.GetChild(i).GetComponent<Image>();
            if (slotBg != null)
            {
                slotBg.color = (i == selectedIndex) ? selectedColor : normalColor;
            }
        }

        ItemData currentItem = GetSelectedItem();
        selectedItemText.text = currentItem != null ? currentItem.ItemName : "";

        if (selectedIndex < hotbarContainer.childCount)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(hotbarContainer.GetComponent<RectTransform>());

            Transform selectedSlot = hotbarContainer.GetChild(selectedIndex);
            Vector3 textPos = selectedItemText.rectTransform.position;
            textPos.x = selectedSlot.position.x;
            selectedItemText.rectTransform.position = textPos;
        }
    }

    public ItemData GetSelectedItem()
    {
        if (selectedIndex < inventoryManager.items.Count)
        {
            return inventoryManager.items[selectedIndex].item;
        }
        return null;    
    }
}
