using UnityEngine;

[CreateAssetMenu(
    fileName = "NewBarrierSkill",
    menuName = "TTT Skills/Barrier Skill"
)]
public class BarrierSkillSO : SkillSO
{
    [Header("Barrier Settings")]
    [SerializeField] private GameObject barrierPrefab;
    [SerializeField] private float barrierDuration = 5f;

    public override bool Activate(Player player)
    {
        if (!CanActivate(player))
            return false;

        if (player == null || barrierPrefab == null)
            return false;

        // Prevent activating another barrier while one is active.
        ProjectileBarrier existingBarrier =
            player.GetComponentInChildren<ProjectileBarrier>();

        if (existingBarrier != null)
            return false;

        GameObject barrierObject = Instantiate(
            barrierPrefab,
            player.transform.position,
            Quaternion.identity,
            player.transform
        );

        ProjectileBarrier barrier =
            barrierObject.GetComponent<ProjectileBarrier>();

        if (barrier == null)
        {
            Destroy(barrierObject);
            Debug.LogError("Barrier prefab is missing ProjectileBarrier!");
            return false;
        }

        barrier.Activate(barrierDuration);

        return true;
    }

    public override bool CanActivate(Player player)
    {
        return player != null &&
               barrierPrefab != null &&
               player.GetComponentInChildren<ProjectileBarrier>() == null;
    }
}