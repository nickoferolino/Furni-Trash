using System;
using System.Collections.Generic;

[Serializable]
public class DailyStats
{
    public int dayNumber;

    // ==================== CUSTOMERS ====================

    public int totalCustomersVisited;

    public int totalCustomersPurchased;

    public int totalCustomersMissed;

    public int totalCustomersLeftWithoutPurchase;

    // ==================== WASTE ====================

    public int totalWasteSorted;

    public int totalWasteUnitsRecovered;

    public int incorrectSortingAttempts;


    // ==================== RECYCLING ====================

    public int totalMaterialsRecycled;


    // ==================== CRAFTING ====================

    public int totalFurnitureCrafted;


    // ==================== SALES ====================

    public int totalFurnitureSold;

    public int totalSalesRevenue;

    public List<DailyFurnitureSales> furnitureSales = new();


    // ==================== DELIVERIES ====================

    public int totalTrucksArrived;

    public int totalSuccessfulDeliveries;

    public int totalMissedDeliveries;

    public int totalFailedDeliveries;

    public int totalWasteDelivered;





    // ==================== CONSTRUCTOR ====================





    public DailyStats(int dayNumber)
    {
        this.dayNumber = dayNumber;
    }
}