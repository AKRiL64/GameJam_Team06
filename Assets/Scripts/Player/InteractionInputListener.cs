
using UnityEngine;

public class InteractionInputListener : MonoBehaviour

{
    private InputSystem_Actions input;
    private PlayerInteraction playerInteraction;
    public GameObject qteOverlay;
    void Awake()
    {
        playerInteraction = GetComponent<PlayerInteraction>();
        input = new InputSystem_Actions();
        input.Player.Interact.Enable();
    }

    private void Update()
    {
        if(qteOverlay !=null && qteOverlay.activeInHierarchy) {
            return;
        }
        if (input.Player.Interact.WasPressedThisFrame())
        {
            playerInteraction.InteractWithNearbyObject();
        }
    }
}