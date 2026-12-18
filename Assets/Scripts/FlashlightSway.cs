using UnityEngine;

public class FlashlightSway : MonoBehaviour
{
    public Transform cameraTransform;
    public Vector3 handOffset = new Vector3(0.15f, -0.2f, 0.2f);
    public float positionSmoothSpeed = 25f;
    public float rotationLagSpeed = 10f;
    public float bobAmount = 0.5f;
    public float bobSpeed = 6f;
    private float bobTimer = 0f;
    // Update is called once per frame
    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 targetPos = cameraTransform.TransformPoint(handOffset);
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * positionSmoothSpeed);
        bobTimer += Time.deltaTime * bobSpeed;
        float swayX = Mathf.Sin(bobTimer) * bobAmount;
        float swayY = Mathf.Cos(bobTimer * 0.5f) * bobAmount;
        Quaternion swayRotation = Quaternion.Euler(swayX, swayY, 0f);
        Quaternion targetRotation = cameraTransform.rotation * swayRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationLagSpeed);
    }
}
