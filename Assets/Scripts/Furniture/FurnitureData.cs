using UnityEngine;

[CreateAssetMenu(
    fileName = "NewFurniture",
    menuName = "ScriptableObjects/Furniture Data")]
public class FurnitureData : ScriptableObject
{
    [Header("Furniture Information")]
    public string furnitureName;
    public Sprite furnitureSprite;

    [TextArea]
    public string furnitureDescription;

    [Header("Economy")]
    public int sellingPrice;
}