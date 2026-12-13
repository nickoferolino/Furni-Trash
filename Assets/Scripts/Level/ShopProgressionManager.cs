using System;
using UnityEngine;

public class ShopProgressionManager : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private DailyStatsManager dailyStatsManager;

    [SerializeField]
    private PerformanceManager performanceManager;

    [SerializeField]
    private ProgressionSettings progressionSettings;


    [Header("Shop Progression")]

    [SerializeField]
    private int currentLevel = 1;

    [SerializeField]
    private int currentXP;

    [SerializeField]
    private int lifetimeXP;

    [SerializeField]
    private int lastRewardedDay;


    [Header("Calculated Experience")]

    [SerializeField]
    private ExperienceResult currentExperienceResult;

    [SerializeField]
    private LevelUpResult lastLevelUpResult;


    [Header("Debug Settings")]

    [SerializeField]
    private bool enableDebugXP = true;

    [SerializeField, Min(0)]
    private int debugXPAmount = 100;


    // ==================== EVENTS ====================

    public event Action OnExperienceChanged;

    public event Action<int> OnLevelChanged;


    // ==================== DAILY XP CALCULATION ====================

    public ExperienceResult CalculateDailyExperience()
    {
        if (dailyStatsManager == null ||
            performanceManager == null ||
            progressionSettings == null)
        {
            Debug.LogWarning(
                "Progression Manager references are missing."
            );

            return null;
        }


        DailyStats stats =
            dailyStatsManager.GetCurrentDayStats();


        if (stats == null)
            return null;


        PerformanceResult performance =
            performanceManager.CalculateDailyPerformance();


        if (performance == null)
            return null;


        currentExperienceResult =
            ExperienceCalculator.Calculate(
                stats,
                performance,
                progressionSettings
            );


        return currentExperienceResult;
    }


    // ==================== DAILY EXPERIENCE REWARD ====================

    public LevelUpResult AwardDailyExperience(
        ExperienceResult experienceResult)
    {
        if (experienceResult == null ||
            progressionSettings == null)
        {
            return null;
        }


        // Prevent duplicate daily rewards.

        if (experienceResult.dayNumber <= lastRewardedDay)
        {
            Debug.LogWarning(
                "Experience for this day was already awarded."
            );

            return null;
        }


        lastRewardedDay =
            experienceResult.dayNumber;


        return AddExperience(
            experienceResult.totalXP
        );
    }


    // ==================== ADD EXPERIENCE ====================

    private LevelUpResult AddExperience(int amount)
    {
        amount = Mathf.Max(0, amount);


        LevelUpResult result =
            new LevelUpResult();


        result.previousLevel = currentLevel;

        result.previousXP = currentXP;

        result.xpAwarded = amount;


        lifetimeXP += amount;

        currentXP += amount;


        CheckForLevelUp();


        result.currentLevel = currentLevel;

        result.currentXP = currentXP;

        result.levelsGained =
            currentLevel - result.previousLevel;

        result.xpRequiredForNextLevel =
            GetXPRequiredForNextLevel();

        result.hasReachedMaxLevel =
            HasReachedMaxLevel();


        lastLevelUpResult = result;


        // Notify other systems after updating progression.

        if (result.HasLeveledUp())
        {
            OnLevelChanged?.Invoke(currentLevel);
        }

        OnExperienceChanged?.Invoke();


        return result;
    }


    // ==================== LEVEL UP ====================

    private void CheckForLevelUp()
    {
        while (!HasReachedMaxLevel())
        {
            int requiredXP =
                GetXPRequiredForNextLevel();


            if (requiredXP <= 0 ||
                currentXP < requiredXP)
            {
                break;
            }


            currentXP -= requiredXP;

            currentLevel++;


            Debug.Log(
                $"Shop reached Level {currentLevel}!"
            );
        }


        if (HasReachedMaxLevel())
        {
            currentXP = 0;
        }
    }


    // ==================== LEVEL INFORMATION ====================

    public int GetCurrentLevel()
    {
        return currentLevel;
    }


    public int GetCurrentXP()
    {
        return currentXP;
    }


    public int GetLifetimeXP()
    {
        return lifetimeXP;
    }


    public int GetMaxLevel()
    {
        return progressionSettings != null
            ? progressionSettings.GetMaxLevel()
            : 1;
    }


    public bool HasReachedMaxLevel()
    {
        return currentLevel >= GetMaxLevel();
    }


    public int GetXPRequiredForNextLevel()
    {
        if (progressionSettings == null)
            return 0;


        return progressionSettings
            .GetXPRequiredForNextLevel(currentLevel);
    }


    public float GetLevelProgress()
    {
        if (HasReachedMaxLevel())
            return 1f;


        int requiredXP =
            GetXPRequiredForNextLevel();


        if (requiredXP <= 0)
            return 0f;


        return Mathf.Clamp01(
            (float)currentXP / requiredXP
        );
    }


    // ==================== FEATURE REQUIREMENTS ====================

    public bool MeetsLevelRequirement(int requiredLevel)
    {
        return currentLevel >= requiredLevel;
    }


    // ==================== RESULT GETTERS ====================

    public ExperienceResult GetCurrentExperienceResult()
    {
        return currentExperienceResult;
    }


    public LevelUpResult GetLastLevelUpResult()
    {
        return lastLevelUpResult;
    }


    // ==================== DEBUG ====================

    [ContextMenu("Test Calculate Daily XP")]
    private void TestCalculateDailyXP()
    {
        if (!Application.isPlaying)
            return;


        ExperienceResult result =
            CalculateDailyExperience();


        if (result == null)
            return;


        Debug.Log(
            $"Day {result.dayNumber} | " +
            $"Base XP: {result.baseXP} | " +
            $"Bonus XP: {result.performanceBonusXP} | " +
            $"Total XP: {result.totalXP}"
        );
    }


    [ContextMenu("Debug Add XP")]
    private void DebugAddXP()
    {
        if (!Application.isPlaying ||
            !enableDebugXP ||
            progressionSettings == null)
        {
            return;
        }


        LevelUpResult result =
            AddExperience(debugXPAmount);


        Debug.Log(
            $"Added {result.xpAwarded} XP | " +
            $"Level {result.previousLevel} " +
            $"to {result.currentLevel} | " +
            $"Current XP: {result.currentXP}"
        );
    }
}