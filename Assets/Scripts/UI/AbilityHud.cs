using UnityEngine;

public class AbilityHUD : MonoBehaviour
{
    [Header("References")]
    public AbilityController abilityController;
    public GameObject abilitySlotPrefab;
    public Transform abilityBar;

    private void Start()
    {
        GenerateAbilitySlots();
    }

    private void GenerateAbilitySlots()
    {
        if (abilityController == null ||
            abilitySlotPrefab == null ||
            abilityBar == null)
        {
            Debug.LogError("AbilityHUD: Missing references!");
            return;
        }

        AbilityLibrary library = abilityController.abilityLibrary;

        if (library == null)
        {
            Debug.LogError("AbilityHUD: Ability Library is missing!");
            return;
        }

        for (int i = 0; i < library.abilities.Length; i++)
        {
            AbilityData ability = library.abilities[i];

            if (ability == null)
                continue;

            GameObject slotObject = Instantiate(
                abilitySlotPrefab,
                abilityBar
            );

            AbilitySlotUI slotUI =
                slotObject.GetComponent<AbilitySlotUI>();

            if (slotUI == null)
            {
                Debug.LogError(
                    "AbilityHUD: AbilitySlot prefab is missing AbilitySlotUI!"
                );

                Destroy(slotObject);
                continue;
            }

            slotUI.Initialise(
                ability,
                abilityController,
                i
            );
        }
    }
}
