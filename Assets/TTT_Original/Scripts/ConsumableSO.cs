using UnityEngine;

[CreateAssetMenu(fileName = "NewConsumable", menuName = "TTT Item System/Consumable")]
public class ConsumableSO : ItemSO
{
    [Header("Consumable Settings")]
    public string buffName;
    public int buffAmount = 10;
    public bool isPermanent;
    public float buffDuration;
    public statType targetStat;

    public override void ApplyEffect(Player player)
    {
        player.ReceiveBuff(targetStat, buffAmount, isPermanent, buffDuration);
    }
}
