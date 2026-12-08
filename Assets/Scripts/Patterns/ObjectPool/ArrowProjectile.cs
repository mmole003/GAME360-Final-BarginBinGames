using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{

    // handles the behavior of arrow projectiles
    [Header("Projectile Settings")]
    public float speed = 15f;
    public int damage = 25;
    public float lifetime = 5f;

    private float lifetimeTimer;
    private bool hasHit;
    private bool isInPool = true;

    private OPArrows objectPool;

    public void SetPool(OPArrows pool)
    {
        objectPool = pool;
    }

    private void OnEnable()
    {
        lifetimeTimer = lifetime;
        hasHit = false;
        isInPool = false;
    }

    private void Update()
    {
        if (hasHit)
            return;

        transform.position += transform.forward * speed * Time.deltaTime;

        lifetimeTimer -= Time.deltaTime;

        if (lifetimeTimer <= 0f)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        hasHit = true;
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (isInPool)
            return;

        isInPool = true;

        if (objectPool != null)
        {
            objectPool.ReturnArrow(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
