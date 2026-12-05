using UnityEngine.InputSystem;

public class QTEInputListener
{
    private InputSystem_Actions input;

    private void Awake()
    {
        input = new InputSystem_Actions();
        input.QTE.Enable();
    }
}
