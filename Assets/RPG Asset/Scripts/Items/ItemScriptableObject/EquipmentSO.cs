using UnityEngine;

public enum EquipSlot
{
    Helmet,
    Chest
}

[CreateAssetMenu(fileName = "NewEquipment",
    menuName = "Item System/Equipment")]
public class EquipmentSO : ItemSO
{
    [Header("Equipment Settings")]
    public EquipSlot slot;

    [Header("Stat Bonuses")]
    public int bonusMaxHP;
    public int bonusAttack;
    public int bonusDefense;

    [Header("Granted Skill")]
    public SkillSO grantedSkill;

    public override void ApplyEffect(Player player)
    {
        EquipmentManager manager =
            player.GetComponent<EquipmentManager>();

        if (manager != null)
            manager.Equip(this);
    }
}
