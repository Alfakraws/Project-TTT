using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 5f;

    private int damage;
    private Enemy owner;

    public void Initialize(Enemy source, int damageAmount, Vector3 direction)
    {
        owner = source;
        damage = damageAmount;

        GetComponent<Rigidbody>().linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Destroy this projectile if it hits a barrier.
        ProjectileBarrier barrier =
            other.GetComponentInParent<ProjectileBarrier>();

        if (barrier != null)
        {
            Destroy(gameObject);
            return;
        }

        // Ignore the projectile's owner.
        if (owner != null &&
            other.transform.root == owner.transform.root)
            return;

        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            target.TakeDamage(damage, owner);
            Destroy(gameObject);
        }
    }
}