
using System.Collections.Generic;
using UnityEngine;

public class CheckoutCounter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Checkout Positions")]
    [SerializeField] private Transform cashierPoint;

    [SerializeField]
    private List<Transform> queuePoints = new();

    [Header("Checkout Settings")]
    [SerializeField] private float cashierRange = 0.5f;

    [SerializeField, Min(0.1f)]
    private float paymentDuration = 3f;

    [Header("Customer Queues")]
    [SerializeField]
    private List<Customer> customerQueue = new();

    [SerializeField]
    private List<Customer> customersWaitingForQueue = new();

    private Customer customerBeingServed;

    private float paymentProgress;


    // ==================== PAYMENT PROCESS ====================

    private void Update()
    {
        customerQueue.RemoveAll(
            customer => customer == null
        );

        customersWaitingForQueue.RemoveAll(
            customer => customer == null
        );

        if (customerQueue.Count == 0)
        {
            ResetPaymentProgress();
            customerBeingServed = null;
            return;
        }

        Customer currentCustomer = customerQueue[0];

        if (customerBeingServed != currentCustomer)
        {
            ResetPaymentProgress();

            customerBeingServed = currentCustomer;
        }

        if (!currentCustomer.IsReadyForPayment())
        {
            ResetPaymentProgress();
            return;
        }

        if (!IsPlayerAtCashier())
        {
            ResetPaymentProgress();
            return;
        }

        paymentProgress = Mathf.Min(
            paymentProgress + Time.deltaTime,
            paymentDuration
        );

        if (paymentProgress >= paymentDuration)
        {
            CompletePayment(currentCustomer);
        }
    }


    private bool IsPlayerAtCashier()
    {
        if (playerInventory == null ||
            cashierPoint == null)
        {
            return false;
        }

        float distance = Vector2.Distance(
            playerInventory.transform.position,
            cashierPoint.position
        );

        return distance <= cashierRange;
    }


    private void ResetPaymentProgress()
    {
        paymentProgress = 0f;
    }


    // ==================== QUEUE MANAGEMENT ====================

    public bool TryJoinQueue(Customer customer)
    {
        if (customer == null)
            return false;

        customerQueue.RemoveAll(c => c == null);

        customersWaitingForQueue.RemoveAll(
            c => c == null
        );

        // Already occupying a checkout position.

        if (customerQueue.Contains(customer))
            return true;

        // Register the customer in the waiting list.

        if (!customersWaitingForQueue.Contains(customer))
        {
            customersWaitingForQueue.Add(customer);
        }

        // Checkout is currently full.

        if (IsQueueFull())
            return false;

        // Only the first waiting customer can join.

        if (customersWaitingForQueue[0] != customer)
            return false;

        // Transfer from waiting list to checkout queue.

        customersWaitingForQueue.RemoveAt(0);

        customerQueue.Add(customer);

        return true;
    }


    public bool IsQueueFull()
    {
        return customerQueue.Count >= queuePoints.Count;
    }


    public Transform GetQueuePoint(Customer customer)
    {
        int index = customerQueue.IndexOf(customer);

        if (index < 0 || index >= queuePoints.Count)
            return null;

        return queuePoints[index];
    }


    public void RemoveCustomer(Customer customer)
    {
        // Remove from the waiting list if necessary.

        customersWaitingForQueue.Remove(customer);

        int index = customerQueue.IndexOf(customer);

        if (index < 0)
            return;

        customerQueue.RemoveAt(index);

        // Reset payment if the first customer leaves.

        if (index == 0)
        {
            ResetPaymentProgress();
            customerBeingServed = null;
        }
    }


    // ==================== COMPLETE TRANSACTION ====================

    private void CompletePayment(Customer customer)
    {
        ResetPaymentProgress();

        if (!customer.TryPurchaseFurniture(
            out FurnitureData furniture))
        {
            RemoveCustomer(customer);

            customer.LeaveShop();

            return;
        }

        int sellingPrice = furniture.sellingPrice;

        RemoveCustomer(customer);

        customer.CompletePurchase();

        SellingEvents.AnnounceFurnitureSold(
            furniture,
            sellingPrice
        );

        FeedbackEvents.ShowFeedback(
            $"Sold {furniture.furnitureName}! " +
            $"+{sellingPrice} coins"
        );
    }


    // ==================== UI INFORMATION ====================

    public bool HasCustomerReadyForPayment()
    {
        if (customerQueue.Count == 0)
            return false;

        Customer customer = customerQueue[0];

        return customer != null &&
               customer.IsReadyForPayment();
    }


    public bool IsProcessingPayment()
    {
        return HasCustomerReadyForPayment() &&
               IsPlayerAtCashier() &&
               paymentProgress > 0f;
    }


    public float GetPaymentProgress()
    {
        if (paymentDuration <= 0f)
            return 0f;

        return Mathf.Clamp01(
            paymentProgress / paymentDuration
        );
    }


    public int GetQueueCount()
    {
        return customerQueue.Count;
    }


    public int GetWaitingCustomerCount()
    {
        return customersWaitingForQueue.Count;
    }


    public int GetQueueCapacity()
    {
        return queuePoints.Count;
    }
}
