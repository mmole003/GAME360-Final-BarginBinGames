
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionController : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRadius = 3f;

    private Interactable currentInteractable;
    private MonoBehaviour currentInteractableObject;

    private void Update()
    {
        // Prevent interaction while paused or during game over.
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
            {
                currentInteractable.Interact();
            }
        }
    }

    private void FindClosestInteractable()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(
            transform.position,
            interactionRadius
        );

        Interactable closestInteractable = null;
        MonoBehaviour closestObject = null;

        float closestDistance = Mathf.Infinity;

        foreach (Collider nearbyObject in nearbyObjects)
        {
            // Look for an interactable component on the object or its parents.
            MonoBehaviour[] components =
                nearbyObject.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is not Interactable interactable)
                    continue;

                float distance = Vector3.Distance(
                    transform.position,
                    component.transform.position
                );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                    closestObject = component;
                }
            }
        }

        if (closestInteractable != currentInteractable)
        {
            currentInteractable = closestInteractable;
            currentInteractableObject = closestObject;

            if (currentInteractable != null)
            {
                Debug.Log(
                    "Press E to " +
                    currentInteractable.GetInteractionPrompt()
                );
            }
        }
    }

    private void ClearCurrentInteractable()
    {
        currentInteractable = null;
        currentInteractableObject = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
