
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DumpTruck : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float reverseSpeed = 2f;
    [SerializeField] private float forwardSpeed = 4f;
    [SerializeField] private float stoppingDistance = 0.01f;

    [Header("Assistance Settings")]
    [SerializeField] private Transform assistancePoint;
    [SerializeField] private float assistanceRange = 1.2f;

    [SerializeField, Min(0.1f)]
    private float assistanceDuration = 2f;

    [SerializeField, Min(0.1f)]
    private float patienceDuration = 60f;

    [Header("Unloading Settings")]
    [SerializeField, Min(0.1f)]
    private float unloadingDuration = 3f;


    [Header("Runtime Information")]
    [SerializeField] private DumpTruckState currentState;

    [SerializeField] private float assistanceTimer;
    [SerializeField] private float patienceTimer;
    [SerializeField] private float unloadingTimer;

    [Header("Delivery Statistics")]
    [SerializeField] private bool hasRecordedArrival;

    [SerializeField] private bool hasRecordedOutcome;
    private Rigidbody2D rb;

    private WasteDumpArea assignedDumpArea;
    private PlayerInventory playerInventory;

    private Transform exitPoint;

    private bool initialized;

    public event Action<DumpTruck> OnDeliveryFinished;

    [SerializeField] private int deliveryQuantity;
    [SerializeField] private int wasteDelivered;
    [SerializeField] private int spawnAttemptsCompleted;

    private WasteSpawner wasteSpawner;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    public void Initialize(
        WasteDumpArea dumpArea,
        Transform truckExitPoint,
        PlayerInventory player,
        WasteSpawner spawner,
        int quantity)
    {
        assignedDumpArea = dumpArea;
        exitPoint = truckExitPoint;
        playerInventory = player;

        wasteSpawner = spawner;
        deliveryQuantity = Mathf.Max(0, quantity);

        wasteDelivered = 0;
        spawnAttemptsCompleted = 0;

        hasRecordedArrival = false;

        hasRecordedOutcome = false;

        initialized = true;

        ChangeState(DumpTruckState.Arriving);
    }
    // ==================== DELIVERY STATISTICS ====================

    private void RecordTruckArrival()
    {
        if (hasRecordedArrival)
            return;

        hasRecordedArrival = true;

        DeliveryEvents.AnnounceTruckArrived();
    }


    private void RecordSuccessfulDelivery()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        DeliveryEvents.AnnounceDeliverySucceeded(
            wasteDelivered
        );
    }


    private void RecordMissedDelivery()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        DeliveryEvents.AnnounceDeliveryMissed();
    }


    private void RecordFailedDelivery()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        DeliveryEvents.AnnounceDeliveryFailed();
    }

    // ==================== MOVEMENT ====================

    private void FixedUpdate()
    {
        if (!initialized)
            return;

        switch (currentState)
        {
            case DumpTruckState.Arriving:

                if (MoveTowards(
                    assignedDumpArea.GetParkingPoint().position,
                    reverseSpeed))
                {
                    ChangeState(
                        DumpTruckState.WaitingForAssistance
                    );
                }

                break;


            case DumpTruckState.Departing:

                if (MoveTowards(
                    exitPoint.position,
                    forwardSpeed))
                {
                    FinishDelivery();
                }

                break;
        }
    }


    private bool MoveTowards(
        Vector2 targetPosition,
        float speed)
    {
        float distance = Vector2.Distance(
            rb.position,
            targetPosition
        );

        if (distance <= stoppingDistance)
            return true;

        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            targetPosition,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);

        return false;
    }


    // ==================== UPDATE ====================

    private void Update()
    {
        if (!initialized)
            return;

        switch (currentState)
        {
            case DumpTruckState.WaitingForAssistance:

                HandleWaitingForAssistance();

                break;


            case DumpTruckState.Unloading:

                HandleUnloading();

                break;
        }
    }


    // ==================== STATES ====================

    private void ChangeState(DumpTruckState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case DumpTruckState.WaitingForAssistance:

                patienceTimer = patienceDuration;
                assistanceTimer = 0f;

                RecordTruckArrival(); // NEW

                Debug.Log("Truck waiting for assistance.");

                break;


            case DumpTruckState.Unloading:

                unloadingTimer = 0f;

                wasteDelivered = 0;

                spawnAttemptsCompleted = 0;

                Debug.Log(
                    $"Truck unloading {deliveryQuantity} waste pieces."
                );

                break;
        }
    }


    // ==================== ASSISTANCE ====================

    private void HandleWaitingForAssistance()
    {
        patienceTimer = Mathf.Max(
            0f,
            patienceTimer - Time.deltaTime
        );

        if (patienceTimer <= 0f)
        {
            RecordMissedDelivery(); // NEW

            FeedbackEvents.ShowFeedback(
                "The waste truck left without unloading!"
            );

            ChangeState(DumpTruckState.Departing);

            return;
        }


        if (!IsPlayerNearby())
        {
            assistanceTimer = 0f;

            return;
        }


        assistanceTimer = Mathf.Min(
            assistanceTimer + Time.deltaTime,
            assistanceDuration
        );

        if (assistanceTimer >= assistanceDuration)
        {
            ChangeState(DumpTruckState.Unloading);
        }
    }

    private bool IsPlayerNearby()
    {
        if (playerInventory == null ||
            assistancePoint == null)
        {
            return false;
        }

        float distance = Vector2.Distance(
            playerInventory.transform.position,
            assistancePoint.position
        );

        return distance <= assistanceRange;
    }


    // ==================== UNLOADING ====================

    private void HandleUnloading()
    {
        unloadingTimer = Mathf.Min(
            unloadingTimer + Time.deltaTime,
            unloadingDuration
        );

        float progress = GetUnloadingProgress();

        int targetSpawnCount = Mathf.FloorToInt(
            deliveryQuantity * progress
        );


        while (spawnAttemptsCompleted < targetSpawnCount)
        {
            spawnAttemptsCompleted++;

            if (wasteSpawner.TrySpawnRandomWaste(
                assignedDumpArea))
            {
                wasteDelivered++;
            }
        }


        if (unloadingTimer >= unloadingDuration)
        {
            if (wasteDelivered > 0)
            {
                RecordSuccessfulDelivery();

                FeedbackEvents.ShowFeedback(
                    $"Delivered {wasteDelivered} waste pieces!"
                );
            }
            else
            {
                RecordFailedDelivery();

                FeedbackEvents.ShowFeedback(
                    "Unable to unload waste!"
                );
            }

            ChangeState(DumpTruckState.Departing);
        }
    }


    // ==================== FINISH DELIVERY ====================

    private void FinishDelivery()
    {
        initialized = false;

        OnDeliveryFinished?.Invoke(this);

        Destroy(gameObject);
    }


    // ==================== UI INFORMATION ====================

    public DumpTruckState GetCurrentState()
    {
        return currentState;
    }


    public bool IsWaitingForAssistance()
    {
        return initialized &&
               currentState ==
               DumpTruckState.WaitingForAssistance;
    }


    public bool IsBeingAssisted()
    {
        return IsWaitingForAssistance() &&
               IsPlayerNearby();
    }


    public bool IsUnloading()
    {
        return initialized &&
               currentState == DumpTruckState.Unloading;
    }


    public float GetAssistanceProgress()
    {
        if (assistanceDuration <= 0f)
            return 0f;

        return Mathf.Clamp01(
            assistanceTimer / assistanceDuration
        );
    }


    public float GetPatienceProgress()
    {
        if (patienceDuration <= 0f)
            return 0f;

        return Mathf.Clamp01(
            patienceTimer / patienceDuration
        );
    }


    public float GetUnloadingProgress()
    {
        if (unloadingDuration <= 0f)
            return 0f;

        return Mathf.Clamp01(
            unloadingTimer / unloadingDuration
        );
    }


    // ==================== DEBUG ====================

    private void OnDrawGizmosSelected()
    {
        if (assistancePoint == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            assistancePoint.position,
            assistanceRange
        );
    }
}
