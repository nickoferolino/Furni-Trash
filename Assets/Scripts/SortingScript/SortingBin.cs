using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SortingBin : MonoBehaviour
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
            feedback = "Wrong bin for this waste type";
            Debug.Log(feedback);
            FeedbackEvents.ShowFeedback(feedback);
        }
    }



    void UpdateCountText()
    {
        if(sortedWasteInventory == null)
        {
            Debug.Log("Sorted Waste Inventory not connected to Sorting Bin");
        }



        if (sortedWasteCountText == null) return;


        int sortedCount = sortedWasteInventory.GetTotalSortedValueByType(typeOfWasteItAccept);
        sortedWasteCountText.text = sortedCount.ToString();
        Debug.Log("Updated sorted count text for " + typeOfWasteItAccept.ToString() + " bin: " + sortedCount);




    }

    private bool IsCloseToBin()
    {

        if(playerInventory == null)
        {
            Debug.LogError("Player Inventory is not assigned in SortingBin");
            return false;
        }

        return Vector2.Distance(playerInventory.transform.position, transform.position) < sortingDistance;
    }

}
