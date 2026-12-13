using UnityEngine;

public static class PerformanceCalculator
{
    public static PerformanceResult Calculate(
        DailyStats stats,
        PerformanceSettings settings)
    {
        PerformanceResult result =
            new PerformanceResult();

        result.dayNumber = stats.dayNumber;


        // ==================== SORTING ====================

        int sortingAttempts =
            stats.totalWasteSorted +
            stats.incorrectSortingAttempts;

        result.hasSortingActivity =
            sortingAttempts > 0;

        result.sortingAccuracy = CalculatePercentage(
            stats.totalWasteSorted,
            sortingAttempts
        );


        // ==================== CUSTOMERS ====================

        int customerServiceAttempts =
            stats.totalCustomersPurchased +
            stats.totalCustomersMissed;

        result.hasCustomerActivity =
            customerServiceAttempts > 0;

        result.customerService = CalculatePercentage(
            stats.totalCustomersPurchased,
            customerServiceAttempts
        );


        // ==================== DELIVERIES ====================

        int deliveryAttempts =
            stats.totalSuccessfulDeliveries +
            stats.totalMissedDeliveries;

        result.hasDeliveryActivity =
            deliveryAttempts > 0;

        result.deliveryReliability = CalculatePercentage(
            stats.totalSuccessfulDeliveries,
            deliveryAttempts
        );


        // ==================== OVERALL PERFORMANCE ====================

        float weightedScore = 0f;

        float totalWeight = 0f;


        if (result.hasSortingActivity)
        {
            weightedScore +=
                result.sortingAccuracy *
                settings.sortingWeight;

            totalWeight += settings.sortingWeight;
        }


        if (result.hasCustomerActivity)
        {
            weightedScore +=
                result.customerService *
                settings.customerWeight;

            totalWeight += settings.customerWeight;
        }


        if (result.hasDeliveryActivity)
        {
            weightedScore +=
                result.deliveryReliability *
                settings.deliveryWeight;

            totalWeight += settings.deliveryWeight;
        }


        result.hasPerformanceRating = totalWeight > 0f;


        if (!result.hasPerformanceRating)
        {
            result.overallPerformance = 0f;

            result.starRating = 0;

            result.ratingName = "Not Evaluated";

            result.xpBonus = 0f;

            return result;
        }


        result.overallPerformance = Mathf.Clamp(
            weightedScore / totalWeight,
            0f,
            100f
        );


        // ==================== STAR RATING ====================

        AssignRating(result, settings);

        return result;
    }


    // ==================== PERCENTAGE ====================

    private static float CalculatePercentage(
        int successful,
        int total)
    {
        if (total <= 0)
            return 0f;

        return Mathf.Clamp(
            (float)successful / total * 100f,
            0f,
            100f
        );
    }


    // ==================== RATING ====================

    private static void AssignRating(
        PerformanceResult result,
        PerformanceSettings settings)
    {
        float performance =
            result.overallPerformance;


        if (performance >= settings.fiveStarThreshold)
        {
            result.starRating = 5;

            result.ratingName = "Excellent";

            result.xpBonus = settings.fiveStarXPBonus;
        }
        else if (
            performance >= settings.fourStarThreshold)
        {
            result.starRating = 4;

            result.ratingName = "Great";

            result.xpBonus = settings.fourStarXPBonus;
        }
        else if (
            performance >= settings.threeStarThreshold)
        {
            result.starRating = 3;

            result.ratingName = "Good";

            result.xpBonus = settings.threeStarXPBonus;
        }
        else if (
            performance >= settings.twoStarThreshold)
        {
            result.starRating = 2;

            result.ratingName = "Fair";

            result.xpBonus = settings.twoStarXPBonus;
        }
        else
        {
            result.starRating = 1;

            result.ratingName = "Poor";

            result.xpBonus = settings.oneStarXPBonus;
        }
    }
}