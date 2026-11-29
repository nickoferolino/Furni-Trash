using System;
using UnityEngine;

public static class RecycleEvents
{



    public static event Action<RecyclingRecipe> OnWasteRecycled;
    public static event Action<RawMaterialData> OnWasteRecycledStockChanged;


    public static void AnnounceWasteRecycled(RecyclingRecipe recycledMaterial)
    {
        OnWasteRecycled?.Invoke(recycledMaterial);

    }

    public static void AnnounceWasteRecycledStockChanged(RawMaterialData material)
    {
        OnWasteRecycledStockChanged?.Invoke(material);
    }

}
