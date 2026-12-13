
using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [Header("Waste Carry Settings")]
    [SerializeField] private int maxInventorySize = 5;
    [SerializeField] private Transform wastePoint;
    [SerializeField] private float stackSpacing = 0.3f;
    [SerializeField] private int baseSortingOrder = 10;
    [SerializeField] private List<WastePickUp> carriedWaste = new();

    [Header("Furniture Carry Settings")]
    [SerializeField] private FurnitureWorldObject currentFurniture;
    [SerializeField] private Transform furniturePoint;



    public bool CarryFurniture(
    FurnitureWorldObject furnitureToCarry)
    {
        if (furnitureToCarry == null ||
            furniturePoint == null)
        {
            return false;
        }

        if (IsCarryingWaste())
        {
            FeedbackEvents.ShowFeedback("Sort the waste first");
            return false;
        }

        if (IsCarryingFurniture())
        {
            FeedbackEvents.ShowFeedback(
                "Already carrying furniture"
            );

            return false;
        }

        currentFurniture = furnitureToCarry;

        currentFurniture.transform.SetParent(furniturePoint);

        currentFurniture.transform.localPosition = Vector3.zero;

        currentFurniture.SetCarriedState(true);

        FeedbackEvents.ShowFeedback(
            $"Picked up {currentFurniture.name}"
        );

        return true;
    }

    public bool DropFurniture(Vector3 dropPosition)
    {
        if (!IsCarryingFurniture())
        {
            FeedbackEvents.ShowFeedback(
                "Not carrying any furniture."
            );

            return false;
        }

        FurnitureWorldObject furniture = currentFurniture;

        furniture.transform.SetParent(null);

        furniture.transform.position = dropPosition;

        furniture.SetCarriedState(false);

        currentFurniture = null;

        FeedbackEvents.ShowFeedback("Dropped furniture");

        return true;
    }

    public bool TryPlaceFurniture(
    Transform placementPoint,
    out FurnitureWorldObject placedFurniture)
    {
        placedFurniture = null;

        if (!IsCarryingFurniture())
        {
            return false;
        }

        if (placementPoint == null)
        {
            return false;
        }

        placedFurniture = currentFurniture;


        // Move furniture to the display point.

        placedFurniture.transform.SetParent(
            placementPoint
        );

        placedFurniture.transform.localPosition =
            Vector3.zero;

        placedFurniture.transform.localRotation =
            Quaternion.identity;


        // Update its physical state.

        placedFurniture.SetDisplayedState();


        // Clear the player's carried furniture.

        currentFurniture = null;

        return true;
    }


    public bool AddToCarriedWaste(WastePickUp waste)
    {
        if (waste == null || wastePoint == null)
            return false;

        if (carriedWaste.Count >= maxInventorySize)
        {
            Debug.Log("Cannot carry more waste!");
            return false;
        }



        if (IsCarryingFurniture())
        {
            FeedbackEvents.ShowFeedback("Cannot carry waste while carrying furniture");
            return false;
        }

        int stackIndex = carriedWaste.Count;

        carriedWaste.Add(waste);


        // Position the waste

        waste.transform.SetParent(wastePoint);
        waste.transform.localPosition =
            new Vector3(0f, stackIndex * stackSpacing, 0f);

        // Set the rendering order
        SpriteRenderer sr = waste.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.sortingOrder = baseSortingOrder + stackIndex;
        }

        UpdateTopWasteHighlight();

        Debug.Log($"Carrying {carriedWaste.Count}/{maxInventorySize}");

        return true;
    }



    public WastePickUp GetTopWaste()
    {
        if (carriedWaste.Count == 0)
            return null;

        return carriedWaste[carriedWaste.Count - 1];
    }


    public bool RemoveFromCarriedWaste(WastePickUp waste)
    {
        if (waste == null)
            return false;

        if (!carriedWaste.Remove(waste))
        {
            Debug.Log("Waste not found in inventory.");
            return false;
        }

        UpdateTopWasteHighlight();

        Debug.Log(
            $"Removed waste. Now carrying " +
            $"{carriedWaste.Count}/{maxInventorySize}"
        );

        return true;
    }

    private void UpdateTopWasteHighlight()
    {
        foreach (WastePickUp waste in carriedWaste)
        {
            waste.UnHighLight();
        }

        WastePickUp topWaste = GetTopWaste();

        if (topWaste != null)
        {
            topWaste.HighLight();
        }
    }


    public bool IsCarryingWaste()
    {
        return carriedWaste.Count > 0;
    }

    public bool IsCarryingFurniture()
    {
        return currentFurniture != null;
    }

    public FurnitureWorldObject GetCurrentFurniture()
    {
        return currentFurniture;
    }
}
