using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SortingBin : MonoBehaviour, IInteractable
{
    [SerializeField] private string wasteBinName;
    [SerializeField] private WasteType typeOfWasteItAccept;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private TextMeshPro sortedWasteCountText;
    [SerializeField] private TextMeshPro wasteBinNameText;

    [SerializeField] private WasteManager wasteManager;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private SortedWasteInventory sortedWasteInventory;

    [SerializeField] private float sortingDistance = 1.5f;
    [SerializeField] private bool isMouseHovering;

    [SerializeField] private Animator binAnim;

    [Header("Waste Rejection Settings")]
    [SerializeField] private Transform ejectionPoint;

    [SerializeField] private float ejectionDistance = 0.7f;

    [SerializeField] private float rejectionCooldown = 0.5f;

    [SerializeField] private float landingClearance = 0.15f;

    [SerializeField] private LayerMask obstacleLayer;

    private float nextSortingTime;

    public void Awake()
    {
        sortedWasteInventory = GameObject.Find("InventoryManager").GetComponent<SortedWasteInventory>();
        binAnim = GetComponentInChildren<Animator>();

        gameManager = FindAnyObjectByType<GameManager>();


    }

    private void OnMouseEnter()
    {
        isMouseHovering = true;


    }

    private void OnMouseExit()
    {
        isMouseHovering = false;
    }
    private void Update()
    {
        bool shouldOpenBin = IsCloseToBin() && isMouseHovering;
        binAnim.SetBool("isLidOpen", shouldOpenBin);
    }


    public void Interact(PlayerInventory playerInventory)
    {
        this.playerInventory = playerInventory;
        WastePickUp topWaste = playerInventory.GetTopWaste();

        if (topWaste == null)
        {
            FeedbackEvents.ShowFeedback(
                "No waste to sort!"
            );

            return;
        }

        TrySortTheTrash(topWaste);
    }

    private void OnEnable()
    {

        WasteEvents.OnWasteStockChanged += HandleWasteStockChanged;

    }

    private void OnDisable()
    {
        WasteEvents.OnWasteStockChanged -= HandleWasteStockChanged;
    }


    private void HandleWasteStockChanged(WasteType wasteType)
    {
        if (wasteType == typeOfWasteItAccept)
        {
            UpdateCountText();
        }
    }


    private void Start()
    {
        wasteManager = FindAnyObjectByType<WasteManager>();
        wasteBinNameText.text = wasteBinName;

        if (wasteManager == null)
        {
            Debug.LogError("WasteManager not found in the scene.");
        }
    }


    public void TrySortTheTrash(WastePickUp wasteToSort)
    {
        if (Time.time < nextSortingTime)
            return;

        string feedback = "";



        if (!IsCloseToBin())
        {
            feedback = "Not close enough to the bin";
            Debug.Log(feedback);
            FeedbackEvents.ShowFeedback(feedback);
            return;
        }

        if (wasteToSort == null)
        {
            feedback = "Nothing to sort";
            Debug.Log(feedback);
            FeedbackEvents.ShowFeedback(feedback);
            return;
        }

        WasteData wasteData = wasteToSort.GetWasteData();

        if (wasteData == null)
        {
            feedback = "Invalid waste data";
            Debug.LogWarning(feedback);
            FeedbackEvents.ShowFeedback(feedback);
            return;
        }

        if (typeOfWasteItAccept == wasteData.wasteType)
        {
            if (!playerInventory.RemoveFromCarriedWaste(wasteToSort))
            {
                feedback = "Failed to remove waste from inventory";
                Debug.LogWarning(feedback);
                FeedbackEvents.ShowFeedback(feedback);
                return;
            }

            wasteManager.RemoveFromActiveWaste(wasteToSort);

            WasteEvents.AnnounceWasteSorted(wasteData);

            feedback = $"Correct! +{wasteData.wasteValue}";
            Debug.Log(feedback);
            FeedbackEvents.ShowFeedback(feedback);

            Destroy(wasteToSort.gameObject);
        }
        else
        {
            RejectWaste(wasteToSort, wasteData);
        }
    }

    private void RejectWaste(
    WastePickUp wasteToReject,
    WasteData wasteData)
    {
        nextSortingTime =
            Time.time + rejectionCooldown;


        WasteEvents.AnnounceWasteSortedIncorrectly(
            wasteData
        );


        Vector3 startPosition = ejectionPoint != null
            ? ejectionPoint.position
            : transform.position;


        if (TryGetEjectionLandingPosition(
            out Vector3 landingPosition))
        {
            if (playerInventory.RemoveFromCarriedWaste(
                wasteToReject))
            {
                wasteToReject.EjectWaste(
                    startPosition,
                    landingPosition
                );
            }
        }


        FeedbackEvents.ShowFeedback(
            $"Wrong bin! {wasteData.wasteName} " +
            $"belongs in the {wasteData.wasteType} bin."
        );
    }

    private bool TryGetEjectionLandingPosition(
    out Vector3 landingPosition)
    {
        landingPosition = Vector3.zero;

        Vector2 direction =
            playerInventory.transform.position -
            transform.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.down;
        }

        direction.Normalize();


        float[] angles =
        {
        0f,
        45f,
        -45f,
        90f,
        -90f
    };

        foreach (float angle in angles)
        {
            Vector2 rotatedDirection =
                Quaternion.Euler(0f, 0f, angle) *
                direction;


            Vector2 candidatePosition =
                (Vector2)transform.position +
                rotatedDirection * ejectionDistance;


            bool hitsObstacle = Physics2D.OverlapCircle(
                candidatePosition,
                landingClearance,
                obstacleLayer
            ) != null;


            if (hitsObstacle)
                continue;


            landingPosition = new Vector3(
                candidatePosition.x,
                candidatePosition.y,
                transform.position.z
            );

            return true;
        }

        return false;
    }


    void UpdateCountText()
    {
        if (sortedWasteInventory == null)
        {
            Debug.LogWarning(
                "Sorted Waste Inventory not connected"
            );

            return;
        }



        if (sortedWasteCountText == null) return;


        int sortedCount = sortedWasteInventory.GetTotalSortedValueByType(typeOfWasteItAccept);
        sortedWasteCountText.text = sortedCount.ToString();
        Debug.Log("Updated sorted count text for " + typeOfWasteItAccept.ToString() + " bin: " + sortedCount);




    }

    private bool IsCloseToBin()
    {

        if (playerInventory == null)
        {
            Debug.LogError("Player Inventory is not assigned in SortingBin");
            return false;
        }

        return Vector2.Distance(playerInventory.transform.position, transform.position) < sortingDistance;
    }

}
