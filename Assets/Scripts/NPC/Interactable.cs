using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private GameObject exclamationMark;
    [SerializeField] private GameObject spaceTooltip;
    
    public bool wasUsed = false;
    
    public virtual void Interact()
    {
        //Debug.Log("Talk to" + gameObject.name);  // later remove
        
    }

    public void ShowToolTip()
    {
        if (wasUsed)
            return;
        spaceTooltip.SetActive(true);
        exclamationMark.SetActive(false);
    }
    
    public void HideToolTip()
    {
        spaceTooltip.SetActive(false);
        if (wasUsed)
            return;
        exclamationMark.SetActive(true);
    }
}

