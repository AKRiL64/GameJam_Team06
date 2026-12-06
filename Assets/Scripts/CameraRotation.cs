using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    private Quaternion originalRotation;
    private Vector3 originalPosition;

    private void Awake()
    {
        originalRotation = transform.rotation;
        originalPosition = transform.position;
    }

    public void Rotate90()
    {
        transform.rotation = originalRotation * Quaternion.Euler(0f, 90f, 0f);
        transform.position = originalPosition + Vector3.forward * 100f;
    }

    public void RotateBack()
    {
        transform.rotation = originalRotation;
        transform.position = originalPosition;
    }
}