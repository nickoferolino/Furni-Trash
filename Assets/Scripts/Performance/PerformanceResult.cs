using System;

[Serializable]
public class PerformanceResult
{
    public int dayNumber;


    // ==================== CATEGORY SCORES ====================

    public float sortingAccuracy;

    public float customerService;

    public float deliveryReliability;


    // ==================== EVALUATION FLAGS ====================

    public bool hasSortingActivity;

    public bool hasCustomerActivity;

    public bool hasDeliveryActivity;

    public bool hasPerformanceRating;


    // ==================== FINAL PERFORMANCE ====================

    public float overallPerformance;

    public int starRating;

    public string ratingName;

    public float xpBonus;
}