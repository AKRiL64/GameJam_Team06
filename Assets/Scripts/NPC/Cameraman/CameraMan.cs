using UnityEngine;

public class CameraMan: Interactable
{
    [SerializeField] private DialoguePanel dialoguePanel;
    [SerializeField] private GameObject visualTurnObject;
    [SerializeField] private string qteName;
    public bool isTurnedAround = false;
    public bool isBusy = false;

    public override void Interact()
    {
        base.Interact();
        if (isTurnedAround || isBusy)
            return;
        dialoguePanel.gameObject.SetActive(true);
        dialoguePanel.qteOverlay = qteName;
        dialoguePanel.AssignSelf(this);
    }

    public void Turn()
    {
        Vector3 scale = visualTurnObject.transform.localScale;
        scale.x *= -1;
        visualTurnObject.transform.localScale = scale;
        EnvironmentManager.Instance.AddCameramen();
        wasUsed = true;
    }

    public void Unturn()
    {
        Vector3 scale = visualTurnObject.transform.localScale;
        scale.x *= -1;
        visualTurnObject.transform.localScale = scale;
    }
}
