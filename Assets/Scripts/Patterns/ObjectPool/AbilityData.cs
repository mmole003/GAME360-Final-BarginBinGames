

using UnityEngine;

public enum AbilityType
{
    Melee,
    Projectile,
    Healing,
    Buff,
    Summon
}

[CreateAssetMenu(fileName = "New Ability", menuName = "Abilities/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Ability Information")]
    public string abilityName;
    [TextArea] public string description;
    public Sprite abilityIcon;
    public AudioClip abilitySound;

    [Header("Ability Behaviour")]
    public AbilityType abilityType;

    [Header("General Settings")]
    public int damage = 25;
    public float cooldown = 3f;
    public float range = 5f;
    public float manaCost = 0f;

    [Header("Melee Settings")]
    [Range(0f, 360f)]
    public float attackAngle = 360f;
    public float attackRadius = 4f;

    [Header("Projectile Settings")]
    public bool projectilePierces = false;
    public float projectileSpeed = 12f;

    [Header("Prefab")]
    public GameObject abilityPrefab;
}
