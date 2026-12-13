using UnityEngine;

[CreateAssetMenu(
    fileName = "PerformanceSettings",
    menuName = "ScriptableObjects/PerformanceSettings")]
public class PerformanceSettings : ScriptableObject
{
    [Header("Performance Weights")]

    [Min(0f)]
    public float sortingWeight = 40f;

    [Min(0f)]
    public float customerWeight = 40f;

    [Min(0f)]
    public float deliveryWeight = 20f;


    [Header("Rating Thresholds")]

    [Range(0f, 100f)]
    public float fiveStarThreshold = 90f;

    [Range(0f, 100f)]
    public float fourStarThreshold = 75f;

    [Range(0f, 100f)]
    public float threeStarThreshold = 60f;

    [Range(0f, 100f)]
    public float twoStarThreshold = 40f;


    [Header("Experience Bonus Multipliers")]

    [Min(0f)]
    public float fiveStarXPBonus = 0.30f;

    [Min(0f)]
    public float fourStarXPBonus = 0.20f;

    [Min(0f)]
    public float threeStarXPBonus = 0.10f;

    [Min(0f)]
    public float twoStarXPBonus = 0.05f;

    [Min(0f)]
    public float oneStarXPBonus = 0f;


    private void OnValidate()
    {
        fourStarThreshold = Mathf.Min(
            fourStarThreshold,
            fiveStarThreshold
        );

        threeStarThreshold = Mathf.Min(
            threeStarThreshold,
            fourStarThreshold
        );

        twoStarThreshold = Mathf.Min(
            twoStarThreshold,
            threeStarThreshold
        );
    }
}