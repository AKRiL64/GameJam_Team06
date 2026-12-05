using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject dialoguePanel;
    public void Interact()
    {
        //Debug.Log("Talk to" + gameObject.name);  // later remove
        dialoguePanel.SetActive(true);
    }
}

