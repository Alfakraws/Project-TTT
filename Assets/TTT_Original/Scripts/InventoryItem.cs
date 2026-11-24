using UnityEngine;

public class InventoryItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ConsumableSO itemData;

    public void Use(Player player)
    {
        itemData.ApplyEffect(player);
        Destroy(gameObject);
    }
}
