using UnityEngine;
using System.Collections.Generic;
using System;
public class SortedWasteInventory : MonoBehaviour
{
    private Dictionary<WasteType, int> availableWasteSortedInventory = new Dictionary<WasteType, int>();



    private void Awake()
    {
        // this will set the invetory to store all the type of waste player could get
        foreach(WasteType type in Enum.GetValues(typeof(WasteType)))
        {

            availableWasteSortedInventory[type] = 0;
        
        
        }
    }

    private void OnEnable()
    {
        WasteEvents.OnWasteSorted += HandleWasteSorted;
    }

    private void OnDisable()
    {
        WasteEvents.OnWasteSorted -= HandleWasteSorted;
    }




    //This responsible of adding the sorted waste into waste inventory
    private void HandleWasteSorted(WasteData wasteData)
    {
        if (wasteData == null)
        {
            Debug.Log("Null Waste Data received in HandleWasteSorted Events.");
            return;
        }

        WasteType type = wasteData.wasteType;
        int value = wasteData.wasteValue;

        if(value < 0)
        {
            Debug.Log("This waste value is 0, need to fix");
            return;
        }

        availableWasteSortedInventory[type] += value;

        WasteEvents.AnnounceWasteStockChanged(type);

        Debug.Log($"Available {type}: {availableWasteSortedInventory[type]}");

    }


    public int GetTotalSortedValueByType(WasteType type)
    {
        int totalValue = 0;

        if (availableWasteSortedInventory.ContainsKey(type))
        {
            totalValue = availableWasteSortedInventory[type];
        }


        return totalValue;

    }

    public bool TryRemoveRequiredWaste(
        Dictionary<WasteType, int> requirements)
    {
        if (requirements == null || requirements.Count == 0)
            return false;

        // First: Validate all requirements.

        foreach (var requirement in requirements)
        {
            if (requirement.Value <= 0)
                return false;

            int available =
                GetTotalSortedValueByType(requirement.Key);

            if (available < requirement.Value)
                return false;
        }

        // Second: Remove all required waste.

        foreach (var requirement in requirements)
        {
            availableWasteSortedInventory[requirement.Key] -= requirement.Value;
        }

        // Third: Notify the subscribers.

        foreach (var requirement in requirements)
        {
            WasteEvents.AnnounceWasteStockChanged(requirement.Key);
        }

        return true;
    }


}