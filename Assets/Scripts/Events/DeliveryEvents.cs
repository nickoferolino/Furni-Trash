using System;

public static class DeliveryEvents
{
    public static event Action OnTruckArrived;

    public static event Action<int> OnDeliverySucceeded;

    public static event Action OnDeliveryMissed;

    public static event Action OnDeliveryFailed;


    public static void AnnounceTruckArrived()
    {
        OnTruckArrived?.Invoke();
    }


    public static void AnnounceDeliverySucceeded(
        int wasteDelivered)
    {
        OnDeliverySucceeded?.Invoke(wasteDelivered);
    }


    public static void AnnounceDeliveryMissed()
    {
        OnDeliveryMissed?.Invoke();
    }


    public static void AnnounceDeliveryFailed()
    {
        OnDeliveryFailed?.Invoke();
    }
}