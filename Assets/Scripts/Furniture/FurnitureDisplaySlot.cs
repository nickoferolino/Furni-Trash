
using System;
using UnityEngine;

public class FurnitureDisplaySlot :
    MonoBehaviour, IInteractable
{
    [Header("Display Settings")]
    [SerializeField] private Transform placementPoint;
    [SerializeField] private Transform customerBrowsePoint;
    [SerializeField] private float interactionRange = 1.5f;

    [Header("Current Furniture")]
    [SerializeField]
    private FurnitureWorldObject displayedFurniture;

    [Header("Customer Information")]
    [SerializeField] private Customer browsingCustomer;
    [SerializeField] private Customer reservedBy;
    [SerializeField] private bool isReservationConfirmed;

    public event Action OnReservationChanged;


    // ==================== PLAYER INTERACTION ====================

    public void Interact(PlayerInventory playerInventory)
    {
        if (playerInventory == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            playerInventory.transform.position
        );

        if (distance > interactionRange)
        {
            FeedbackEvents.ShowFeedback("Too far!");
            return;
        }

        if (playerInventory.IsCarryingFurniture())
        {
            TryPlaceFurniture(playerInventory);
            return;
        }

        if (IsOccupied())
        {
            TryCollectFurniture(playerInventory);
            return;
        }

        FeedbackEvents.ShowFeedback("No furniture to collect.");
    }


    private void TryPlaceFurniture(
        PlayerInventory playerInventory)
    {
        if (IsOccupied())
        {
            FeedbackEvents.ShowFeedback(
                "Display slot is occupied."
            );

            return;
        }

        if (playerInventory.TryPlaceFurniture(
            placementPoint,
            out FurnitureWorldObject furniture))
        {
            displayedFurniture = furniture;

            FeedbackEvents.ShowFeedback(
                $"Displayed {furniture.name}!"
            );
        }
    }


    private void TryCollectFurniture(
        PlayerInventory playerInventory)
    {
        if (!IsOccupied())
            return;

        if (IsReservationConfirmed())
        {
            FeedbackEvents.ShowFeedback(
                "Furniture is reserved!"
            );

            return;
        }

        if (HasCustomerInterest())
        {
            FeedbackEvents.ShowFeedback(
                "A customer is interested in this furniture!"
            );

            return;
        }

        if (playerInventory.CarryFurniture(displayedFurniture))
        {
            displayedFurniture = null;
            browsingCustomer = null;
        }
    }


    // ==================== DISPLAY INFORMATION ====================

    public bool IsOccupied()
    {
        return displayedFurniture != null;
    }


    public bool IsReserved()
    {
        return reservedBy != null;
    }


    public bool IsReservationConfirmed()
    {
        return IsOccupied() &&
               IsReserved() &&
               isReservationConfirmed;
    }


    public bool HasCustomerInterest()
    {
        return browsingCustomer != null ||
               reservedBy != null;
    }


    public FurnitureWorldObject GetDisplayedFurniture()
    {
        return displayedFurniture;
    }


    public Transform GetCustomerBrowsePoint()
    {
        return customerBrowsePoint;
    }


    // ==================== BROWSING ====================

    public bool IsAvailableForBrowsing()
    {
        return IsOccupied() &&
               !HasCustomerInterest() &&
               customerBrowsePoint != null;
    }


    public bool TryStartBrowsing(Customer customer)
    {
        if (customer == null ||
            !IsAvailableForBrowsing())
        {
            return false;
        }

        browsingCustomer = customer;

        return true;
    }


    public bool IsBeingBrowsedBy(Customer customer)
    {
        return customer != null &&
               browsingCustomer == customer &&
               IsOccupied();
    }


    // ==================== RESERVATION ====================

    public bool TryReserveFurniture(Customer customer)
    {
        if (customer == null ||
            !IsOccupied() ||
            IsReserved() ||
            browsingCustomer != customer)
        {
            return false;
        }

        reservedBy = customer;
        browsingCustomer = null;

        isReservationConfirmed = false;

        OnReservationChanged?.Invoke();

        return true;
    }


    public bool ConfirmReservation(Customer customer)
    {
        if (!IsReservedBy(customer))
            return false;

        if (isReservationConfirmed)
            return true;

        isReservationConfirmed = true;

        OnReservationChanged?.Invoke();

        return true;
    }


    public bool IsReservedBy(Customer customer)
    {
        return customer != null &&
               reservedBy == customer &&
               IsOccupied();
    }


    public void ReleaseCustomer(Customer customer)
    {
        if (customer == null)
            return;

        if (browsingCustomer == customer)
        {
            browsingCustomer = null;
        }

        if (reservedBy == customer)
        {
            reservedBy = null;
            isReservationConfirmed = false;

            OnReservationChanged?.Invoke();
        }
    }


    // ==================== SELLING ====================

    public bool TrySellFurniture(
        Customer customer,
        out FurnitureData soldFurniture)
    {
        soldFurniture = null;

        if (!IsReservedBy(customer) ||
            !IsReservationConfirmed())
        {
            return false;
        }

        FurnitureData furnitureData =
            displayedFurniture.GetFurnitureData();

        if (furnitureData == null ||
            furnitureData.sellingPrice < 0)
        {
            return false;
        }

        soldFurniture = furnitureData;

        FurnitureWorldObject furniture =
            displayedFurniture;

        displayedFurniture = null;
        reservedBy = null;
        browsingCustomer = null;

        isReservationConfirmed = false;

        furniture.gameObject.SetActive(false);

        Destroy(furniture.gameObject);

        OnReservationChanged?.Invoke();

        return true;
    }
}
