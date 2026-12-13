using UnityEngine;

public class PerformanceManager : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private DailyStatsManager dailyStatsManager;

    [SerializeField]
    private PerformanceSettings performanceSettings;


    [Header("Calculated Performance")]

    [SerializeField]
    private PerformanceResult currentPerformance;


    // ==================== CALCULATION ====================

    public PerformanceResult CalculateDailyPerformance()
    {
        if (dailyStatsManager == null ||
            performanceSettings == null)
        {
            Debug.LogWarning(
                "Performance Manager references are missing."
            );

            return null;
        }


        DailyStats stats =
            dailyStatsManager.GetCurrentDayStats();


        if (stats == null)
        {
            Debug.LogWarning(
                "Daily statistics are unavailable."
            );

            return null;
        }


        currentPerformance =
            PerformanceCalculator.Calculate(
                stats,
                performanceSettings
            );


        return currentPerformance;
    }


    // ==================== GETTERS ====================

    public PerformanceResult GetCurrentPerformance()
    {
        return currentPerformance;
    }


    // ==================== DEBUG ====================

    [ContextMenu("Test Calculate Performance")]
    private void TestCalculatePerformance()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning(
                "Enter Play Mode before testing performance."
            );

            return;
        }


        PerformanceResult result =
            CalculateDailyPerformance();


        if (result == null)
            return;


        Debug.Log(
            $"Day {result.dayNumber} Performance: " +
            $"{result.overallPerformance:F2}% | " +
            $"{result.starRating} Stars | " +
            $"{result.ratingName} | " +
            $"XP Bonus: {result.xpBonus:P0}"
        );
    }
}