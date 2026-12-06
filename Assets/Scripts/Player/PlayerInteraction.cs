using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRadius = 1.5f;

    private Interactable talkingNpc;
    private Collider talkingCollider;

    private void Update()
    {
        if (EnvironmentManager.Instance.gameState != GameState.Gameplay)
        {
            HideCurrentTooltip();
            return;
        }

        FindClosestInteractable();
    }

    private void FindClosestInteractable()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, interactionRadius);
        Interactable closestNpc = null;
        Collider closestCollider = null;
        float closestDistance = float.MaxValue;
        foreach (Collider nearbyCollider in nearbyColliders)
        {
            Interactable nearbyNpc = nearbyCollider.GetComponentInParent<Interactable>();
            if (nearbyNpc == null)
                continue;
            Vector3 closestPoint = nearbyCollider.ClosestPoint(transform.position);
            float distance = Vector3.Distance(transform.position, closestPoint);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNpc = nearbyNpc;
                closestCollider = nearbyCollider;
            }
        }
        if (closestNpc == talkingNpc)
            return;
        HideCurrentTooltip();
        talkingNpc = closestNpc;
        talkingCollider = closestCollider;
        if (talkingNpc != null)
            talkingNpc.ShowToolTip();
    }

    private void HideCurrentTooltip()
    {
        if (talkingNpc != null)
            talkingNpc.HideToolTip();
        talkingNpc = null;
        talkingCollider = null;
    }

    public void InteractWithNearbyObject()
    {
        if (talkingNpc != null)
            talkingNpc.Interact();
    }
}