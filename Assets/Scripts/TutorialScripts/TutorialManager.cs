using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] popUps;
    public KeyCode inventoryKey;
    public HotbarManager hotbarManager;
    public ItemData flashlightItem;
    public Transform playerCamera;
    public MonoBehaviour playerControlScript;
    public CanvasGroup titleCanvasGroup;
    public GameObject[] objectsToHide;
    public float lookDownAngle = 45f;
    public float lookUpAngle = -10f;
    public float targetYAngle = 90f;
    public float panDownDuration = 1.5f;
    public float holdDownDuration = 0.6f;
    public float panUpDuration = 2.0f;
    public float titleFadeDuration = 1.5f;
    public float titleDisplayDuration = 3.0f;
    private int popUpIndex = 0;
    private bool introStarted = false;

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
        else if (popUpIndex == 6)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 7)
        {
            if (!isItemInHotbar(flashlightItem))
            {
                popUpIndex++;
            }
        }
        else if (popUpIndex == 8)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpIndex++;
            }
        }
    }
    public void OnPlayerExitedBus()
    {
        if (popUpIndex == 9 && !introStarted)
        {
            introStarted = true;
            popUpIndex++;
            StartCoroutine(BusExitIntroSequence());
        }
    }

    private IEnumerator BusExitIntroSequence()
    {
        if (playerControlScript != null) playerControlScript.enabled = false;
        
        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null) obj.SetActive(false);
        }

        if (playerCamera != null)
        {
            Quaternion startRot = playerCamera.rotation;
            Quaternion downRot = Quaternion.Euler(lookDownAngle, targetYAngle, 0f);
            Quaternion upRot = Quaternion.Euler(lookUpAngle, targetYAngle, 0f);

            yield return StartCoroutine(RotateCamera(startRot, downRot, panDownDuration));
            yield return new WaitForSeconds(holdDownDuration);

            Coroutine titleFade = null;
            if (titleCanvasGroup != null)
            {
                titleFade = StartCoroutine(FadeCanvasGroup(titleCanvasGroup, 0f, 1f, titleFadeDuration));
            }

            yield return StartCoroutine(RotateCamera(downRot, upRot, panUpDuration));

            if (titleFade != null)
            {
                yield return titleFade;
            }
        }

         else if (titleCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvasGroup(titleCanvasGroup, 0f, 1f, titleFadeDuration));
        }
        
        yield return new WaitForSeconds(titleDisplayDuration);
        SceneManager.LoadScene("Game");
    }

    private IEnumerator RotateCamera(Quaternion from, Quaternion to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            playerCamera.rotation = Quaternion.Slerp(from, to, t);
            yield return null;
        }
        playerCamera.rotation = to;
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup group, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        group.alpha = endAlpha;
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
