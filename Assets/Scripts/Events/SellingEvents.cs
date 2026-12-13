using System;

public static class SellingEvents
{
    public static event Action<FurnitureData, int>
        OnFurnitureSold;


    public static void AnnounceFurnitureSold(
        FurnitureData furniture,
        int sellingPrice)
    {
        OnFurnitureSold?.Invoke(
            furniture,
            sellingPrice
        );
    }
}