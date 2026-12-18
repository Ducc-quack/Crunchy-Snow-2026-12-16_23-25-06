using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public HotbarManager hotbarManager;
    public ItemData flashlightItemData;
    public GameObject flashlightBeam;

    public KeyCode toggleKey = KeyCode.F;

    private bool isFlashlightOn = false;

    // Update is called once per frame
    void Update()
    {
        bool isHoldingFlashlight = hotbarManager.GetSelectedItem() == flashlightItemData;

        if (!isHoldingFlashlight)
        {
            if (isFlashlightOn)
            {
                isFlashlightOn = false;
                flashlightBeam.SetActive(false);
            }
            return;
        }

        if (Input.GetKeyDown(toggleKey) || Input.GetMouseButtonDown(0))
        {
            isFlashlightOn = !isFlashlightOn;
            flashlightBeam.SetActive(isFlashlightOn);
        }
    }
}
