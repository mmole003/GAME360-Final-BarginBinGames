
using UnityEngine;

public class Gem : MonoBehaviour, Interactables
{
    [Header("Gem Settings")]
    public int gemValue = 1;

    [Header("Audio")]
    public AudioSource playerAudioSource;
    public AudioClip pickupSound;

    public void Interact()
    {
        if (GemManager.Instance != null)
        {
            GemManager.Instance.CollectGem(gemValue);
        }

        if (playerAudioSource != null && pickupSound != null)
        {
            playerAudioSource.PlayOneShot(pickupSound);
        }

        Destroy(gameObject);
    }

    public string GetInteractionPrompt()
    {
        return "Pick Up";
    }
}
