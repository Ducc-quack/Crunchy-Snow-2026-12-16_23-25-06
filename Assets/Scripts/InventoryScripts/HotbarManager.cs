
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
    public float textSlideSpeed = 15f;
    public Sprite normalSlotSprite;
    public RectTransform selectionFrame;
    public float slideSpeed = 15f;
    public InventorySlot[] hotbarSlots = new InventorySlot[5];

    private void Awake()
    {
        hotbarSlots = new InventorySlot[5];
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            if (inventoryManager == null) inventoryManager = FindAnyObjectByType<InventoryManager>();
            GameObject slotObj = Instantiate(slotPrefab, hotbarContainer);

            Image slotBg = slotObj.GetComponent<Image>();
            if (slotBg != null && normalSlotSprite != null)
            {
                slotBg.sprite = normalSlotSprite;
                slotBg.color = Color.white;
            }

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
        SnapSelectorToSelectedSlot();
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
        if (hotbarContainer == null || selectedIndex < 0 || selectedIndex >= hotbarContainer.childCount) return;

        Transform selectedSlot = hotbarContainer.GetChild(selectedIndex);

        if (selectedItemText != null)
        {
            Vector3 targetPos  = selectedItemText.rectTransform.position;
            targetPos.x = selectedSlot.position.x;

            selectedItemText.rectTransform.position = Vector3.Lerp(selectedItemText.rectTransform.position, targetPos, Time.deltaTime * textSlideSpeed);
        }

        if (selectionFrame != null)
        {
            if (selectionFrame.parent != selectedSlot)
            {
                selectionFrame.SetParent(selectedSlot, true);
                selectionFrame.SetSiblingIndex(0);
            }
            selectionFrame.position = Vector2.Lerp(selectionFrame.position, selectedSlot.position, Time.deltaTime * slideSpeed);
        }
    }

    public void SnapSelectorToSelectedSlot()
    {
        if (hotbarContainer == null || selectedIndex >= hotbarContainer.childCount) return;

        LayoutRebuilder.ForceRebuildLayoutImmediate(hotbarContainer.GetComponent<RectTransform>());
        Transform selectedSlot = hotbarContainer.GetChild(selectedIndex);

        if (selectedItemText != null)
        {
            Vector3 textPos = selectedItemText.rectTransform.position;
            textPos.x = selectedSlot.position.x;
            selectedItemText.rectTransform.position = textPos;
        }

        if (selectionFrame != null)
        {
            selectionFrame.position = selectedSlot.position;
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
            InventorySlotUI slotUI = slotTransform.GetComponent<InventorySlotUI>();
            InventorySlot currentSlot = hotbarSlots[i];
            bool hasItem = currentSlot != null && currentSlot.item != null;

            if (slotUI != null && slotUI.iconImage != null)
            {
                slotUI.iconImage.sprite = hasItem ? currentSlot.item.icon : null;
                slotUI.iconImage.enabled = hasItem;
                slotUI.iconImage.raycastTarget = hasItem;
            }

            if (slotUI != null && slotUI.quantityText != null)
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
