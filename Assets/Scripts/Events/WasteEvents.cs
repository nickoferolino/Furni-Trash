using System;
using Unity.VisualScripting;
using UnityEngine;

public static class WasteEvents
{

    public static event Action<WasteData> OnWasteSorted;

    public static event Action<WasteType> OnWasteStockChanged;


    public static event Action<WasteData> OnWasteSortedIncorrectly;

    public static void AnnounceWasteSorted(WasteData wasteData)
    {
        OnWasteSorted?.Invoke(wasteData);

    }

    public static void AnnounceWasteStockChanged(WasteType wasteType)
    {
        OnWasteStockChanged?.Invoke(wasteType);
    }


    public static void AnnounceWasteSortedIncorrectly(
    WasteData wasteData)
    {
        OnWasteSortedIncorrectly?.Invoke(wasteData);
    }




}
