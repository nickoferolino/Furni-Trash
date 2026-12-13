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

    [Header("Runtime Information")]
    [SerializeField] private float currentTime;
    [SerializeField] private DayPhase currentPhase;
    [SerializeField] private bool openedEarly;
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugEndDay = true;


    public event Action OnTimeChanged;
    public event Action<DayPhase> OnPhaseChanged;
    public event Action OnNewDayStarted;

    private int previousMinute;


    private void Start()
    {
        StartNewDay();
    }


    private void Update()
    {
        if (currentPhase == DayPhase.Closing)
        {
            HandleClosing();
            return;
        }

        UpdateClock();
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
        {
            return;
        }

        if (customerSpawner.HasActiveCustomers())
        {
            return;
        }

        gameManager.AddToDayCounter();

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

        if (currentPhase == DayPhase.Closing)
            return;

        currentTime = storeCloseHour * 60f;

        previousMinute = Mathf.FloorToInt(currentTime);

        ChangePhase(DayPhase.Closing);

        OnTimeChanged?.Invoke();
    }
}