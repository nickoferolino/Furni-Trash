using System.Collections.Generic;
using UnityEngine;

public class WasteDumpArea : MonoBehaviour
{
    [Header("Truck Parking")]
    [SerializeField] private Transform parkingPoint;

    [Header("Dumping Area")]
    [SerializeField] private BoxCollider2D dumpBounds;

    [Header("Area Settings")]
    [SerializeField] private bool isUnlocked = true;

    [SerializeField, Min(1)]
    private int maxWasteCapacity = 40;

    [Header("Spawn Settings")]
    [SerializeField] private float minimumWasteSpacing = 0.25f;
    [SerializeField] private float spawnClearance = 0.15f;
    [SerializeField] private int maxSpawnAttempts = 30;

    [SerializeField] private LayerMask obstacleLayer;

    [Header("Runtime Information")]
    [SerializeField]
    private List<WastePickUp> wasteInArea = new();


    public Transform GetParkingPoint()
    {
        return parkingPoint;
    }


    public BoxCollider2D GetDumpBounds()
    {
        return dumpBounds;
    }


    public bool IsUnlocked()
    {
        return isUnlocked;
    }


    public int GetMaxWasteCapacity()
    {
        return maxWasteCapacity;
    }


    // ==================== WASTE TRACKING ====================

    public void RegisterWaste(WastePickUp waste)
    {
        if (waste == null || wasteInArea.Contains(waste))
            return;

        wasteInArea.Add(waste);
    }


    private void CleanUpWasteList()
    {
        wasteInArea.RemoveAll(waste =>
            waste == null ||
            waste.transform.parent != transform
        );
    }


    public int GetCurrentWasteCount()
    {
        CleanUpWasteList();

        return wasteInArea.Count;
    }


    public int GetAvailableCapacity()
    {
        return Mathf.Max(
            0,
            maxWasteCapacity - GetCurrentWasteCount()
        );
    }


    public bool HasAvailableCapacity()
    {
        return GetAvailableCapacity() > 0;
    }


    // ==================== SPAWN POSITION ====================

    public bool TryGetSpawnPosition(
        out Vector2 spawnPosition)
    {
        spawnPosition = Vector2.zero;

        if (dumpBounds == null ||
            !HasAvailableCapacity())
        {
            return false;
        }

        Bounds bounds = dumpBounds.bounds;

        Vector2 min = (Vector2)bounds.min +
                      Vector2.one * spawnClearance;

        Vector2 max = (Vector2)bounds.max -
                      Vector2.one * spawnClearance;

        if (min.x >= max.x || min.y >= max.y)
            return false;


        Physics2D.SyncTransforms();

        ContactFilter2D filter = new ContactFilter2D();

        filter.SetLayerMask(obstacleLayer);
        filter.useTriggers = false;

        Collider2D[] results = new Collider2D[1];


        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 randomPosition = new Vector2(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y)
            );

            // Check for physical obstacles.

            bool hitsObstacle = Physics2D.OverlapCircle(
                randomPosition,
                spawnClearance,
                filter,
                results
            ) > 0;

            if (hitsObstacle)
                continue;


            // Check spacing from existing waste.

            if (IsTooCloseToWaste(randomPosition))
                continue;


            spawnPosition = randomPosition;

            return true;
        }

        return false;
    }


    private bool IsTooCloseToWaste(Vector2 position)
    {
        foreach (WastePickUp waste in wasteInArea)
        {
            if (waste == null)
                continue;

            float distance = Vector2.Distance(
                position,
                waste.transform.position
            );

            if (distance < minimumWasteSpacing)
                return true;
        }

        return false;
    }
}