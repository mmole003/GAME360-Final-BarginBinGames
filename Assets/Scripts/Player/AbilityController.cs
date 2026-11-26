
using UnityEngine;

public class AbilityController : MonoBehaviour
{
    [Header("Ability Library")]
    public AbilityLibrary abilityLibrary;

    public void UseAbility(int abilityIndex)
    {
        if (abilityLibrary == null)
        {
            Debug.LogError("No Ability Library assigned!");
            return;
        }

        if (abilityIndex < 0 || abilityIndex >= abilityLibrary.abilities.Length)
        {
            Debug.LogWarning("Invalid ability index!");
            return;
        }

        AbilityData ability = abilityLibrary.abilities[abilityIndex];

        Debug.Log(gameObject.name + " used " + ability.abilityName);

        // Ability activation will go here.
    }
}
