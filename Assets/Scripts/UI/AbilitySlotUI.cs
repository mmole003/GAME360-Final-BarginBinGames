using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilitySlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image abilityIcon;
    public Image cooldownImage;
    public TMP_Text keyLabel;

    private AbilityController abilityController;
    private AbilityData ability;
    private int abilityIndex;

    public void Initialise(
        AbilityData abilityData,
        AbilityController controller,
        int index)
    {
        ability = abilityData;
        abilityController = controller;
        abilityIndex = index;

        if (ability == null)
            return;

        // Display the ability sprite.
        abilityIcon.sprite = ability.abilityIcon;
        abilityIcon.enabled = ability.abilityIcon != null;

        // Use the same sprite for the cooldown overlay.
        cooldownImage.sprite = ability.abilityIcon;
        cooldownImage.preserveAspect = true;

        // Configure the radial cooldown.
        cooldownImage.type = Image.Type.Filled;
        cooldownImage.fillMethod = Image.FillMethod.Radial360;
        cooldownImage.fillOrigin = (int)Image.Origin360.Top;
        cooldownImage.fillClockwise = true;
        cooldownImage.fillAmount = 0f;

        // Hide the overlay until cooldown begins.
        cooldownImage.enabled = false;

        // Display the keyboard shortcut.
        keyLabel.text = (index + 1).ToString();
    }

    private void Update()
    {
        if (abilityController == null || ability == null)
            return;

        float remainingCooldown =
            abilityController.GetRemainingCooldown(abilityIndex);

        bool onCooldown = remainingCooldown > 0f;

        cooldownImage.enabled = onCooldown;

        if (onCooldown && ability.cooldown > 0f)
        {
            cooldownImage.fillAmount = Mathf.Clamp01(
                remainingCooldown / ability.cooldown
            );
        }
    }
}

