using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialoguePanel: MonoBehaviour
{
    [SerializeField] private Button addressButton;
    public string qteOverlay;
    [SerializeField] private GameObject overlayParent;
    [SerializeField] CameraRotation camRot;
    private CameraMan cameraMan;
    private InputSystem_Actions inputActions;
    bool shouldBePressed = false;
    
    private QTEOverlay overlayC;

    public void AssignSelf(CameraMan cameraMan)
    {
        this.cameraMan = cameraMan; 
        cameraMan.isBusy = true;
        inputActions = new InputSystem_Actions();
        inputActions.Enable();
        inputActions.QTE.Enable();
        shouldBePressed = true;
        Debug.Log("Assigned Self");
    }

    public void Update()
    {
        if (shouldBePressed)
        {
            if (inputActions.QTE.Confirm.WasPressedThisFrame())
            {
                EnvironmentManager.Instance.EndMusic();
                SceneManager.LoadScene("QteTest");
                
                Debug.Log("QTE Pressed");
                AddressButtonAction();
                shouldBePressed = false;
            }
        }
    }
    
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
        QTEOverlayVariantSupplier.Instance.GetOverlayByName(qteOverlay).gameObject.SetActive(true);
        overlayC = QTEOverlayVariantSupplier.Instance.GetOverlayByName(qteOverlay).GetComponentInChildren<QTEOverlay>();
        Debug.Log("QTE Overlay: " + overlayC);
        overlayC.gameObject.SetActive(true);
        overlayC.ShowMenu();
        overlayC.OnWin += OnWin;
        overlayC.OnLose += OnLose;
        camRot.Rotate90();
        this.gameObject.SetActive(false);
    }

    private void OnWin()
    {
        overlayC.OnWin -= OnWin;
        cameraMan.isBusy = false;
        camRot.RotateBack();
        
    }
    private void OnLose()
    {
        overlayC.OnLose -= OnLose;
        cameraMan.isBusy = false;
        camRot.RotateBack();
    }
}
