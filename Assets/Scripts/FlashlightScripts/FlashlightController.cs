using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public GameObject flashlight;
    public HotbarManager hotbarManager;
    public ItemData flashlightItemData;
    public GameObject flashlightBeam;
    public Animator animator;
    public KeyCode toggleKey = KeyCode.F;
    private bool isFlashlightOn = false;
    public playerController playerController;

    void Start()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (flashlightBeam != null) flashlightBeam.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        bool isHoldingFlashlight = hotbarManager.GetSelectedItem() == flashlightItemData;

        if (animator != null) animator.SetBool("UsingFlashlight", isHoldingFlashlight);
        flashlight.SetActive(isHoldingFlashlight);

        if (!isHoldingFlashlight)
        {
            if (isFlashlightOn)
            {
                isFlashlightOn = false;
                animator.SetBool("UsingFlashlight", false);
                flashlightBeam.SetActive(false);
            }
            return;
        }

        if (Input.GetKeyDown(toggleKey) && playerController.Focused || Input.GetMouseButtonDown(0) && playerController.Focused)
        {
            isFlashlightOn = !isFlashlightOn;
            animator.SetBool("UsingFlashlight", true);
            flashlightBeam.SetActive(isFlashlightOn);
        }
    }
}
