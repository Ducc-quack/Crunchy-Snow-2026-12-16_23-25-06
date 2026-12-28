using UnityEngine;

public class playerController : MonoBehaviour
{
    public float lookSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float speed;
    public float gravity = -10f;
    public float lookLimit;
    private Vector3 velocity;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public Camera playerCamera;
    private float xRotation;
    private float yRotation;
    public CharacterController characterController;
    public bool Focused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Focused = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(sprintKey))
        {
            speed = sprintSpeed;
        }
        else
        {
            speed = walkSpeed;
        }

        Cursor.lockState = Focused ?  CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = Focused ? false : true;

        if (Focused != true) return;


        float mouseX = Input.GetAxisRaw("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxisRaw("Mouse Y") * lookSpeed;

        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -lookLimit, lookLimit);
        if (Focused == true)
        {
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }


        if (characterController.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ  = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * moveX + transform.forward * moveZ).normalized;
        characterController.Move(move * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
    }
}
