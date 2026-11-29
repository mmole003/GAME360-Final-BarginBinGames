
using UnityEngine;
using System;

public class PlayerMana : MonoBehaviour
{
    [Header("Mana Settings")]
    public int maxMana = 100;

    private int currentMana;

    public int CurrentMana => currentMana;

    public event Action<int, int> OnManaChanged;

    private void Start()
    {
        currentMana = maxMana;
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    public bool UseMana(int amount)
    {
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
        currentMana = Mathf.Min(currentMana + amount, maxMana);

        OnManaChanged?.Invoke(currentMana, maxMana);
    }
}

