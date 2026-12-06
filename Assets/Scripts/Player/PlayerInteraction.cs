using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private float interactionRadius = 1.5f;
    private Interactable talkingNpc;
    private Collider talkingCollider;
    public void InteractWithNearbyObject()
    { 
       Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, interactionRadius);
       foreach (Collider nearbyCollider in nearbyColliders)
       {
           Interactable nearbyNpc = nearbyCollider.GetComponentInParent<Interactable>();
           if (nearbyNpc != null) { 
               talkingNpc = nearbyNpc;
               talkingCollider = nearbyCollider;
               nearbyNpc.Interact();
               return;
           } }
    }

    private void Update()
    {
        if (EnvironmentManager.Instance.gameState != GameState.Gameplay)
            return;
        if (talkingNpc == null || talkingCollider == null)
        {
            return;
        }
        Vector3 closestPoint = talkingCollider.ClosestPoint(transform.position);
        float distance = Vector3.Distance(transform.position, closestPoint);
        if (distance > interactionRadius)
        {
            talkingNpc = null;
            talkingCollider = null;
        }
    }
}
