using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    [Header("Префаб")]
    [SerializeField] private Chest chestPrefab;

    [Header("Предметы")]
    [SerializeField] private ItemData cabbage;
    [SerializeField] private ItemData repairMaterial;

    [Header("Настройки спавна")]
    [SerializeField] private int chestCount = 10;
    [SerializeField] private int requiredCabbage = 5;
    [SerializeField] private List<Transform> spawnPoints;

    [SerializeField, Range(0f, 1f)]
    private float extraCabbageChance = 0.3f;

    void Start()
    {
        SpawnChests();
    }

    public void SpawnChests()
    {
        if (chestCount < requiredCabbage)
        {
            Debug.LogError("Недостаточно сундуков для победы!");
            return;
        }

        if (spawnPoints.Count < chestCount)
        {
            Debug.LogError("Недостаточно точек спавна!");
            return;
        }

        List<ItemData> loot = new List<ItemData>();

        for (int i = 0; i < requiredCabbage; i++)
        {
            loot.Add(cabbage);
        }

        while (loot.Count < chestCount)
        {
            if (Random.value < extraCabbageChance)
                loot.Add(cabbage);
            else
                loot.Add(repairMaterial);
        }

        Shuffle(loot);
        List<Transform> shuffledPoints = new List<Transform>(spawnPoints);
        Shuffle(shuffledPoints);

        for (int i = 0; i < chestCount; i++)
        {
            Chest chest = Instantiate(chestPrefab, shuffledPoints[i].position, shuffledPoints[i].rotation);
            chest.Initialize(loot[i]);
        }
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    public int GetRequiredCabbage()
    {
        return requiredCabbage;
    }
}