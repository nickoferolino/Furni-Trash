
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CustomerMovement))]
public class Customer : MonoBehaviour
{
    [Header("Browsing Settings")]
    [SerializeField] private float minBrowseTime = 3f;
    [SerializeField] private float maxBrowseTime = 5f;

    [Header("Assistance Settings")]
    [SerializeField, Min(0.1f)]
    private float patienceDuration = 25f;

    [SerializeField, Min(0.1f)]
    private float assistanceDuration = 1f;

    [SerializeField] private float assistanceRange = 1.2f;

    [Header("Queue Waiting Settings")]
    [SerializeField, Min(0.1f)]
    private float queueWaitingDuration = 20f;

    [Header("Checkout Settings")]
    [SerializeField, Min(0.1f)]
    private float checkoutPatienceDuration = 30f;

    [Header("Current State")]
    [SerializeField] private CustomerState currentState;

    [Header("Customer Statistics")]
    [SerializeField] private bool hasRecordedOutcome;

    [Header("Runtime Information")]
    [SerializeField] private FurnitureDisplaySlot selectedDisplay;

    [SerializeField] private float browseTimer;
    [SerializeField] private float patienceTimer;
    [SerializeField] private float assistanceTimer;
    [SerializeField] private float queueWaitingTimer;
    [SerializeField] private float checkoutPatienceTimer;

    private CustomerMovement movement;

    private ShopManager shopManager;
    private CheckoutCounter checkoutCounter;
    private PlayerInventory playerInventory;

    private Transform entrancePoint;
    private Transform aislePoint;

    private Transform currentQueuePoint;

    private bool initialized;
    private bool checkoutPatienceStarted;
    private bool exitingThroughAisle;

    private readonly HashSet<FurnitureDisplaySlot>
    unreachableDisplays = new();

    // ==================== INITIALIZATION ====================

    private void Awake()
    {
        movement = GetComponent<CustomerMovement>();
    }


    public void Initialize(
        ShopManager shop,
        CheckoutCounter checkout,
        PlayerInventory player,
        Transform entrance,
        Transform aisle)
    {
        shopManager = shop;
        checkoutCounter = checkout;
        playerInventory = player;
        hasRecordedOutcome = false;
        entrancePoint = entrance;
        aislePoint = aisle;

        initialized = true;

        ChangeState(CustomerState.Entering);
    }


    // ==================== UNITY UPDATE ====================

    private void Update()
    {
        if (!initialized)
            return;


        // Check for movement failure first.

        if (movement.HasFailed())
        {
            HandleMovementFailure();
            return;
        }


        switch (currentState)
        {
            case CustomerState.Entering:

                HandleEntering();
                break;

            case CustomerState.WalkingToDisplay:

                HandleWalkingToDisplay();
                break;

            case CustomerState.Browsing:

                HandleBrowsing();
                break;

            case CustomerState.WaitingForAssistance:

                HandleWaitingForAssistance();
                break;

            case CustomerState.WaitingForQueue:

                HandleWaitingForQueue();
                break;

            case CustomerState.WalkingToQueue:
            case CustomerState.WaitingForPayment:

                HandleQueue();
                break;

            case CustomerState.PurchaseCompleted:

                LeaveShop();
                break;

            case CustomerState.Exiting:

                HandleExiting();
                break;
        }
    }
    // ==================== CUSTOMER STATISTICS ====================

    private void RecordSuccessfulPurchase()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        CustomerEvents.AnnounceCustomerPurchased();
    }


    private void RecordMissedCustomer()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        CustomerEvents.AnnounceCustomerMissed();
    }


    private void RecordNeutralDeparture()
    {
        if (hasRecordedOutcome)
            return;

        hasRecordedOutcome = true;

        CustomerEvents.AnnounceCustomerLeftWithoutPurchase();
    }

    // ==================== STATE MANAGEMENT ====================

    private void ChangeState(CustomerState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case CustomerState.Entering:

                movement.SetDestination(
                    aislePoint.position
                );

                break;

            case CustomerState.Browsing:

                browseTimer = Random.Range(
                    minBrowseTime,
                    maxBrowseTime
                );

                break;

            case CustomerState.WaitingForAssistance:

                patienceTimer = patienceDuration;
                assistanceTimer = 0f;

                break;

            case CustomerState.WaitingForQueue:

                queueWaitingTimer =
                    queueWaitingDuration;

                break;
        }
    }


    // ==================== FURNITURE SELECTION ====================

    private void HandleEntering()
    {
        if (!movement.HasArrived())
            return;

        if (!TrySelectFurniture())
        {
            LeaveShop();
        }
    }


    private bool TrySelectFurniture()
    {
        if (!shopManager.TryFindDisplaySlot(
            this,
            out selectedDisplay,
            unreachableDisplays))
        {
            return false;
        }

        Transform browsePoint =
            selectedDisplay.GetCustomerBrowsePoint();

        movement.SetDestination(
            browsePoint.position
        );

        ChangeState(
            CustomerState.WalkingToDisplay
        );

        return true;
    }


    private void FindAlternativeFurniture()
    {
        if (selectedDisplay != null)
        {
            selectedDisplay.ReleaseCustomer(this);
        }

        selectedDisplay = null;


        if (!TrySelectFurniture())
        {
            LeaveShop();
        }
    }

    private void HandleMovementFailure()
    {
        switch (currentState)
        {
            case CustomerState.Entering:

                LeaveShop();

                break;


            case CustomerState.WalkingToDisplay:

                if (selectedDisplay != null)
                {
                    unreachableDisplays.Add(
                        selectedDisplay
                    );
                }

                FindAlternativeFurniture();

                break;


            case CustomerState.WalkingToQueue:

            case CustomerState.WaitingForPayment:

                FeedbackEvents.ShowFeedback(
                    "Customer cannot reach checkout!"
                );

                LeaveShop();

                break;


            case CustomerState.Exiting:

                // Emergency cleanup if the exit
                // itself cannot be reached.

                ReleaseReferences();

                Destroy(gameObject);

                break;


            default:

                LeaveShop();

                break;
        }
    }


    // ==================== WALKING TO FURNITURE ====================

    private void HandleWalkingToDisplay()
    {
        if (selectedDisplay == null ||
            !selectedDisplay.IsBeingBrowsedBy(this))
        {
            FindAlternativeFurniture();
            return;
        }

        if (movement.HasArrived())
        {
            ChangeState(CustomerState.Browsing);
        }
    }


    // ==================== BROWSING ====================

    private void HandleBrowsing()
    {
        if (selectedDisplay == null ||
            !selectedDisplay.IsBeingBrowsedBy(this))
        {
            FindAlternativeFurniture();
            return;
        }

        browseTimer -= Time.deltaTime;

        if (browseTimer > 0f)
            return;

        if (!selectedDisplay.TryReserveFurniture(this))
        {
            FindAlternativeFurniture();
            return;
        }

        ChangeState(
            CustomerState.WaitingForAssistance
        );
    }


    // ==================== ASSISTANCE ====================

    private void HandleWaitingForAssistance()
    {
        if (!HasValidReservation())
        {
            LeaveShop();
            return;
        }

        // Assistance patience.

        patienceTimer = Mathf.Max(
            0f,
            patienceTimer - Time.deltaTime
        );

        if (patienceTimer <= 0f)
        {
            FeedbackEvents.ShowFeedback(
                "A customer lost patience!"
            );

            RecordMissedCustomer();

            LeaveShop();
            return;
        }

        // Interrupted assistance resets progress.

        if (!IsPlayerNearby())
        {
            assistanceTimer = 0f;
            return;
        }

        assistanceTimer = Mathf.Min(
            assistanceTimer + Time.deltaTime,
            assistanceDuration
        );

        if (assistanceTimer < assistanceDuration)
        {
            return;
        }

        CompleteAssistance();
    }


    private bool IsPlayerNearby()
    {
        if (playerInventory == null)
            return false;

        float distance = Vector2.Distance(
            transform.position,
            playerInventory.transform.position
        );

        return distance <= assistanceRange;
    }


    private bool HasValidReservation()
    {
        return selectedDisplay != null &&
               selectedDisplay.IsReservedBy(this);
    }


    private void CompleteAssistance()
    {
        if (!selectedDisplay.ConfirmReservation(this))
        {
            LeaveShop();
            return;
        }

        // Reservation is now confirmed.
        // The RESERVED indicator becomes visible.

        if (checkoutCounter.TryJoinQueue(this))
        {
            BeginWalkingToQueue();
        }
        else
        {
            ChangeState(CustomerState.WaitingForQueue);

            FeedbackEvents.ShowFeedback(
                "Checkout queue is full!"
            );
        }
    }


    // ==================== WAITING FOR QUEUE SPACE ====================
    private void HandleWaitingForQueue()
    {
        if (!HasValidReservation())
        {
            LeaveShop();
            return;
        }

        queueWaitingTimer = Mathf.Max(
            0f,
            queueWaitingTimer - Time.deltaTime
        );

        if (queueWaitingTimer <= 0f)
        {
            FeedbackEvents.ShowFeedback(
                "A customer got tired of waiting!"
            );

            RecordMissedCustomer(); // NEW

            LeaveShop();
            return;
        }

        // Automatically join when a position opens.

        if (checkoutCounter.TryJoinQueue(this))
        {
            BeginWalkingToQueue();
        }
    }


    private void BeginWalkingToQueue()
    {
        currentQueuePoint =
            checkoutCounter.GetQueuePoint(this);

        if (currentQueuePoint == null)
        {
            LeaveShop();
            return;
        }


        checkoutPatienceTimer =
            checkoutPatienceDuration;

        checkoutPatienceStarted = false;


        movement.SetDestination(
            currentQueuePoint.position
        );

        ChangeState(
            CustomerState.WalkingToQueue
        );
    }


    // ==================== CHECKOUT QUEUE ====================

    private void HandleQueue()
    {
        if (!HasValidReservation())
        {
            LeaveShop();
            return;
        }


        // Continue counting down after checkout
        // patience has started.

        if (checkoutPatienceStarted)
        {
            checkoutPatienceTimer = Mathf.Max(
                0f,
                checkoutPatienceTimer - Time.deltaTime
            );


            if (checkoutPatienceTimer <= 0f)
            {
                FeedbackEvents.ShowFeedback(
                    "A customer left the checkout queue!"
                );

                RecordMissedCustomer(); // NEW

                LeaveShop();

                return;
            }
        }


        Transform targetQueuePoint =
            checkoutCounter.GetQueuePoint(this);

        if (targetQueuePoint == null)
        {
            LeaveShop();
            return;
        }


        // The queue has moved forward.

        if (currentQueuePoint != targetQueuePoint)
        {
            currentQueuePoint = targetQueuePoint;

            movement.SetDestination(
                currentQueuePoint.position
            );

            ChangeState(
                CustomerState.WalkingToQueue
            );

            return;
        }


        // Reached the assigned queue position.

        if (movement.HasArrived())
        {
            checkoutPatienceStarted = true;

            if (currentState !=
                CustomerState.WaitingForPayment)
            {
                ChangeState(
                    CustomerState.WaitingForPayment
                );
            }
        }
    }


    // ==================== PAYMENT ====================

    public bool IsReadyForPayment()
    {
        return currentState ==
                   CustomerState.WaitingForPayment &&
               checkoutPatienceStarted &&
               checkoutPatienceTimer > 0f &&
               movement.HasArrived() &&
               currentQueuePoint ==
                   checkoutCounter.GetQueuePoint(this) &&
               HasValidReservation();
    }


    public bool TryPurchaseFurniture(
        out FurnitureData furniture)
    {
        furniture = null;

        if (!IsReadyForPayment())
            return false;

        return selectedDisplay.TrySellFurniture(
            this,
            out furniture
        );
    }


    public void CompletePurchase()
    {
        selectedDisplay = null;

        ChangeState(
            CustomerState.PurchaseCompleted
        );

        RecordSuccessfulPurchase();
    }


    // ==================== LEAVING SHOP ====================

    public void LeaveShop()
    {
        if (currentState == CustomerState.Exiting)
            return;

        // Record a neutral departure if no
        // customer outcome has been recorded.

        if (!hasRecordedOutcome)
        {
            RecordNeutralDeparture();
        }

        ReleaseReferences();

        movement.SetDestination(
            entrancePoint.position
        );

        ChangeState(
            CustomerState.Exiting
        );
    }


    private void HandleExiting()
    {
        if (!movement.HasArrived())
            return;

        Destroy(gameObject);
    }


    private void ReleaseReferences()
    {
        if (selectedDisplay != null)
        {
            selectedDisplay.ReleaseCustomer(this);

            selectedDisplay = null;
        }

        if (checkoutCounter != null)
        {
            checkoutCounter.RemoveCustomer(this);
        }
    }


    private void OnDestroy()
    {
        ReleaseReferences();
    }


    // ==================== UI INFORMATION ====================

    public CustomerState GetCustomerState()
    {
        return currentState;
    }


    public bool IsWaitingForAssistance()
    {
        return currentState ==
               CustomerState.WaitingForAssistance;
    }


    public bool IsBeingAssisted()
    {
        return IsWaitingForAssistance() &&
               IsPlayerNearby();
    }


    public bool IsWaitingForQueue()
    {
        return currentState ==
               CustomerState.WaitingForQueue;
    }


    public bool IsWaitingAtCheckout()
    {
        return checkoutPatienceStarted &&
               (currentState ==
                    CustomerState.WaitingForPayment ||
                currentState ==
                    CustomerState.WalkingToQueue);
    }


    public bool IsAssistanceCompleted()
    {
        return assistanceTimer >= assistanceDuration;
    }


    public bool ShouldShowPatience()
    {
        return IsWaitingForAssistance() ||
               IsWaitingForQueue() ||
               IsWaitingAtCheckout();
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
        if (IsWaitingForAssistance())
        {
            return Mathf.Clamp01(
                patienceTimer / patienceDuration
            );
        }

        if (IsWaitingForQueue())
        {
            return Mathf.Clamp01(
                queueWaitingTimer /
                queueWaitingDuration
            );
        }

        if (IsWaitingAtCheckout())
        {
            return Mathf.Clamp01(
                checkoutPatienceTimer /
                checkoutPatienceDuration
            );
        }

        return 0f;
    }
}
