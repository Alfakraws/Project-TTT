using System.Collections;
using UnityEngine;

public class ProjectileBarrier : MonoBehaviour
{
    private bool isActive;

    public void Activate(float duration)
    {
        if (isActive)
            return;

        isActive = true;
        StartCoroutine(BarrierDuration(duration));
    }

    private IEnumerator BarrierDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive)
            return;

        EnemyProjectile projectile =
            other.GetComponentInParent<EnemyProjectile>();

        if (projectile != null)
        {
            Destroy(projectile.gameObject);
            Debug.Log("Barrier blocked an enemy projectile!");
        }
    }
}