using UnityEngine;
using System;

public class PlayerMana : MonoBehaviour
{
    [Header("Mana Settings")]
    public int maxMana = 100;

    [Header("Mana Regeneration")]
    [Min(0f)]
    public float baseManaRegen = 2f;

    // Bonuses from equipment and other sources.
    private float bonusManaRegen = 0f;

    private int currentMana;
    private float regenAccumulator;

    public int CurrentMana => currentMana;

    public float TotalManaRegen => baseManaRegen + bonusManaRegen;

    public event Action<int, int> OnManaChanged;

    private void Start()
    {
        currentMana = maxMana;
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    private void Update()
    {
        RegenerateMana();
    }

    private void RegenerateMana()
    {
        if (currentMana >= maxMana)
        {
            regenAccumulator = 0f;
            return;
        }

        if (TotalManaRegen <= 0f)
            return;

        // Accumulate mana over time.
        regenAccumulator += TotalManaRegen * Time.deltaTime;

        // Only restore whole mana points.
        int manaToRestore = Mathf.FloorToInt(regenAccumulator);

        if (manaToRestore <= 0)
            return;

        regenAccumulator -= manaToRestore;

        RestoreMana(manaToRestore);
    }

    public bool UseMana(int amount)
    {
        amount = Mathf.Max(0, amount);

        if (currentMana < amount)
        {
            Debug.Log("Not enough mana!");
            return false;
        }

        currentMana -= amount;

        OnManaChanged?.Invoke(currentMana, maxMana);

        return true;
    }

    public void RestoreMana(int amount)
    {
        amount = Mathf.Max(0, amount);

        currentMana = Mathf.Min(currentMana + amount, maxMana);

        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    // Adds a mana regeneration bonus.
    public void AddManaRegenBonus(float amount)
    {
        bonusManaRegen += amount;
    }

    // Removes a previously applied mana regeneration bonus.
    public void RemoveManaRegenBonus(float amount)
    {
        bonusManaRegen -= amount;
        bonusManaRegen = Mathf.Max(0f, bonusManaRegen);
    }
}
