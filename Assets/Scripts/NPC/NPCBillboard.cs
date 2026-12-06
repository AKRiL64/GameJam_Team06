using UnityEngine;

public class NPCBillboard : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private void LateUpdate()
    {
        if (_camera == null)
            return;

        transform.forward = _camera.transform.forward;
    }
}
