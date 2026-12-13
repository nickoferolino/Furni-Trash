using UnityEngine;

public static class ExperienceCalculator
{
    public static ExperienceResult Calculate(
        DailyStats stats,
        PerformanceResult performance,
        ProgressionSettings settings)
    {
        if (stats == null ||
            performance == null ||
            settings == null)
        {
            Debug.LogWarning(
                "Cannot calculate experience. Missing data."
            );

            return null;
        }

        if (stats.dayNumber != performance.dayNumber)
        {
            Debug.LogWarning(
                "Statistics and performance belong to different days."
            );

            return null;
        }


        ExperienceResult result =
            new ExperienceResult();

        result.dayNumber = stats.dayNumber;


        // ==================== WASTE SORTING ====================

        result.wasteSortingXP =
            stats.totalWasteSorted *
            settings.xpPerWasteSorted;


        // ==================== RECYCLING ====================

        result.recyclingXP =
            stats.totalMaterialsRecycled *
            settings.xpPerMaterialRecycled;


        // ==================== CRAFTING ====================

        result.craftingXP =
            stats.totalFurnitureCrafted *
            settings.xpPerFurnitureCrafted;


        // ==================== SALES ====================

        result.furnitureSalesXP =
            stats.totalFurnitureSold *
            settings.xpPerFurnitureSold;


        // ==================== DELIVERIES ====================

        result.deliveryXP =
            stats.totalSuccessfulDeliveries *
            settings.xpPerSuccessfulDelivery;


        // ==================== BASE EXPERIENCE ====================

        result.baseXP =
            result.wasteSortingXP +
            result.recyclingXP +
            result.craftingXP +
            result.furnitureSalesXP +
            result.deliveryXP;


        // ==================== PERFORMANCE BONUS ====================

        result.performanceBonusMultiplier =
            performance.hasPerformanceRating
                ? Mathf.Max(0f, performance.xpBonus)
                : 0f;


        result.performanceBonusXP =
            Mathf.RoundToInt(
                result.baseXP *
                result.performanceBonusMultiplier
            );


        // ==================== TOTAL EXPERIENCE ====================

        result.totalXP =
            result.baseXP +
            result.performanceBonusXP;


        return result;
    }
}