using UnityEngine;

public class RangedEnemy : Enemy
{
    [Header("Ranged Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    public override void PerformAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        ShootProjectile();
    }

    public void ShootProjectile()
    {
        if (player == null || projectilePrefab == null)
            return;

        Vector3 direction =
            player.transform.position - firePoint.position;

        direction.y = 0f;
        direction.Normalize();

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        projectile.GetComponent<EnemyProjectile>()
            .Initialize(this, attackPoints, direction);
    }
}