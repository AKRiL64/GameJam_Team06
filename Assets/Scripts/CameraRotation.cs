using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    private Quaternion originalRotation;

    private void Awake()
    {
        originalRotation = transform.rotation;
    }

    public void Rotate180()
    {
        transform.rotation = originalRotation * Quaternion.Euler(0f, 0f, 180f);
    }

    public void RotateBack()
    {
        transform.rotation = originalRotation;
    }
}