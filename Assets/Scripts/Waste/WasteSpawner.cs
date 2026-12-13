using UnityEngine;

public class WasteSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WasteManager wasteManager;
    [SerializeField] private WastePickUp wastePickUpPrefab;

    [Header("Available Waste Types")]
    [SerializeField]
    private WasteType[] availableWasteTypes =
    {
        WasteType.Plastic,
        WasteType.Paper,
        WasteType.Metal
    };

    [Header("Visual Settings")]
    [SerializeField] private bool randomizeRotation = true;


    public bool TrySpawnRandomWaste(WasteDumpArea dumpArea)
    {
        if (availableWasteTypes == null ||
            availableWasteTypes.Length == 0)
        {
            return false;
        }

        int randomIndex = Random.Range(
            0,
            availableWasteTypes.Length
        );

        WasteType selectedType =
            availableWasteTypes[randomIndex];

        return TrySpawnWasteByType(
            dumpArea,
            selectedType
        );
    }


    public bool TrySpawnWasteByType(
        WasteDumpArea dumpArea,
        WasteType wasteType)
    {
        if (wasteManager == null ||
            wastePickUpPrefab == null ||
            dumpArea == null)
        {
            return false;
        }


        if (!dumpArea.IsUnlocked() ||
            !dumpArea.HasAvailableCapacity())
        {
            return false;
        }


        WasteData wasteData =
            wasteManager.GetRandomWasteByType(wasteType);

        if (wasteData == null)
        {
            Debug.LogWarning(
                $"No waste data available for {wasteType}"
            );

            return false;
        }


        if (!dumpArea.TryGetSpawnPosition(
            out Vector2 spawnPosition))
        {
            return false;
        }


        Quaternion spawnRotation = randomizeRotation
            ? Quaternion.Euler(
                0f,
                0f,
                Random.Range(0f, 360f)
            )
            : Quaternion.identity;


        WastePickUp spawnedWaste = Instantiate(
            wastePickUpPrefab,
            spawnPosition,
            spawnRotation,
            dumpArea.transform
        );


        spawnedWaste.Initialize(wasteData);

        wasteManager.AddToActiveWaste(spawnedWaste);

        dumpArea.RegisterWaste(spawnedWaste);

        return true;
    }
}