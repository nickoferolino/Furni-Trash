using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RecordsContentUI : MonoBehaviour
{
    [Serializable]
    public class WasteDisplayData
    {
        public WasteType wasteType;
        public Sprite wasteSprite;
    }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI totalWasteSortedCount;
    [SerializeField] private TextMeshProUGUI totalDaysPlayed;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Row Setup")]
    [SerializeField] private RecordsTotalSortedRow rowPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Waste Display Data")]
    [SerializeField] private List<WasteDisplayData> wasteDisplayData;

    private Dictionary<WasteType, RecordsTotalSortedRow>
        wasteRows = new();


    private void OnEnable()
    {
        gameManager.OnWasteSortedHistoryChanged += HandleHistoryChanged;
        gameManager.OnDayChanged += UpdateSummaryUI;

        InitializeRows();
        RefreshAllRows();
        UpdateSummaryUI();
    }


    private void OnDisable()
    {
        gameManager.OnWasteSortedHistoryChanged -= HandleHistoryChanged;
        gameManager.OnDayChanged -= UpdateSummaryUI;
    }


    private void InitializeRows()
    {
        foreach (WasteDisplayData data in wasteDisplayData)
        {
            if (wasteRows.ContainsKey(data.wasteType))
                continue;

            RecordsTotalSortedRow newRow =
                Instantiate(rowPrefab, contentParent);

            int quantity = gameManager
                .GetLifeTimeTotalSortedValueByType(data.wasteType);

            newRow.Initialize(
                data.wasteSprite,
                data.wasteType,
                quantity
            );

            wasteRows.Add(data.wasteType, newRow);
        }
    }


    private void HandleHistoryChanged(WasteType wasteType)
    {
        if (wasteRows.TryGetValue(wasteType,
            out RecordsTotalSortedRow row))
        {
            int quantity = gameManager
                .GetLifeTimeTotalSortedValueByType(wasteType);

            row.UpdateQuantity(quantity);
        }

        UpdateSummaryUI();
    }


    private void RefreshAllRows()
    {
        foreach (var entry in wasteRows)
        {
            int quantity = gameManager
                .GetLifeTimeTotalSortedValueByType(entry.Key);

            entry.Value.UpdateQuantity(quantity);
        }
    }


    private void UpdateSummaryUI()
    {
        totalWasteSortedCount.text = gameManager
            .GetTotalOfSortedWasteAllTheTime().ToString();

        totalDaysPlayed.text = gameManager
            .GetTotalDaysPlayed().ToString();
    }
}