using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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
    }

    public override void PerformActualAttack()
    {
        Debug.Log("PerformActualAttack works");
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

    protected override void Update()
    {
        base.Update();
        if (player == null && currentState is AttackState) return;
        // Convert target to parent's local space
        Vector3 localTargetPos = transform.parent != null
            ? transform.parent.InverseTransformPoint(player.transform.position)
            : player.transform.position;

        Vector3 localDirection = localTargetPos - transform.localPosition;

        // Zero out the Y axis so it only rotates horizontally relative to its parent
        localDirection.y = 0f;

        if (localDirection != Vector3.zero)
        {
            transform.localRotation = Quaternion.LookRotation(localDirection);
        }
    }
}