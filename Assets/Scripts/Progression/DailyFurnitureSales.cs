using System;
using UnityEngine;

[Serializable]
public class DailyFurnitureSales
{
    public FurnitureData furnitureData;

    public int quantitySold;

    public int totalSales;


    public DailyFurnitureSales(FurnitureData furnitureData)
    {
        this.furnitureData = furnitureData;

        quantitySold = 0;

        totalSales = 0;
    }


    public void RecordSale(int sellingPrice)
    {
        quantitySold++;

        totalSales += sellingPrice;
    }


    public float GetAverageSellingPrice()
    {
        if (quantitySold == 0)
            return 0f;

        return (float)totalSales / quantitySold;
    }
}