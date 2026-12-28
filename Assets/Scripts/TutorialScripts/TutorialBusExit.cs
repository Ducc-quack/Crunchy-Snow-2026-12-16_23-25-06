using UnityEngine;

public class TutorialBusExit : MonoBehaviour
{
    public TutorialManager tutorialManager;
    // Start is called once before the firs
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialManager.OnPlayerExitedBus();
        }
    }
}
