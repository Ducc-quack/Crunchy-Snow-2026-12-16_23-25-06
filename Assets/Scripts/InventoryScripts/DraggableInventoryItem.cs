using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DraggableInventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ItemData itemData;
    public InventorySlot sourceSlot;
    public int fromHotbarIndex = -1;
    public HotbarManager hotbarManager;
    public InventoryManager inventoryManager;
    private Canvas rootCanvas;
    private GameObject dragGhost;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (hotbarManager == null) hotbarManager = FindAnyObjectByType<HotbarManager>();
        if (inventoryManager == null) inventoryManager = FindAnyObjectByType<InventoryManager>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemData == null) return;
        Debug.Log("OnBeginDrag");
        dragGhost = new GameObject("DragGhost");
        dragGhost.transform.SetParent(rootCanvas.transform, false);
        dragGhost.transform.SetAsLastSibling();
        
        Image ghostImage = dragGhost.AddComponent<Image>();
        ghostImage.sprite = GetComponent<Image>().sprite;
        ghostImage.raycastTarget = false;
        RectTransform rt = dragGhost.GetComponent<RectTransform>();
        rt.sizeDelta = GetComponent<RectTransform>().sizeDelta;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("OnDrag");
        if (dragGhost != null)
        {
            dragGhost.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("OnEndDrag");
        if (dragGhost != null)
        {
            Destroy(dragGhost);
        }

        if (fromHotbarIndex >= 0&& eventData.pointerEnter != null)
        {
            if (eventData.pointerEnter.GetComponentInParent<InventoryUI>() != null || eventData.pointerEnter.name == "InventoryPanel")
            {
                hotbarManager.ReturnSlotToInventory(fromHotbarIndex);
            }
        }
    }

    private void OnDestroy()
    {
        if (dragGhost != null)
        {
            Destroy(dragGhost);
        }
    }
    
}
