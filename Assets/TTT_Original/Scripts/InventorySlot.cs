using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemSO itemData;
    public int quantity;

    public bool IsEmpty => itemData == null || quantity <= 0;

    public InventorySlot(ItemSO item, int amount)
    {
        itemData = item;
        quantity = amount;
    }

    public void Clear()
    {
        itemData = null;
        quantity = 0;
    }
}