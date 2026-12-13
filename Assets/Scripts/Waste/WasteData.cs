using UnityEngine;

[CreateAssetMenu(
    fileName = "WasteData",
    menuName = "ScriptableObjects/WasteData")]
public class WasteData : ScriptableObject
{
    [Header("Visual References")]
    public Sprite wasteSprite;
    public Sprite wasteHighlight;

    [Header("Waste Information")]
    public WasteType wasteType;
    public string wasteName;

    [Min(1)]
    public int wasteValue = 1;
}

public enum WasteType
{
    Plastic,
    Paper,
    Glass,
    Metal,
    Biodegradable,
    Residual
}