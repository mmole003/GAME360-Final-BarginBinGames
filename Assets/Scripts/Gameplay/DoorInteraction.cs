using UnityEngine;
using UnityEngine.Events;

public class DoorInteraction : MonoBehaviour, Interactables
{
    // This script handles the interaction with a door that requires a certain number of gems to open.
    [Header("Requirements")]
    public int requiredGems = 5;

    [Header("Level Completion")]
    public UnityEvent onLevelCompleted;

    private bool levelCompleted = false;

    public void Interact()
    {
        if (levelCompleted)
            return;

        // Check the player's collected gems.
        if (GemManager.Instance == null)
        {
            Debug.LogError("DoorInteraction: GemManager is missing!");
            return;
        }

        int currentGems = GemManager.Instance.gemsCollected;

        // Check whether the player has enough gems.
        if (currentGems < requiredGems)
        {
            Debug.Log(
                "Not enough gems! You need " +
                (requiredGems - currentGems) + " more."
            );

            return;
        }

        // Complete the level.
        levelCompleted = true;

        Debug.Log("Level completed!");

        onLevelCompleted.Invoke();
    }

    public string GetInteractionPrompt()
    {
        if (levelCompleted)
            return "Level Completed!";

        if (GemManager.Instance == null)
            return "You don't have enough gems to open.";

        int currentGems = GemManager.Instance.gemsCollected;

        if (currentGems < requiredGems)
            return "You don't have enough gems to open.";

        return "Open door to complete level.";
    }
}
