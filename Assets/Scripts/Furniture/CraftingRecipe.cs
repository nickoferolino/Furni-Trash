using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCraftingRecipe",
    menuName = "ScriptableObjects/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Serializable]
    public class MaterialRequirement
    {
        public RawMaterialData material;
        public int quantityRequired;
    }

    [Header("Recipe Information")]
    public string craftingRecipeName;

    [Header("Required Materials")]
    public List<MaterialRequirement> requiredMaterials = new();

    [Header("Crafting Output")]
    public FurnitureData outputFurniture;
    public int outputQuantity = 1;
}