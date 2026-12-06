using UnityEngine;
using UnityEngine.UI;

public class DialoguePanel: MonoBehaviour
{
    [SerializeField] private Button addressButton;
    public string qteOverlay;
    [SerializeField] private GameObject overlayParent;
    [SerializeField] private CameraMan cameraMan;

    private void OnEnable()
    {
        addressButton.onClick.AddListener(AddressButtonAction);
    }

    private void OnDisable()
    {
        addressButton.onClick.RemoveAllListeners();
    }

    private void AddressButtonAction()
    {
        GameObject obj = Instantiate(
            QTEOverlayVariantSupplier.Instance.GetOverlayByName(qteOverlay),
            overlayParent.transform
        );
        QTEOverlay overlay = obj.GetComponent<QTEOverlay>();
        overlay.gameObject.SetActive(true);
        overlay.ShowMenu();
    }
}
