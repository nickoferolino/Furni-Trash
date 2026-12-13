using System;
using UnityEngine;

public class FurnitureOutput : MonoBehaviour
{
    [Header("Output References")]
    [SerializeField] private Transform outputArea;

    [SerializeField] private FurnitureWorldObject furniturePrefab;


    private FurnitureWorldObject currentFurniture;


    public event Action OnOutputChanged;


    public bool IsOutputOccupied()
    {
        return currentFurniture != null;
    }


    public bool IsConfigured()
    {
        return outputArea != null &&
               furniturePrefab != null;
    }


    public FurnitureWorldObject GetCurrentFurniture()
    {
        return currentFurniture;
    }


    public bool TrySpawnFurniture(FurnitureData furnitureData)
    {
        if (IsOutputOccupied())
            return false;

        if (furnitureData == null || !IsConfigured())
            return false;


        currentFurniture = Instantiate(
            furniturePrefab,
            outputArea.position,
            Quaternion.identity,
            outputArea
        );


        currentFurniture.Initialize(
            furnitureData,
            this
        );


        OnOutputChanged?.Invoke();

        return true;
    }


    public void NotifyFurnitureCollected(
        FurnitureWorldObject collectedFurniture)
    {
        if (collectedFurniture == null)
            return;

        if (currentFurniture != collectedFurniture)
            return;


        currentFurniture = null;

        OnOutputChanged?.Invoke();
    }


    [ContextMenu("Test Collect Furniture")]
    private void TestCollectFurniture()
    {
        if (!Application.isPlaying)
            return;

        if (currentFurniture == null)
            return;


        FurnitureWorldObject collectedFurniture =
            currentFurniture;

        collectedFurniture.gameObject.SetActive(false);

        collectedFurniture.NotifyCollected();

        Destroy(collectedFurniture.gameObject);
    }
}