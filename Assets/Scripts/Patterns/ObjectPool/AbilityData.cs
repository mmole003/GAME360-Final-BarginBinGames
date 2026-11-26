using UnityEngine;

public enum AbilityType
{
    Melee,
    Projectile,
    Healing,
    AreaOfEffect
}

[CreateAssetMenu(fileName = "New Ability", menuName = "Abilities/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Ability Information")]
    public string abilityName;
    [TextArea] public string description;
    public AbilityType abilityType;

    [Header("Ability Stats")]
    public int damage;
    public float cooldown;
    public float range;
    public float manaCost;

    [Header("Visuals")]
    public GameObject abilityPrefab;
    public Sprite abilityIcon;
}
