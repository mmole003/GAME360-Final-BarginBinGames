
using UnityEngine;

public class PickupInteraction : MonoBehaviour, Interactables
{
    public string itemName = "Item";

    public void Interact()
    {
        Debug.Log("Picked up: " + itemName);

        Destroy(gameObject);
    }

    public string GetInteractionPrompt()
    {
        return "Pick Up";
    }
}
