
using System.Collections.Generic;
using UnityEngine;

public class MaterialInventory : MonoBehaviour
{
    private Dictionary<RawMaterialData, int> materialsRecycledInventory = new();



    public void AddMaterial(RawMaterialData material, int quantity)
    {
        if (material == null || quantity <= 0)
            return;

        if (!materialsRecycledInventory.ContainsKey(material))
        {
            materialsRecycledInventory[material] = 0;
        }

        materialsRecycledInventory[material] += quantity;


        RecycleEvents.AnnounceWasteRecycledStockChanged(material);

        Debug.Log(
            $"Added {quantity} {material.materialName}. " +
            $"Total: {materialsRecycledInventory[material]}"
        );


    }

    

    public int GetMaterialCount(RawMaterialData material)
    {
        if (materialsRecycledInventory.TryGetValue(material, out int amount))
        {
            return amount;
        }

        return 0;
    }

    public Dictionary<RawMaterialData, int> GetAllMaterialAvailable()
    {

        return materialsRecycledInventory;
    }

    public bool TryRemoveMaterial(RawMaterialData material, int amount)
    {
        if (material == null || amount <= 0)
            return false;

        if (GetMaterialCount(material) < amount)
            return false;

        materialsRecycledInventory[material] -= amount;

        RecycleEvents.AnnounceWasteRecycledStockChanged(material);

        return true;
    }
}
