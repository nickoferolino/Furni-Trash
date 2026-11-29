using System;

public static class CraftingEvents
{
    public static event Action<CraftingRecipe, int> OnFurnitureCrafted;

    public static event Action<FurnitureData> OnFurnitureStockChanged;


    public static void AnnounceFurnitureCrafted(
        CraftingRecipe recipe, int quantity)
    {
        OnFurnitureCrafted?.Invoke(recipe, quantity);
    }


    public static void AnnounceFurnitureStockChanged(
        FurnitureData furniture)
    {
        OnFurnitureStockChanged?.Invoke(furniture);
    }
}