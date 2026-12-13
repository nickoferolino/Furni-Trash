
using UnityEngine;

public class WasteDeliveryScheduler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DayTimeManager dayTimeManager;

    [SerializeField]
    private WasteDeliveryManager wasteDeliveryManager;

    [Header("Delivery Schedule")]

    [SerializeField]
    private int[] deliveryTimes =
{
    360, // 6:00 AM
    420, // 7:00 AM
    510, // 8:30 AM
    600, // 10:00 AM
    690, // 11:30 AM
    780, // 1:00 PM
    870, // 2:30 PM
    960  // 4:00 PM
};

    [Header("Retry Settings")]
    [SerializeField, Min(0.1f)]
    private float retryInterval = 10f;

    [Header("Runtime Information")]
    [SerializeField] private int nextDeliveryIndex;

    private float retryTimer;


    private void OnEnable()
    {
        dayTimeManager.OnNewDayStarted += ResetSchedule;
    }


    private void OnDisable()
    {
        dayTimeManager.OnNewDayStarted -= ResetSchedule;
    }


    private void Update()
    {
        if (!dayTimeManager.CanReceiveDeliveries())
            return;

        if (deliveryTimes == null ||
            nextDeliveryIndex >= deliveryTimes.Length)
        {
            return;
        }

        retryTimer -= Time.deltaTime;

        if (retryTimer > 0f)
            return;

        CheckDeliverySchedule();
    }


    private void CheckDeliverySchedule()
    {
        int currentTime =
            dayTimeManager.GetTotalMinutes();

        int scheduledTime =
            deliveryTimes[nextDeliveryIndex];

        if (currentTime < scheduledTime)
            return;


        // Skip older deliveries if a newer
        // scheduled delivery is already due.

        while (nextDeliveryIndex + 1 <
               deliveryTimes.Length &&
               currentTime >=
               deliveryTimes[nextDeliveryIndex + 1])
        {
            nextDeliveryIndex++;
        }


        // Only one active truck at a time.

        if (wasteDeliveryManager.IsDeliveryInProgress())
            return;


        // Try dispatching the truck.

        if (wasteDeliveryManager.TryStartDelivery())
        {
            nextDeliveryIndex++;
        }
        else
        {
            // Retry later if the dump area is full.

            retryTimer = retryInterval;
        }
    }


    private void ResetSchedule()
    {
        nextDeliveryIndex = 0;
        retryTimer = 0f;
    }
}
