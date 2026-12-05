
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AbilityProjectile : MonoBehaviour
{
    private int damage;
    private GameObject owner;
    private float maxRange;
    private float speed;
    private bool pierces;

    private Vector3 startPosition;
    private Rigidbody rb;

    // Tracks enemies already damaged by this projectile.
    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialise(
        int projectileDamage,
        GameObject projectileOwner,
        float projectileRange,
        float projectileSpeed,
        bool projectilePierces)
    {
        damage = projectileDamage;
        owner = projectileOwner;
        maxRange = projectileRange;
        speed = projectileSpeed;
        pierces = projectilePierces;

        startPosition = transform.position;

        rb.linearVelocity = transform.forward * speed;
    }

    private void Update()
    {
        // Destroy the projectile once it exceeds its range.
        if (Vector3.Distance(startPosition, transform.position) >= maxRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore the character who fired the projectile.
        if (owner != null &&
            (other.transform == owner.transform ||
             other.transform.IsChildOf(owner.transform)))
        {
            return;
        }

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        // Ignore objects that aren't enemies.
        if (enemy == null)
            return;

        // Ignore enemies this projectile has already damaged.
        if (hitEnemies.Contains(enemy))
            return;

        hitEnemies.Add(enemy);

        enemy.TakeDamage(damage);

        // Non-piercing projectiles disappear after their first enemy hit.
        if (!pierces)
        {
            Destroy(gameObject);
        }
    }
}
