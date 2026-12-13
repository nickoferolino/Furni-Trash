using UnityEngine;
using UnityEngine.InputSystem;

public class WasteDeliveryManager : MonoBehaviour
{
    [Header("Truck Settings")]
    [SerializeField] private DumpTruck dumpTruckPrefab;
    [SerializeField] private Transform truckSpawnPoint;

    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private WasteSpawner wasteSpawner;

    [Header("Delivery Areas")]
    [SerializeField] private WasteDumpArea[] dumpAreas;

    [Header("Delivery Settings")]
    [SerializeField, Min(1)]
    private int minWastePerDelivery = 10;

    [SerializeField, Min(1)]
    private int maxWastePerDelivery = 15;

    [Header("Testing")]
    [SerializeField] private bool enableDebugSpawn = true;

    [Header("Runtime Information")]
    [SerializeField] private DumpTruck activeTruck;


    private void Update()
    {
        if (!enableDebugSpawn)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TryStartDelivery();
        }
    }


    public bool TryStartDelivery()
    {
        if (activeTruck != null)
        {
            Debug.Log("A delivery is already in progress.");

            return false;
        }


        if (dumpTruckPrefab == null ||
            truckSpawnPoint == null ||
            playerInventory == null ||
            wasteSpawner == null)
        {
            Debug.LogWarning(
                "Delivery references are missing."
            );

            return false;
        }


        int deliveryQuantity = Random.Range(
            minWastePerDelivery,
            Mathf.Max(
                minWastePerDelivery,
                maxWastePerDelivery
            ) + 1
        );


        WasteDumpArea selectedArea =
            GetAvailableDumpArea(deliveryQuantity);


        if (selectedArea == null)
        {
            FeedbackEvents.ShowFeedback(
                "Not enough space for waste delivery!"
            );

            return false;
        }


        activeTruck = Instantiate(
            dumpTruckPrefab,
            truckSpawnPoint.position,
            truckSpawnPoint.rotation
        );


        activeTruck.OnDeliveryFinished +=
            HandleDeliveryFinished;


        activeTruck.Initialize(
            selectedArea,
            truckSpawnPoint,
            playerInventory,
            wasteSpawner,
            deliveryQuantity
        );


        return true;
    }


    private WasteDumpArea GetAvailableDumpArea(
        int requiredCapacity)
    {
        if (dumpAreas == null)
            return null;


        foreach (WasteDumpArea area in dumpAreas)
        {
            if (area == null ||
                !area.IsUnlocked() ||
                area.GetParkingPoint() == null ||
                area.GetDumpBounds() == null)
            {
                continue;
            }


            if (area.GetAvailableCapacity() >=
                requiredCapacity)
            {
                return area;
            }
        }

        return null;
    }


    private void HandleDeliveryFinished(DumpTruck truck)
    {
        truck.OnDeliveryFinished -=
            HandleDeliveryFinished;


        if (activeTruck == truck)
        {
            activeTruck = null;
        }

        Debug.Log("Truck visit finished.");
    }


    public bool IsDeliveryInProgress()
    {
        return activeTruck != null;
    }


    private void OnDestroy()
    {
        if (activeTruck != null)
        {
            activeTruck.OnDeliveryFinished -=
                HandleDeliveryFinished;
        }
    }
}