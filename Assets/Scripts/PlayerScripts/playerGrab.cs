using UnityEngine;

public class playerGrab : MonoBehaviour
{
    public Animator animator;
    public KeyCode grabKey;
    public float grabTime;
    public float currentGrabTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        currentGrabTime -= Time.deltaTime;
        if (Input.GetKeyDown(grabKey))
        {
            currentGrabTime = grabTime;
            animator.SetBool("Grabbing", true);
        }
        if (currentGrabTime <= 0)
        {
            animator.SetBool("Grabbing", false);
        }
    }
}
