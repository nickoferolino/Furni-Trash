using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Customer Prefabs")]
    [SerializeField]
    private List<Customer> customerPrefabs = new();

    [Header("Shop References")]
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private CheckoutCounter checkoutCounter;
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Navigation Points")]
    [SerializeField] private Transform entrancePoint;
    [SerializeField] private Transform aislePoint;

    [Header("Spawn Settings")]
    [SerializeField] private int maxCustomers = 3;

    [SerializeField] private float minSpawnInterval = 15f;
    [SerializeField] private float maxSpawnInterval = 25f;

    [Header("Store Schedule")]
    [SerializeField] private DayTimeManager dayTimeManager;

    [Header("Runtime Information")]
    [SerializeField] private List<Customer> activeCustomers = new();

    [SerializeField] private float spawnTimer;


    private void Start()
    {
        ResetSpawnTimer();
    }

    private void OnEnable()
    {
        if (dayTimeManager != null)
        {
            dayTimeManager.OnNewDayStarted += ResetSpawnTimer;
        }
    }

    private void OnDisable()
    {
        if (dayTimeManager != null)
        {
            dayTimeManager.OnNewDayStarted -= ResetSpawnTimer;
        }
    }
    private void Update()
    {
        activeCustomers.RemoveAll(
            customer => customer == null
        );

        // Only allow spawning during store hours.

        if (dayTimeManager == null ||
            !dayTimeManager.IsStoreOpen())
        {
            return;
        }

        if (activeCustomers.Count >= maxCustomers)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f)
            return;

        SpawnCustomer();

        ResetSpawnTimer();
    }


    private void ResetSpawnTimer()
    {
        spawnTimer = Random.Range(
            minSpawnInterval,
            maxSpawnInterval
        );
    }


    private void SpawnCustomer()
    {
        if (customerPrefabs.Count == 0 ||
            entrancePoint == null ||
            aislePoint == null ||
            shopManager == null ||
            checkoutCounter == null ||
            playerInventory == null)
        {
            return;
        }

        int randomIndex = Random.Range(
            0,
            customerPrefabs.Count
        );

        Customer prefab = customerPrefabs[randomIndex];

        if (prefab == null)
            return;

        Customer newCustomer = Instantiate(
            prefab,
            entrancePoint.position,
            Quaternion.identity
        );

        newCustomer.Initialize(
            shopManager,
            checkoutCounter,
            playerInventory,
            entrancePoint,
            aislePoint
        );

        activeCustomers.Add(newCustomer);
        CustomerEvents.AnnounceCustomerArrived();

    }


    public bool HasActiveCustomers()
    {
        activeCustomers.RemoveAll(
            customer => customer == null
        );

        return activeCustomers.Count > 0;
    }


    public int GetActiveCustomerCount()
    {
        activeCustomers.RemoveAll(
            customer => customer == null
        );

        return activeCustomers.Count;
    }
}