
using UnityEngine;
using UnityEngine.UI;

public class ManaBarUI : MonoBehaviour
{
    [Header("References")]
    public PlayerMana playerMana;
    public Slider manaSlider;

    private void OnEnable()
    {
        if (playerMana != null)
            playerMana.OnManaChanged += UpdateManaBar;
    }
    // Initialize the mana bar with the current mana values, and log an error if references are missing
    private void Start()
    {
        if (playerMana == null || manaSlider == null)
        {
            Debug.LogError("ManaBarUI is missing a reference!");
            return;
        }

        UpdateManaBar(playerMana.CurrentMana, playerMana.maxMana);
    }

    private void OnDisable()
    {
        if (playerMana != null)
            playerMana.OnManaChanged -= UpdateManaBar;
    }

    private void UpdateManaBar(int currentMana, int maxMana)
    {
        manaSlider.maxValue = maxMana;
        manaSlider.value = currentMana;
    }
}
