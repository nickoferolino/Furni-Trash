using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRecyclingRecipe",
    menuName = "ScriptableObjects/RecyclingRecipe")]
public class RecyclingRecipe : ScriptableObject
{
    [Serializable]
    public class WasteRequirement
    {
        public WasteType wasteType;
        public Sprite wasteSprite;

        [Min(1)]
        public int quantityRequired = 1;
    }

    [Header("Recipe Information")]
    public string recyclingRecipeName;

    [Header("Required Waste")]
    public List<WasteRequirement> requiredWaste = new();

    [Header("Output Material")]
    public RawMaterialData outputMaterial;

    [Header("Production Settings")]
    [Min(0.1f)]
    public float recyclingDuration = 3f;
}