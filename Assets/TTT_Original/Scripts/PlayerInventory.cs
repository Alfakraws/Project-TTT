using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private const int MaxStackSize = 999;

    [SerializeField] private int capacity = 30;
    [SerializeField] private List<InventorySlot> slots = new();

    private Player player;

    public IReadOnlyList<InventorySlot> Slots => slots;
    public int Capacity => capacity;
    public static Inventory Instance { get; private set; }

    public event System.Action OnInventoryChanged;

    private void Awake()
    {
        player = GetComponent<Player>();
        Instance = this;

        // Initialize empty slots.
        for (int i = slots.Count; i < capacity; i++)
        {
            slots.Add(new InventorySlot(null, 0));
        }

        if (slots.Count > capacity)
        {
            slots.RemoveRange(capacity, slots.Count - capacity);
        }
    }

    public bool AddItem(ItemSO item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        bool stackable = item is ConsumableSO;

        // Calculate whether the entire amount can fit.
        int availableSpace = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty)
            {
                availableSpace += stackable ? MaxStackSize : 1;
            }
            else if (stackable && slot.itemData == item)
            {
                availableSpace += MaxStackSize - slot.quantity;
            }
        }

        if (availableSpace < amount)
        {
            Debug.Log("Not enough inventory space.");
            return false;
        }

        int remaining = amount;

        if (stackable)
        {
            // Fill existing stacks first.
            foreach (InventorySlot slot in slots)
            {
                if (slot.IsEmpty || slot.itemData != item)
                    continue;

                int space = MaxStackSize - slot.quantity;
                int added = Mathf.Min(space, remaining);

                slot.quantity += added;
                remaining -= added;

                if (remaining <= 0)
                    break;
            }
        }

        // Add remaining items to empty slots.
        foreach (InventorySlot slot in slots)
        {
            if (remaining <= 0)
                break;

            if (!slot.IsEmpty)
                continue;

            int amountToAdd = stackable
                ? Mathf.Min(remaining, MaxStackSize)
                : 1;

            slot.itemData = item;
            slot.quantity = amountToAdd;

            remaining -= amountToAdd;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(int index, int amount = 1)
    {
        if (!IsValidSlot(index) || amount <= 0)
            return false;

        InventorySlot slot = slots[index];

        if (slot.IsEmpty || slot.quantity < amount)
            return false;

        slot.quantity -= amount;

        if (slot.quantity <= 0)
            slot.Clear();

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool UseItem(int index)
    {
        if (!IsValidSlot(index))
            return false;

        InventorySlot slot = slots[index];

        if (slot.IsEmpty || !(slot.itemData is ConsumableSO))
            return false;

        // Apply the existing buff effect.
        slot.itemData.ApplyEffect(player);

        // Consume one item.
        RemoveItem(index);

        return true;
    }

    private bool IsValidSlot(int index)
    {
        return index >= 0 && index < slots.Count;
    }

    public bool RemoveItemReference(ItemSO item)
    {
        if (item == null)
            return false;

        for (int i = 0; i < slots.Count; i++)
        {
            InventorySlot slot = slots[i];

            if (slot.itemData == item && !slot.IsEmpty)
            {
                return RemoveItem(i, 1);
            }
        }

        return false;
    }
}