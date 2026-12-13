
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // ==================== HISTORY ====================

    private readonly Dictionary<WasteType, int> allWasteSortedHistory = new();

    private readonly Dictionary<RecyclingRecipe, int> allRecycledWasteHistory = new();

    private readonly Dictionary<RawMaterialData, int> allProducedMaterialHistory = new();

    private readonly Dictionary<FurnitureData, int> allCraftedFurnitureHistory = new();

    private readonly Dictionary<FurnitureData, int>
    allSoldFurnitureHistory = new();


    // ==================== STATISTICS ====================

    [Header("Lifetime Statistics")]
    [SerializeField] private int lifetimeSortedWaste;
    [SerializeField] private int lifetimeRecycledWaste;
    [SerializeField] private int lifetimeCrafted;
    [SerializeField] private int lifetimeFurnitureSold;

    [SerializeField] private int lifetimeSalesRevenue;

    [Header("Game Progress")]
    [SerializeField] private int totalDaysPlayed = 1;
    [SerializeField] private int totalCoins;


    // ==================== UI REFERENCES ====================

    // Temporary: Transfer to HUD script later.
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI dayCounterText;


    // ==================== EVENTS ====================

    public event Action<WasteType> OnWasteSortedHistoryChanged;

    public event Action<RecyclingRecipe> OnWasteRecycledHistoryChanged;

    public event Action<RawMaterialData> OnMaterialProducedHistoryChanged;

    public event Action<FurnitureData> OnFurnitureCraftedHistoryChanged;

    public event Action OnDayChanged;

    public event Action<int> OnCoinsChanged;

    public event Action<FurnitureData>
    OnFurnitureSoldHistoryChanged;

    public event Action<int>
        OnSalesRevenueChanged;


    // ==================== UNITY LIFECYCLE ====================

    private void Awake()
    {
        InitializeWasteHistory();
        UpdateDayUI();
    }

    private void OnEnable()
    {
        WasteEvents.OnWasteSorted += HandleWasteSorted;

        RecycleEvents.OnWasteRecycled += HandleWasteRecycled;

        CraftingEvents.OnFurnitureCrafted += HandleFurnitureCrafted;

        SellingEvents.OnFurnitureSold += HandleFurnitureSold;
    }

    private void OnDisable()
    {
        WasteEvents.OnWasteSorted -= HandleWasteSorted;

        RecycleEvents.OnWasteRecycled -= HandleWasteRecycled;

        CraftingEvents.OnFurnitureCrafted -= HandleFurnitureCrafted;

        SellingEvents.OnFurnitureSold -= HandleFurnitureSold;
    }


    // ==================== INITIALIZATION ====================

    private void InitializeWasteHistory()
    {
        foreach (WasteType type in Enum.GetValues(typeof(WasteType)))
        {
            allWasteSortedHistory[type] = 0;
        }
    }


    // ==================== WASTE SORTING ====================

    private void HandleWasteSorted(WasteData wasteData)
    {
        if (wasteData == null)
        {
            Debug.LogWarning("Null WasteData received.");
            return;
        }

        WasteType wasteType = wasteData.wasteType;

        // Track the total number of waste objects sorted.
        lifetimeSortedWaste++;

        // Track the number of waste objects per type.
        AddToHistory(allWasteSortedHistory, wasteType, 1);

        // Notify the records UI.
        OnWasteSortedHistoryChanged?.Invoke(wasteType);

        Debug.Log(
            $"Waste Sorted: {wasteType} | " +
            $"Type Count: {allWasteSortedHistory[wasteType]} | " +
            $"Lifetime Total: {lifetimeSortedWaste}"
        );
    }


    // ==================== RECYCLING ====================

    private void HandleWasteRecycled(RecyclingRecipe recipe)
    {
        if (recipe == null || recipe.outputMaterial == null)
        {
            Debug.LogWarning("Invalid RecyclingRecipe received.");
            return;
        }

        RawMaterialData material = recipe.outputMaterial;

        lifetimeRecycledWaste++;

        AddToHistory(allRecycledWasteHistory, recipe, 1);

        AddToHistory(allProducedMaterialHistory, material, 1);

        OnWasteRecycledHistoryChanged?.Invoke(recipe);

        OnMaterialProducedHistoryChanged?.Invoke(material);
    }


    // ==================== CRAFTING ====================

    private void HandleFurnitureCrafted(CraftingRecipe recipe)
    {
        if (recipe == null || recipe.outputFurniture == null)
        {
            Debug.LogWarning("Invalid CraftingRecipe received.");
            return;
        }

        FurnitureData furniture = recipe.outputFurniture;

        lifetimeCrafted++;

        AddToHistory(allCraftedFurnitureHistory, furniture, 1);

        OnFurnitureCraftedHistoryChanged?.Invoke(furniture);
    }

    // ==================== SELLING ====================

    private void HandleFurnitureSold(
        FurnitureData furniture,
        int sellingPrice)
    {
        if (furniture == null || sellingPrice < 0)
        {
            Debug.LogWarning("Invalid furniture sale.");
            return;
        }

        // Record the completed sale.
        lifetimeFurnitureSold++;

        lifetimeSalesRevenue += sellingPrice;

        // Track the furniture sold by type.
        AddToHistory(
            allSoldFurnitureHistory,
            furniture,
            1
        );

        // Add earnings to the player's balance.
        AddCoins(sellingPrice);

        // Notify the records UI.
        OnFurnitureSoldHistoryChanged?.Invoke(furniture);

        OnSalesRevenueChanged?.Invoke(lifetimeSalesRevenue);
    }


    // ==================== DICTIONARY HELPERS ====================

    private void AddToHistory<TKey>(
        Dictionary<TKey, int> history,
        TKey key,
        int quantity)
    {
        history.TryGetValue(key, out int currentQuantity);

        history[key] = currentQuantity + quantity;
    }

    private int GetHistoryValue<TKey>(
        Dictionary<TKey, int> history,
        TKey key)
    {
        return history.TryGetValue(key, out int quantity)
            ? quantity
            : 0;
    }


    // ==================== INDIVIDUAL RECORDS ====================

    public int GetLifeTimeTotalSortedValueByType(WasteType wasteType)
    {
        return GetHistoryValue(allWasteSortedHistory, wasteType);
    }

    public int GetLifetimeRecycledByRecipe(RecyclingRecipe recipe)
    {
        if (recipe == null)
            return 0;

        return GetHistoryValue(allRecycledWasteHistory, recipe);
    }

    public int GetLifetimeProducedByMaterial(RawMaterialData material)
    {
        if (material == null)
            return 0;

        return GetHistoryValue(allProducedMaterialHistory, material);
    }

    public int GetLifetimeCraftedByFurniture(FurnitureData furniture)
    {
        if (furniture == null)
            return 0;

        return GetHistoryValue(allCraftedFurnitureHistory, furniture);
    }

    public int GetLifetimeSoldByFurniture(
    FurnitureData furniture)
    {
        if (furniture == null)
            return 0;

        return GetHistoryValue(
            allSoldFurnitureHistory,
            furniture
        );
    }


    // ==================== LIFETIME TOTALS ====================

    public int GetTotalOfSortedWasteAllTheTime()
    {
        return lifetimeSortedWaste;
    }

    public int GetLifetimeRecycledWaste()
    {
        return lifetimeRecycledWaste;
    }

    public int GetLifetimeCraftedFurniture()
    {
        return lifetimeCrafted;
    }

    public int GetTotalDaysPlayed()
    {
        return totalDaysPlayed;
    }

    public int GetTotalCoins()
    {
        return totalCoins;
    }


    public int GetLifetimeFurnitureSold()
    {
        return lifetimeFurnitureSold;
    }

    public int GetLifetimeSalesRevenue()
    {
        return lifetimeSalesRevenue;
    }



    // ==================== COMPLETE HISTORIES ====================

    public IReadOnlyDictionary<WasteType, int> GetWasteSortedHistory()
    {
        return allWasteSortedHistory;
    }

    public IReadOnlyDictionary<RecyclingRecipe, int> GetRecycledWasteHistory()
    {
        return allRecycledWasteHistory;
    }

    public IReadOnlyDictionary<RawMaterialData, int> GetProducedMaterialHistory()
    {
        return allProducedMaterialHistory;
    }

    public IReadOnlyDictionary<FurnitureData, int> GetCraftedFurnitureHistory()
    {
        return allCraftedFurnitureHistory;
    }

    public IReadOnlyDictionary<FurnitureData, int>
    GetSoldFurnitureHistory()
    {
        return allSoldFurnitureHistory;
    }


    // ==================== DAY PROGRESSION ====================

    public void AddToDayCounter()
    {
        totalDaysPlayed++;

        UpdateDayUI();

        OnDayChanged?.Invoke();
    }

    public void UpdateDayUI()
    {
        if (dayCounterText != null)
        {
            dayCounterText.text = $"Day {totalDaysPlayed}";
        }
    }


    // ==================== COIN MANAGEMENT ====================

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        totalCoins += amount;

        OnCoinsChanged?.Invoke(totalCoins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || totalCoins < amount)
            return false;

        totalCoins -= amount;

        OnCoinsChanged?.Invoke(totalCoins);

        return true;
    }

    public int GetCurrentDay()
    {
        return totalDaysPlayed;
    }
}
