using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Reflection.Metadata;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] popUps;
    public KeyCode advanceTextKey = KeyCode.Space;
    public float typingSpeed = 0.03f;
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
    private int popUpIndex = -1;
    private int popUpStep = 0;
    private int lastPopUpIndex = -1;
    private bool waitingBeforeTextBox2 = false;
    private bool introStarted = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private TextMeshProUGUI currentTMP;

    void Start()
    {
        for (int i = 0; i < popUps.Length; i++)
        {
            if (popUps[i] != null) popUps[i].SetActive(false);
        }
        StartCoroutine(StartTutorialAfterDelay(4f));
    }
    private IEnumerator StartTutorialAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        popUpIndex = 0;
    }
    // Update is called once per frame
    void Update()
    {
        if (popUpIndex < 0 || waitingBeforeTextBox2) return;

        if (popUpIndex != lastPopUpIndex)
        {
            lastPopUpIndex = popUpIndex;

            for (int i = 0; i < popUps.Length; i++)
            {
                if (popUps[i] != null) popUps[i].SetActive(i == popUpIndex);
            }

            if (popUpIndex < popUps.Length && popUps[popUpIndex] != null)
            {
                TextMeshProUGUI tmp = popUps[popUpIndex].GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null && popUps[popUpIndex].name.Contains("TextBox"))
                {
                    if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                    typingCoroutine = StartCoroutine(TypeNext(tmp));
                }
            }
        }

        if (popUpIndex >= popUps.Length || popUps[popUpIndex] == null) return;

        if (popUps[popUpIndex].name.Contains("TextBox"))
        {
            HandleTextBoxInput();
            return;
        }

        if (popUpStep == 0)
        {
            if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 1)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 2)
        {
            if (isItemInHotbar(flashlightItem))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 3)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 4)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Alpha5))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 5)
        {
            if (hotbarManager.GetSelectedItem() == flashlightItem && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F)))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 6)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 7)
        {
            if (!isItemInHotbar(flashlightItem))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
        else if (popUpStep == 8)
        {
            if (Input.GetKeyDown(inventoryKey))
            {
                popUpStep++;
                popUpIndex++;
            }
        }
    }

    private void HandleTextBoxInput()
    {
        if (Input.GetKeyDown(advanceTextKey) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                if (currentTMP != null) currentTMP.maxVisibleCharacters = currentTMP.textInfo.characterCount;
                isTyping = false;
            }
            else
            {
                if (popUpIndex == 2)
                {
                    StartCoroutine(DelayBeforeNextStep(4f));
                }
                else
                {
                    popUpIndex++;
                }
            }
        }
    }
    private IEnumerator DelayBeforeNextStep(float delay)
    {
        waitingBeforeTextBox2 = true;
        if (popUps[popUpIndex] != null) popUps[popUpIndex].SetActive(false);
        yield return new WaitForSeconds(delay);
        waitingBeforeTextBox2 = false;
        popUpIndex++;
    }

    private IEnumerator TypeNext(TextMeshProUGUI tmp)
    {
        isTyping = true;
        currentTMP = tmp;
        tmp.ForceMeshUpdate();
        int totalCharacters = tmp.textInfo.characterCount;
        tmp.maxVisibleCharacters = 0;

        for (int i = 0; i <= totalCharacters; i++)
        {
            tmp.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void OnPlayerExitedBus()
    {
        if (popUpStep == 9 && !introStarted)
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
