using UnityEngine;
using UnityEngine.UI;

public class DialoguePanel: MonoBehaviour
{
    [SerializeField] private Button addressButton;
    public string qteOverlay;
    [SerializeField] private GameObject overlayParent;
    [SerializeField] private CameraMan cameraMan;
    
    private QTEOverlay overlayC;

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
        overlayC = obj.GetComponent<QTEOverlay>();
        overlayC.gameObject.SetActive(true);
        overlayC.ShowMenu();
        overlayC.OnWin += OnWin;
    }

    private void OnWin()
    {
        overlayC.OnWin -= OnWin;
    }
}
