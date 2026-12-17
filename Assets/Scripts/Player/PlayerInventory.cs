using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public event Action OnInventoryChanged;
    [SerializeField] private int capacity = 3;
    private List<ItemData> items = new List<ItemData>();

    public bool TryAddItem(ItemData item)
    {
        if (!this.IsFull && item != null)
        {
            items.Add(item);
            OnInventoryChanged?.Invoke();
            return true;
        }
        return false;
    }

    public int GetItemCount(ItemType type)
    {
        int ItemsCount = items.Count(elem => elem.ItemType == type);
        return ItemsCount;
    }

    public ReadOnlyCollection<ItemData> GetItems()
    {
        return items.AsReadOnly();
    }

    public void Clear()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }

    public bool IsFull => items.Count >= capacity;
    public int Capacity => capacity;
    public int ItemCount => items.Count;
}
