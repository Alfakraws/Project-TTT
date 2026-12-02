using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerSkillController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Player player;
    [SerializeField] private EquipmentManager equipmentManager;

    public SkillSO ActiveSkill =>
    equipmentManager != null ? equipmentManager.ActiveSkill : null;
    public bool IsSkillBlocked =>
    ActiveSkill != null && !ActiveSkill.CanActivate(player);

    private void Awake()
    {
        if (player == null)
            player = GetComponent<Player>();

        if (equipmentManager == null)
            equipmentManager = GetComponent<EquipmentManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TryUseSkill();
        }
    }

    public bool TryUseSkill()
    {
        if (equipmentManager == null || player == null)
            return false;

        // Get the skill currently granted by the helmet.
        SkillSO skill = equipmentManager.ActiveSkill;

        // No helmet skill equipped.
        if (skill == null)
            return false;

        // Check energy availability.
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsEnergyEnough(skill.energyCost))
        {
            return false;
        }

        // Attempt activation.
        if (!skill.Activate(player))
            return false;

        // Only consume energy if activation succeeds.
        GameManager.Instance.ConsumeEnergy(skill.energyCost);

        return true;
    }
}