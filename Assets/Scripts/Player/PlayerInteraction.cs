using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private float interactionRadius = 1.5f;
    public void InteractWithNearbyObject()
    { 
       Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, interactionRadius);
       foreach (Collider nearbyCollider in nearbyColliders)
       {
           Interactable nearbyNpc = nearbyCollider.GetComponentInParent<Interactable>();
           if (nearbyNpc != null) { 
               nearbyNpc.Interact();
               return;
           } }
    }
}
