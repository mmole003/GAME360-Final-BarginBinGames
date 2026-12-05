
using UnityEngine;
using UnityEngine.UI;
using System;

public class PlayerHealth : MonoBehaviour
{
    // Observer event for the health bar.
    public event Action<int, int> OnHealthChanged;

    [Header("Health")]
    public int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;

    public bool IsDead { get; private set; } = false;

    [Header("Health Regeneration")]
    [Min(0f)]
    public float baseHealthRegen = 1f;

    private float bonusHealthRegen = 0f;
    private float regenAccumulator = 0f;

    public float TotalHealthRegen => baseHealthRegen + bonusHealthRegen;

    [Header("Health Bar")]
    public Slider healthBar;

    [Header("Game Over")]
    public GameOver gameOver;

    private void Start()
    {
        currentHealth = maxHealth;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        RegenerateHealth();
    }

    private void RegenerateHealth()
    {
        if (IsDead || currentHealth >= maxHealth)
        {
            regenAccumulator = 0f;
            return;
        }

        if (TotalHealthRegen <= 0f)
            return;

        // Accumulate health regeneration over time.
        regenAccumulator += TotalHealthRegen * Time.deltaTime;

        // Only restore whole health points.
        int healthToRestore = Mathf.FloorToInt(regenAccumulator);

        if (healthToRestore <= 0)
            return;

        regenAccumulator -= healthToRestore;

        Heal(healthToRestore);
    }

    // Controls damage taken by the player.
    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log("Player took " + damage + " damage!");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Controls healing and prevents healing if the player is dead.
    public void Heal(int amount)
    {
        if (IsDead)
            return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log("Player healed for " + amount);
    }

    // Adds health regeneration from equipment or other sources.
    public void AddHealthRegenBonus(float amount)
    {
        bonusHealthRegen += amount;
    }

    // Removes a previously applied regeneration bonus.
    public void RemoveHealthRegenBonus(float amount)
    {
        bonusHealthRegen -= amount;
        bonusHealthRegen = Mathf.Max(0f, bonusHealthRegen);
    }

    private void Die()
    {
        IsDead = true;

        Debug.Log("Player died!");

        if (GameManager.Instance != null)
            GameManager.Instance.TriggerGameOver();
    }
}
