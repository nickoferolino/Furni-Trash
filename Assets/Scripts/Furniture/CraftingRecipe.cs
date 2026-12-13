using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCraftingRecipe",
    menuName = "ScriptableObjects/CraftingRecipe")]
public class CraftingRecipe : ScriptableObject
{
    [Serializable]
    public class MaterialRequirement
    {
        public RawMaterialData material;

        [Min(1)]
        public int quantityRequired = 1;
    }

    [Header("Recipe Information")]
    public string craftingRecipeName;

    [Header("Required Materials")]
    public List<MaterialRequirement> requiredMaterials = new();

    [Header("Output Furniture")]
    public FurnitureData outputFurniture;

    [Header("Production Settings")]
    [Min(0.1f)]
    public float craftingDuration = 3f;
}