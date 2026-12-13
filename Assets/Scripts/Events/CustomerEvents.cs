using System;

public static class CustomerEvents
{
    public static event Action OnCustomerArrived;

    public static event Action OnCustomerPurchased;

    public static event Action OnCustomerMissed;

    public static event Action OnCustomerLeftWithoutPurchase;


    public static void AnnounceCustomerArrived()
    {
        OnCustomerArrived?.Invoke();
    }


    public static void AnnounceCustomerPurchased()
    {
        OnCustomerPurchased?.Invoke();
    }


    public static void AnnounceCustomerMissed()
    {
        OnCustomerMissed?.Invoke();
    }


    public static void AnnounceCustomerLeftWithoutPurchase()
    {
        OnCustomerLeftWithoutPurchase?.Invoke();
    }
}