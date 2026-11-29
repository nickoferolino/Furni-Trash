using System.Collections.Generic;
using UnityEngine;

public class RecycledMaterialsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MaterialInventory recycledMaterialsInventory;

    [Header("UI References")]
    [SerializeField] private RecycledMaterialsRow rowPrefab;
    [SerializeField] private Transform contentParent;


    private Dictionary<RawMaterialData, RecycledMaterialsRow> materialRows = new();


    private void OnEnable()
    {
        RecycleEvents.OnWasteRecycledStockChanged += HandleStockChanged;

        RefreshAllRows();
    }


    private void OnDisable()
    {
        RecycleEvents.OnWasteRecycledStockChanged -= HandleStockChanged;
    }


    private void HandleStockChanged(RawMaterialData material)
    {
        UpdateMaterialRow(material);
    }


    private void UpdateMaterialRow(RawMaterialData material)
    {
        int quantity = recycledMaterialsInventory.GetMaterialCount(material);

        if (materialRows.TryGetValue(material, out RecycledMaterialsRow row))
        {
            row.UpdateQuantity(quantity);
        }
        else
        {
            RecycledMaterialsRow newRow = Instantiate(rowPrefab, contentParent);

            newRow.Initialize(material, quantity);

            materialRows.Add(material, newRow);
        }
    }


    private void RefreshAllRows()
    {
        foreach (var entry in recycledMaterialsInventory.GetAllMaterialAvailable())
        {
            UpdateMaterialRow(entry.Key);
        }
    }
}