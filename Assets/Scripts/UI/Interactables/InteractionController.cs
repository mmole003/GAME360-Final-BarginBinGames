
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InteractionController : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRadius = 3f;

    [Header("Interaction UI")]
    public TextMeshProUGUI interactionPrompt;

    private Interactables currentInteractable;

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            ClearCurrentInteractable();
            return;
        }

        FindClosestInteractable();

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (currentInteractable != null)
                currentInteractable.Interact();
        }
    }

    private void FindClosestInteractable()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(
            transform.position, interactionRadius);

        Interactables closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider nearbyObject in nearbyObjects)
        {
            MonoBehaviour[] components =
                nearbyObject.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is not Interactables interactable)
                    continue;

                float distance = Vector3.Distance(
                    transform.position, component.transform.position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }

        currentInteractable = closestInteractable;

        if (currentInteractable != null)
        {
            interactionPrompt.text =
                "E - " + currentInteractable.GetInteractionPrompt();

            interactionPrompt.gameObject.SetActive(true);
        }
        else
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    private void ClearCurrentInteractable()
    {
        currentInteractable = null;
        interactionPrompt.gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}

