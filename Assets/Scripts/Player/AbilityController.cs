using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class AbilityController : MonoBehaviour
{
    [Header("Ability Setup")]
    public AbilityLibrary abilityLibrary;
    public PlayerMana playerMana;

    [Header("Healing Setup")]
    public PlayerHealth playerHealth;

    private float[] cooldownTimers;

    [Header("Audio")]
    public AudioSource abilityAudioSource;

    private void Start()
    {
        if (abilityLibrary == null)
        {
            Debug.LogError("AbilityController: Ability Library is missing!");
            enabled = false;
            return;
        }

        if (playerMana == null)
        {
            Debug.LogError("AbilityController: Player Mana is missing!");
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
        if (abilityLibrary == null || playerMana == null)
            return;

        if (abilityIndex < 0 ||
            abilityIndex >= abilityLibrary.abilities.Length)
            return;

        AbilityData ability = abilityLibrary.abilities[abilityIndex];

        if (ability == null)
            return;

        if (IsOnCooldown(abilityIndex))
        {
            Debug.Log(ability.abilityName + " is on cooldown!");
            return;
        }

        if (!playerMana.UseMana(Mathf.CeilToInt(ability.manaCost)))
        {
            Debug.Log("Not enough mana to use " + ability.abilityName);
            return;
        }

        if (abilityAudioSource != null && ability.abilitySound != null)
        {
            abilityAudioSource.PlayOneShot(ability.abilitySound);
        }

        switch (ability.abilityType)
        {
            case AbilityType.Melee:
                UseMeleeAbility(ability);
                break;

            case AbilityType.Projectile:
                UseProjectileAbility(ability);
                break;

            case AbilityType.Healing:
                UseHealingAbility(ability);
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

    // Restores the player's health.
    private void UseHealingAbility(AbilityData ability)
    {
        if (playerHealth == null)
        {
            Debug.LogError("AbilityController: Player Health is missing!");
            return;
        }

        playerHealth.Heal(ability.healAmount);

        Debug.Log("Used healing ability: " + ability.abilityName);
    }

    public bool IsOnCooldown(int abilityIndex)
    {
        if (cooldownTimers == null ||
            abilityIndex < 0 ||
            abilityIndex >= cooldownTimers.Length)
            return false;

        return cooldownTimers[abilityIndex] > Time.time;
    }

    public float GetRemainingCooldown(int abilityIndex)
    {
        if (!IsOnCooldown(abilityIndex))
            return 0f;

        return cooldownTimers[abilityIndex] - Time.time;
    }

    public AbilityData GetAbility(int abilityIndex)
    {
        if (abilityLibrary == null ||
            abilityIndex < 0 ||
            abilityIndex >= abilityLibrary.abilities.Length)
            return null;

        return abilityLibrary.abilities[abilityIndex];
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

        HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            if (hitEnemies.Contains(enemy))
                continue;

            Vector3 direction = enemy.transform.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude == 0f)
                continue;

            float angle = Vector3.Angle(forward, direction.normalized);

            if (angle > ability.attackAngle / 2f)
                continue;

            hitEnemies.Add(enemy);

            enemy.TakeDamage(ability.damage);
        }

        Debug.Log("Used ability: " + ability.abilityName);
    }

    private void UseProjectileAbility(AbilityData ability)
    {
        if (ability.abilityPrefab == null)
        {
            Debug.LogWarning("Projectile prefab is missing!");
            return;
        }

        GameObject projectileObject = Instantiate(
            ability.abilityPrefab,
            transform.position + transform.forward,
            transform.rotation
        );

        AbilityProjectile projectile =
            projectileObject.GetComponent<AbilityProjectile>();

        if (projectile == null)
        {
            Debug.LogError("Projectile prefab is missing AbilityProjectile!");
            Destroy(projectileObject);
            return;
        }

        projectile.Initialise(
            ability.damage,
            gameObject,
            ability.range,
            ability.projectileSpeed,
            ability.projectilePierces
        );
    }
}
