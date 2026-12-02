using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [Header("Equipped Items")]
    [SerializeField] private EquipmentSO helmet;
    [SerializeField] private EquipmentSO chest;

    private Player player;
    private Inventory inventory;

    public EquipmentSO Helmet => helmet;
    public EquipmentSO Chest => chest;

    public static EquipmentManager Instance { get; private set; }

    public event System.Action OnInventoryChanged; 
    public SkillSO ActiveSkill => helmet != null ? helmet.grantedSkill : null;

    private void Awake()
    {
        player = GetComponent<Player>();
        inventory = GetComponent<Inventory>();
        Instance = this;
    }

    public bool Equip(EquipmentSO equipment)
    {
        if (equipment == null)
            return false;

        EquipmentSO previousEquipment = GetEquipped(equipment.slot);

        if (!inventory.RemoveItemReference(equipment))
            return false;

        // Return previous equipment to inventory.
        if (previousEquipment != null &&
            !inventory.AddItem(previousEquipment))
        {
            // Restore the new equipment if the exchange fails.
            inventory.AddItem(equipment);
            return false;
        }

        if (previousEquipment != null)
            ApplyStats(previousEquipment, -1);

        SetEquipped(equipment.slot, equipment);
        ApplyStats(equipment, 1);

        Debug.Log($"Equipped {equipment.itemName}.");

        return true;
    }

    public bool Unequip(EquipSlot slot)
    {
        EquipmentSO equipment = GetEquipped(slot);

        if (equipment == null)
            return false;

        if (!inventory.AddItem(equipment))
        {
            Debug.Log("Not enough inventory space.");
            return false;
        }

        ApplyStats(equipment, -1);
        SetEquipped(slot, null);

        Debug.Log($"Unequipped {equipment.itemName}.");

        return true;
    }

    private EquipmentSO GetEquipped(EquipSlot slot)
    {
        return slot == EquipSlot.Helmet ? helmet : chest;
    }

    private void SetEquipped(EquipSlot slot, EquipmentSO equipment)
    {
        if (slot == EquipSlot.Helmet)
            helmet = equipment;
        else
            chest = equipment;
    }

    private void ApplyStats(EquipmentSO equipment, int multiplier)
    {
        player.ApplyEquipmentStats(
            equipment.bonusMaxHP * multiplier,
            equipment.bonusAttack * multiplier,
            equipment.bonusDefense * multiplier
        );
    }
}
