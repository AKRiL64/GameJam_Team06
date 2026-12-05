using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class QTEInputListener: MonoBehaviour
{
    private InputSystem_Actions input;

    public static QTEInputListener Instance;
    
    public event Action QteConfirm;
    
    private void Awake()
    {
        input = new InputSystem_Actions();
        input.QTE.Enable();

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (input.QTE.Confirm.WasPressedThisFrame())
        {
            QteConfirm?.Invoke();
        }
    }
}
