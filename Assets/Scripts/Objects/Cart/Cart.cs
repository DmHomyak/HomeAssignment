using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class Cart : MonoBehaviour, IInteractable
{
    [SerializeField] private float maxDurability = 100f;
    [SerializeField] private float damageAmount = 2f;
    [SerializeField] private float damageInterval = 1f;

    private float currentDurability;
    private int deliveredCabbage;
    private int requiredCabbage;

    public float MaxDurability => maxDurability;
    public float CurrentDurability => currentDurability;
    public int DeliveredCabbage => deliveredCabbage;

    public void Repair(float amount)
    {
        currentDurability = Mathf.Clamp(currentDurability + amount, 0, maxDurability);
    }

    public void TakeDamage(float amount)
    {
        currentDurability = Mathf.Clamp(currentDurability - amount, 0, maxDurability);
    }

    public void Interact(PlayerInventory inventory)
    {
        ReadOnlyCollection<ItemData> items = inventory.GetItems();
        foreach (ItemData item in items)
        {
            if (item.ItemName == "Cabbage")
            {
                deliveredCabbage++;
            }
            else if (item.ItemName == "RepairMaterial")
            {
                Repair(item.RepairAmount);
            }
        }
        Debug.Log("Предметы сданы");
        inventory.Clear();
    }

    public void Initialize()
    {
        currentDurability = maxDurability;
    }

    void Start()
    {
        Initialize();
        GameObject spawner = GameObject.Find("ChestSpawner");
        requiredCabbage = spawner.GetComponent<ChestSpawner>().GetRequiredCabbage();
    }

    void Update()
    {
        TakeDamage(damageAmount * Time.deltaTime / damageInterval);
        Debug.Log($"Здоровье тележки {currentDurability}");
    }
}
