using System.Collections.Generic;
using UnityEngine;

public class DailyStatsManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [SerializeField] private DayTimeManager dayTimeManager;


    [Header("Current Daily Statistics")]
    [SerializeField] private DailyStats currentDayStats;


    private Dictionary<WasteType, int> wasteSortedByType
        = new();


    // ==================== INITIALIZATION ====================

    private void Awake()
    {
        int currentDay = gameManager != null
            ? gameManager.GetCurrentDay()
            : 1;

        currentDayStats = new DailyStats(currentDay);
    }


    private void OnEnable()
    {
        // Waste sorting
        WasteEvents.OnWasteSorted += HandleWasteSorted;
        WasteEvents.OnWasteSortedIncorrectly += HandleWasteSortedIncorrectly;

        // Recycling
        RecycleEvents.OnWasteRecycled += HandleWasteRecycled;

        // Crafting
        CraftingEvents.OnFurnitureCrafted += HandleFurnitureCrafted;

        // Sales
        SellingEvents.OnFurnitureSold += HandleFurnitureSold;

        // Customers
        CustomerEvents.OnCustomerArrived += HandleCustomerArrived;
        CustomerEvents.OnCustomerPurchased += HandleCustomerPurchased;
        CustomerEvents.OnCustomerMissed += HandleCustomerMissed;
        CustomerEvents.OnCustomerLeftWithoutPurchase += HandleCustomerLeftWithoutPurchase;



        // Day management
        if (dayTimeManager != null)
        {
            dayTimeManager.OnNewDayStarted += ResetDailyStats;
        }

        // Waste deliveries
        // Waste deliveries

        DeliveryEvents.OnTruckArrived +=
            HandleTruckArrived;

        DeliveryEvents.OnDeliverySucceeded +=
            HandleDeliverySucceeded;

        DeliveryEvents.OnDeliveryMissed +=
            HandleDeliveryMissed;

        DeliveryEvents.OnDeliveryFailed +=
            HandleDeliveryFailed;
    }


    private void OnDisable()
    {
        // Waste sorting
        WasteEvents.OnWasteSorted -= HandleWasteSorted;
        WasteEvents.OnWasteSortedIncorrectly -= HandleWasteSortedIncorrectly;

        // Recycling
        RecycleEvents.OnWasteRecycled -= HandleWasteRecycled;

        // Crafting
        CraftingEvents.OnFurnitureCrafted -= HandleFurnitureCrafted;

        // Sales
        SellingEvents.OnFurnitureSold -= HandleFurnitureSold;

        // Customers
        CustomerEvents.OnCustomerArrived -= HandleCustomerArrived;
        CustomerEvents.OnCustomerPurchased -= HandleCustomerPurchased;
        CustomerEvents.OnCustomerMissed -= HandleCustomerMissed;
        CustomerEvents.OnCustomerLeftWithoutPurchase -= HandleCustomerLeftWithoutPurchase;



        // Day management
        if (dayTimeManager != null)
        {
            dayTimeManager.OnNewDayStarted -= ResetDailyStats;
        }

        // Waste deliveries
        // Waste deliveries

        DeliveryEvents.OnTruckArrived -=
            HandleTruckArrived;

        DeliveryEvents.OnDeliverySucceeded -=
            HandleDeliverySucceeded;

        DeliveryEvents.OnDeliveryMissed -=
            HandleDeliveryMissed;

        DeliveryEvents.OnDeliveryFailed -=
            HandleDeliveryFailed;
    }

    // ==================== WASTE DELIVERIES ====================
    // ==================== WASTE DELIVERIES ====================

    private void HandleTruckArrived()
    {
        currentDayStats.totalTrucksArrived++;
    }


    private void HandleDeliverySucceeded(int wasteDelivered)
    {
        if (wasteDelivered <= 0)
            return;

        currentDayStats.totalSuccessfulDeliveries++;

        currentDayStats.totalWasteDelivered += wasteDelivered;
    }


    private void HandleDeliveryMissed()
    {
        currentDayStats.totalMissedDeliveries++;
    }


    private void HandleDeliveryFailed()
    {
        currentDayStats.totalFailedDeliveries++;
    }


    // ==================== CUSTOMERS ====================

    private void HandleCustomerArrived()
    {
        currentDayStats.totalCustomersVisited++;
    }


    private void HandleCustomerPurchased()
    {
        currentDayStats.totalCustomersPurchased++;
    }


    private void HandleCustomerMissed()
    {
        currentDayStats.totalCustomersMissed++;
    }


    private void HandleCustomerLeftWithoutPurchase()
    {
        currentDayStats.totalCustomersLeftWithoutPurchase++;
    }

    // ==================== WASTE SORTING ====================

    private void HandleWasteSortedIncorrectly(
    WasteData wasteData)
    {
        if (wasteData == null)
            return;

        currentDayStats.incorrectSortingAttempts++;
    }

    private void HandleWasteSorted(WasteData wasteData)
    {
        if (wasteData == null)
            return;


        currentDayStats.totalWasteSorted++;

        currentDayStats.totalWasteUnitsRecovered +=
            wasteData.wasteValue;


        WasteType wasteType = wasteData.wasteType;


        if (!wasteSortedByType.ContainsKey(wasteType))
        {
            wasteSortedByType.Add(wasteType, 0);
        }

        wasteSortedByType[wasteType]++;
    }


    // ==================== RECYCLING ====================

    private void HandleWasteRecycled(RecyclingRecipe recipe)
    {
        if (recipe == null)
            return;

        currentDayStats.totalMaterialsRecycled++;
    }


    // ==================== CRAFTING ====================

    private void HandleFurnitureCrafted(CraftingRecipe recipe)
    {
        if (recipe == null)
            return;

        currentDayStats.totalFurnitureCrafted++;
    }


    // ==================== SALES ====================

    private void HandleFurnitureSold(
        FurnitureData furnitureData,
        int sellingPrice)
    {
        if (furnitureData == null || sellingPrice < 0)
            return;


        currentDayStats.totalFurnitureSold++;

        currentDayStats.totalSalesRevenue += sellingPrice;


        DailyFurnitureSales salesRecord =
            currentDayStats.furnitureSales.Find(
                record => record.furnitureData == furnitureData
            );


        if (salesRecord == null)
        {
            salesRecord =
                new DailyFurnitureSales(furnitureData);

            currentDayStats.furnitureSales.Add(salesRecord);
        }


        salesRecord.RecordSale(sellingPrice);
    }


    // ==================== RESET ====================

    private void ResetDailyStats()
    {
        int currentDay = gameManager.GetCurrentDay();

        currentDayStats = new DailyStats(currentDay);

        wasteSortedByType.Clear();
    }


    // ==================== GETTERS ====================

    public DailyStats GetCurrentDayStats()
    {
        return currentDayStats;
    }


    public int GetWasteSortedByType(WasteType wasteType)
    {
        if (wasteSortedByType.TryGetValue(
            wasteType,
            out int quantity))
        {
            return quantity;
        }

        return 0;
    }
}