using System;
using UnityEngine;

public class DayTimeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private WasteDeliveryManager wasteDeliveryManager;
    [SerializeField] private CustomerSpawner customerSpawner;

    [Header("Time Settings")]
    [SerializeField, Min(1f)]
    private float realSecondsPerGameHour = 60f;

    [Header("Operating Hours")]
    [SerializeField, Range(0, 23)]
    private int dayStartHour = 6;

    [SerializeField, Range(0, 23)]
    private int storeOpenHour = 8;

    [SerializeField, Range(0, 23)]
    private int storeCloseHour = 17;

    [Header("Day Result References")]

    [SerializeField]
    private DailyStatsManager dailyStatsManager;

    [SerializeField]
    private PerformanceManager performanceManager;

    [SerializeField]
    private ShopProgressionManager shopProgressionManager;


    [Header("Day Result")]

    [SerializeField]
    private DayResult currentDayResult;

    private bool isFinalizingDay;

    private float previousTimeScale = 1f;

    [Header("Runtime Information")]
    [SerializeField] private float currentTime;
    [SerializeField] private DayPhase currentPhase;
    [SerializeField] private bool openedEarly;
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugEndDay = true;


    public event Action OnTimeChanged;
    public event Action<DayPhase> OnPhaseChanged;
    public event Action OnNewDayStarted;
    public event Action<DayResult> OnDayCompleted;


    private int previousMinute;


    private void Start()
    {
        StartNewDay();
    }


    private void Update()
    {
        switch (currentPhase)
        {
            case DayPhase.Preparation:

            case DayPhase.StoreOpen:

                UpdateClock();
                break;


            case DayPhase.Closing:

                HandleClosing();
                break;


            case DayPhase.DayCompleted:

                // Wait for the player to continue.
                break;
        }
    }


    // ==================== CLOCK ====================

    private void UpdateClock()
    {
        float minutesPerSecond =
            60f / realSecondsPerGameHour;

        currentTime +=
            Time.deltaTime * minutesPerSecond;

        currentTime = Mathf.Min(
            currentTime,
            storeCloseHour * 60f
        );

        UpdateDayPhase();

        int currentMinute =
            Mathf.FloorToInt(currentTime);

        if (currentMinute != previousMinute)
        {
            previousMinute = currentMinute;

            OnTimeChanged?.Invoke();
        }
    }


    private void UpdateDayPhase()
    {
        if (currentTime >= storeCloseHour * 60f)
        {
            ChangePhase(DayPhase.Closing);
        }
        else if (openedEarly ||
                 currentTime >= storeOpenHour * 60f)
        {
            ChangePhase(DayPhase.StoreOpen);
        }
        else
        {
            ChangePhase(DayPhase.Preparation);
        }
    }


    private void ChangePhase(DayPhase newPhase)
    {
        if (currentPhase == newPhase)
            return;

        currentPhase = newPhase;

        OnPhaseChanged?.Invoke(currentPhase);
    }


    // ==================== EARLY OPENING ====================

    public void OpenStoreEarly()
    {
        if (currentPhase != DayPhase.Preparation)
            return;

        openedEarly = true;

        ChangePhase(DayPhase.StoreOpen);

        FeedbackEvents.ShowFeedback(
            "The store is now open!"
        );
    }


    // ==================== DAY MANAGEMENT ====================

    private void StartNewDay()
    {
        isFinalizingDay = false;

        currentDayResult = null;

        openedEarly = false;

        currentTime = dayStartHour * 60f;

        previousMinute =
            Mathf.FloorToInt(currentTime);

        currentPhase = DayPhase.Preparation;

        OnNewDayStarted?.Invoke();

        OnPhaseChanged?.Invoke(currentPhase);

        OnTimeChanged?.Invoke();
    }


    private void HandleClosing()
    {
        if (gameManager == null ||
            wasteDeliveryManager == null ||
            customerSpawner == null)
        {
            return;
        }

        if (wasteDeliveryManager.IsDeliveryInProgress())
            return;

        if (customerSpawner.HasActiveCustomers())
            return;

        CompleteDay();
    }

    private void CompleteDay()
    {
        if (currentPhase != DayPhase.Closing ||
            isFinalizingDay)
        {
            return;
        }

        isFinalizingDay = true;

        if (dailyStatsManager == null ||
            performanceManager == null ||
            shopProgressionManager == null)
        {
            Debug.LogError(
                "Day Result references are missing."
            );

            return;
        }


        // Get the completed day's statistics.

        DailyStats stats =
            dailyStatsManager.GetCurrentDayStats();

        if (stats == null)
        {
            Debug.LogError("Daily statistics unavailable.");
            return;
        }


        // Calculate performance and experience.

        ExperienceResult experience =
            shopProgressionManager.CalculateDailyExperience();

        PerformanceResult performance =
            performanceManager.GetCurrentPerformance();

        if (experience == null || performance == null)
        {
            Debug.LogError(
                "Unable to calculate daily rewards."
            );

            return;
        }


        // Award experience once.

        LevelUpResult levelUp =
            shopProgressionManager.AwardDailyExperience(
                experience
            );

        if (levelUp == null)
        {
            Debug.LogError(
                "Unable to award daily experience."
            );

            return;
        }


        // Prepare the completed day report.

        currentDayResult = new DayResult
        {
            dayNumber = stats.dayNumber,

            dailyStats = stats,

            performanceResult = performance,

            experienceResult = experience,

            levelUpResult = levelUp
        };


        // Pause gameplay.

        previousTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        ChangePhase(DayPhase.DayCompleted);


        // Notify the result UI.

        OnDayCompleted?.Invoke(currentDayResult);


        Debug.Log(
            $"Day {stats.dayNumber} completed. " +
            $"Earned {experience.totalXP} XP."
        );
    }

    public void ContinueToNextDay()
    {
        if (currentPhase != DayPhase.DayCompleted)
            return;

        if (gameManager == null)
            return;


        // Restore normal gameplay.

        Time.timeScale = previousTimeScale;


        // Increment the day.

        gameManager.AddToDayCounter();


        // Start the next day.

        StartNewDay();
    }
    // ==================== TIME INFORMATION ====================

    public int GetHour()
    {
        return Mathf.FloorToInt(currentTime / 60f);
    }


    public int GetMinute()
    {
        return Mathf.FloorToInt(currentTime) % 60;
    }


    public int GetTotalMinutes()
    {
        return Mathf.FloorToInt(currentTime);
    }


    public string GetFormattedTime()
    {
        int hour = GetHour();

        int minute = GetMinute();

        string period = hour >= 12 ? "PM" : "AM";

        int displayHour = hour % 12;

        if (displayHour == 0)
        {
            displayHour = 12;
        }

        return $"{displayHour}:{minute:00} {period}";
    }


    // ==================== CALENDAR ====================

    public DayOfWeek GetDayOfWeek()
    {
        int day = gameManager != null
            ? gameManager.GetCurrentDay()
            : 1;

        int dayIndex = (Mathf.Max(1, day) - 1) % 7;

        return (DayOfWeek)((dayIndex + 1) % 7);
    }


    // ==================== PHASE INFORMATION ====================

    public DayPhase GetCurrentPhase()
    {
        return currentPhase;
    }


    public bool IsStoreOpen()
    {
        return currentPhase == DayPhase.StoreOpen;
    }


    public bool CanReceiveDeliveries()
    {
        return currentPhase == DayPhase.Preparation ||
               currentPhase == DayPhase.StoreOpen;
    }


    public bool IsClosing()
    {
        return currentPhase == DayPhase.Closing;
    }

    // ==================== DEBUG ====================

    public void DebugEndDay()
    {
        if (!enableDebugEndDay)
            return;

        if (currentPhase == DayPhase.Closing ||
            currentPhase == DayPhase.DayCompleted)
        {
            return;
        }

        currentTime = storeCloseHour * 60f;

        previousMinute = Mathf.FloorToInt(currentTime);

        ChangePhase(DayPhase.Closing);

        OnTimeChanged?.Invoke();
    }

    public DayResult GetCurrentDayResult()
    {
        return currentDayResult;
    }


    public bool IsDayCompleted()
    {
        return currentPhase == DayPhase.DayCompleted;
    }
}