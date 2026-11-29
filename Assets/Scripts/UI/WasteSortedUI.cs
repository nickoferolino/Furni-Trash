using System;
using System.Collections.Generic;
using UnityEngine;

public class WasteSortedUI : MonoBehaviour
{
    [Serializable]
    public class WasteDisplayData
    {
        public WasteType wasteType;
        public Sprite wasteSprite;
    }

    [Header("References")]
    [SerializeField] private SortedWasteInventory sortedWasteInventory;

    [Header("UI References")]
    [SerializeField] private WasteSortedRow rowPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Waste Display Data")]
    [SerializeField] private List<WasteDisplayData> wasteDisplayData;

    private Dictionary<WasteType, WasteSortedRow> wasteRows = new();


    private void OnEnable()
    {
        WasteEvents.OnWasteStockChanged += HandleWasteStockChanged;

        InitializeRows();
        RefreshAllRows();
    }


    private void OnDisable()
    {
        WasteEvents.OnWasteStockChanged -= HandleWasteStockChanged;
    }


    private void InitializeRows()
    {
        foreach (WasteDisplayData data in wasteDisplayData)
        {
            if (wasteRows.ContainsKey(data.wasteType))
                continue;

            WasteSortedRow newRow = Instantiate(rowPrefab, contentParent);

            int quantity = sortedWasteInventory
                .GetTotalSortedValueByType(data.wasteType);

            newRow.Initialize(data.wasteSprite, data.wasteType, quantity);

            wasteRows.Add(data.wasteType, newRow);
        }
    }


    private void HandleWasteStockChanged(WasteType wasteType)
    {
        if (wasteRows.TryGetValue(wasteType, out WasteSortedRow row))
        {
            int quantity = sortedWasteInventory
                .GetTotalSortedValueByType(wasteType);

            row.UpdateQuantity(quantity);
        }
    }


    private void RefreshAllRows()
    {
        foreach (var entry in wasteRows)
        {
            int quantity = sortedWasteInventory
                .GetTotalSortedValueByType(entry.Key);

            entry.Value.UpdateQuantity(quantity);
        }
    }
}