using System;

public static class CraftingEvents
{
    public static event Action<CraftingRecipe> OnFurnitureCrafted;

    public static event Action<FurnitureData> OnFurnitureStockChanged;


    public static void AnnounceFurnitureCrafted(
        CraftingRecipe recipe)
    {
        OnFurnitureCrafted?.Invoke(recipe);
    }


    public static void AnnounceFurnitureStockChanged(
        FurnitureData furniture)
    {
        OnFurnitureStockChanged?.Invoke(furniture);
    }
}