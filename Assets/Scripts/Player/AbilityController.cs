

using UnityEngine;
using UnityEngine.InputSystem;

public class AbilityController : MonoBehaviour
{
    [Header("Ability Setup")]
    public AbilityLibrary abilityLibrary;

    private float[] cooldownTimers;

    private void Start()
    {
        if (abilityLibrary == null)
        {
            Debug.LogError("AbilityController: Ability Library is missing!");
            enabled = false;
            return;
        }

        cooldownTimers = new float[abilityLibrary.abilities.Length];
    }

    private void Update()
    {
        // Prevent abilities while paused or during game over.
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            UseAbility(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            UseAbility(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            UseAbility(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            UseAbility(3);
    }

    public void UseAbility(int abilityIndex)
    {
        if (abilityLibrary == null)
            return;

        if (abilityIndex < 0 || abilityIndex >= abilityLibrary.abilities.Length)
            return;

        AbilityData ability = abilityLibrary.abilities[abilityIndex];

        if (ability == null)
            return;

        // Check cooldown.
        if (cooldownTimers[abilityIndex] > Time.time)
        {
            Debug.Log(ability.abilityName + " is on cooldown!");
            return;
        }

        // Execute the selected ability.
        switch (ability.abilityType)
        {
            case AbilityType.Melee:
                UseMeleeAbility(ability);
                break;

            case AbilityType.Projectile:
                Debug.Log("Projectile ability is not implemented yet.");
                break;

            case AbilityType.Healing:
                Debug.Log("Healing ability is not implemented yet.");
                break;

            case AbilityType.Buff:
                Debug.Log("Buff ability is not implemented yet.");
                break;

            case AbilityType.Summon:
                Debug.Log("Summon ability is not implemented yet.");
                break;
        }

        cooldownTimers[abilityIndex] = Time.time + ability.cooldown;
    }

    private void UseMeleeAbility(AbilityData ability)
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            ability.attackRadius
        );

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            Vector3 direction = enemy.transform.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude == 0f)
                continue;

            float angle = Vector3.Angle(forward, direction.normalized);

            if (angle > ability.attackAngle / 2f)
                continue;

            enemy.TakeDamage(ability.damage);
        }

        Debug.Log("Used ability: " + ability.abilityName);
    }
}
