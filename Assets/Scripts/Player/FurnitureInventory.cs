using System.Collections.Generic;
using UnityEngine;

public class FurnitureInventory : MonoBehaviour
{

    private Dictionary<FurnitureData, int> furnitureStocks = new Dictionary<FurnitureData, int>();





    public void AddFurniture(FurnitureData furniture, int quantity)
    {
        if(furniture == null || quantity <= 0)
        {
            return;
        }

        if (!furnitureStocks.ContainsKey(furniture))
        {
            furnitureStocks[furniture] = 0; 
        }

        furnitureStocks[furniture] += quantity;

        CraftingEvents.AnnounceFurnitureStockChanged(furniture);

        Debug.Log($"Added {quantity} {furniture.furnitureName} to the stocks/inventory");

    }

    public bool RemoveFurniture(FurnitureData furnitureToRemove, int quantity)
    {
        if(furnitureToRemove == null)
        {
            return false;
        }

        if(GetFurnitureCount(furnitureToRemove) <= 0)
        {
            return false;
        }

        furnitureStocks[furnitureToRemove] -= quantity;

        CraftingEvents.AnnounceFurnitureStockChanged(furnitureToRemove);

        Debug.Log($"Remove {quantity} {furnitureToRemove.furnitureName} from stocks/inventory");

        return true;
    }

    public int GetFurnitureCount(FurnitureData furnitureToCheck)
    {
        if(furnitureToCheck == null)
        {
            return 0;
        }

        return furnitureStocks.TryGetValue(furnitureToCheck, out int quantity) ? quantity : 0;
        
    }

    public IReadOnlyDictionary<FurnitureData, int> GetAllFurniture()
    {
        return furnitureStocks;
    }

}
