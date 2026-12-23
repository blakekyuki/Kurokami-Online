using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;
}

public class Inventory : MonoBehaviour
{
    public int maxSlots = 20;
    public List<InventorySlot> slots = new List<InventorySlot>();
    public event Action OnInventoryChanged;

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        if (item.stackable)
        {
            foreach (var slot in slots)
            {
                if (slot.item == item && slot.amount < item.maxStack)
                {
                    int space = item.maxStack - slot.amount;
                    int toAdd = Mathf.Min(space, amount);
                    slot.amount += toAdd;
                    amount -= toAdd;
                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        while (amount > 0)
        {
            if (slots.Count >= maxSlots)
            {
                OnInventoryChanged?.Invoke();
                return false;
            }
            int stack = item.stackable ? Mathf.Min(item.maxStack, amount) : 1;
            slots.Add(new InventorySlot { item = item, amount = stack });
            amount -= stack;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }
}