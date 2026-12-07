using UnityEngine;

public class Gem : MonoBehaviour, Interactables
{
    public int gemValue = 1;

    public void Interact()
    {
        if (GemManager.Instance != null)
        {
            GemManager.Instance.CollectGem(gemValue);
        }

        Destroy(gameObject);
    }

    public string GetInteractionPrompt()
    {
        return "Pick Up";
    }
}
