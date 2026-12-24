
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class HotbarManager : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Transform hotbarContainer;
    public GameObject slotPrefab;
    public TextMeshProUGUI selectedItemText;
    public int selectedIndex = 0;
    public Color normalColor = Color.navyBlue;
    public Color selectedColor = Color.darkBlue;
    public float textSlideSpeed = 15f;
    public InventorySlot[] hotbarSlots = new InventorySlot[5];

    private void Awake()
    {
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            if (inventoryManager == null) inventoryManager = FindAnyObjectByType<InventoryManager>();
            GameObject slotObj = Instantiate(slotPrefab, hotbarContainer);
            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
            if (slotUI != null)
            {
                if (slotUI.iconImage != null)
                {
                    slotUI.iconImage.enabled = false;
                    slotUI.iconImage.raycastTarget = false;
                }
                if (slotUI.quantityText != null)
                {
                    slotUI.quantityText.text = "";
                }
                if (slotUI.draggableItem != null)
                {
                    slotUI.draggableItem.fromHotbarIndex = i;
                    slotUI.draggableItem.hotbarManager = this;
                    slotUI.draggableItem.inventoryManager = inventoryManager;
                }
            }
            HotbarDropSlot dropSlot = slotObj.AddComponent<HotbarDropSlot>();
            dropSlot.hotbarManager = this;
            dropSlot.slotIndex = i;
        }
    } 

    private void Start()
    {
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

    public void HandleDropOnSlot(int targetIndex, DraggableInventoryItem draggedItem)
    {
        if (targetIndex < 0 || targetIndex >= hotbarSlots.Length) return;

        if (draggedItem.fromHotbarIndex >= 0)
        {
            int oldIndex = draggedItem.fromHotbarIndex;
            InventorySlot temp = hotbarSlots[targetIndex];
            hotbarSlots[targetIndex] = hotbarSlots[oldIndex];
            hotbarSlots[oldIndex] = temp;
        }
        else if (draggedItem.sourceSlot != null)
        {
            InventorySlot displacedSlot = hotbarSlots[targetIndex];
            hotbarSlots[targetIndex] = draggedItem.sourceSlot;
            inventoryManager.RemoveSlot(draggedItem.sourceSlot);

            if (displacedSlot != null && displacedSlot.item != null)
            {
                inventoryManager.AddSlot(displacedSlot);
            }
        }
        UpdateSelectionHighlight();
    }

    public void ReturnSlotToInventory(int hotbarIndex)
    {
        if (hotbarIndex < 0 || hotbarIndex >= hotbarSlots.Length) return;
        InventorySlot slotToReturn = hotbarSlots[hotbarIndex];
        if (slotToReturn != null && slotToReturn.item != null)
        {
            hotbarSlots[hotbarIndex] = null;
            inventoryManager.AddSlot(slotToReturn);
            UpdateSelectionHighlight();
        }
    }

    public void UpdateSelectionHighlight()
    {
        int count = Mathf.Min(hotbarContainer.childCount, hotbarSlots.Length);
        for (int i = 0; i < count; i++)
        {
            Transform slotTransform = hotbarContainer.GetChild(i);
            Image slotBg = slotTransform.GetComponent<Image>();
            if (slotBg != null)
            {
                slotBg.color = (i == selectedIndex) ? selectedColor : normalColor;
            }
            
            InventorySlotUI slotUI = slotTransform.GetComponent<InventorySlotUI>();
            InventorySlot currentSlot = hotbarSlots[i];
            bool hasItem = currentSlot != null && currentSlot.item != null;

            if (slotUI != null && slotUI.iconImage != null)
            {
                slotUI.iconImage.sprite = hasItem ? currentSlot.item.icon : null;
                slotUI.iconImage.enabled = hasItem;
                slotUI.iconImage.raycastTarget = hasItem;
            }

            if (slotUI != null && slotUI.draggableItem != null)
            {
                slotUI.quantityText.text = (hasItem && currentSlot.quantity > 1) ? currentSlot.quantity.ToString() : "";
            }

            if (slotUI != null && slotUI.draggableItem != null)
            {
                slotUI.draggableItem.itemData = hasItem ? currentSlot.item : null;
                slotUI.draggableItem.sourceSlot = currentSlot;
                slotUI.draggableItem.fromHotbarIndex = i;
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
        if (selectedIndex >= 0 && selectedIndex < hotbarSlots.Length && hotbarSlots[selectedIndex] != null)
        {
            return hotbarSlots[selectedIndex].item;
        }
        return null;    
    }
}
