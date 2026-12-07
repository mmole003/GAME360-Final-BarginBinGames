using UnityEngine;

public class NPCInteraction : MonoBehaviour, Interactables
{
    public string interactionPrompt = "Talk";

    public void Interact()
    {
        Debug.Log("You interacted with " + gameObject.name);
    }

    public string GetInteractionPrompt()
    {
        return interactionPrompt;
    }
}
