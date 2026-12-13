using UnityEngine;

[CreateAssetMenu(
    fileName = "ProgressionSettings",
    menuName = "ScriptableObjects/ProgressionSettings")]
public class ProgressionSettings : ScriptableObject
{
    [Header("Experience Rewards")]

    [Min(0)]
    public int xpPerWasteSorted = 1;

    [Min(0)]
    public int xpPerMaterialRecycled = 2;

    [Min(0)]
    public int xpPerFurnitureCrafted = 5;

    [Min(0)]
    public int xpPerFurnitureSold = 10;

    [Min(0)]
    public int xpPerSuccessfulDelivery = 5;


    [Header("Experience Required Per Level")]

    public int[] xpRequiredPerLevel =
    {
        200,  // Level 1 to 2
        300,  // Level 2 to 3
        450,  // Level 3 to 4
        600,  // Level 4 to 5
        800,  // Level 5 to 6
        1000, // Level 6 to 7
        1250, // Level 7 to 8
        1500, // Level 8 to 9
        1800  // Level 9 to 10
    };


    public int GetMaxLevel()
    {
        return xpRequiredPerLevel == null
            ? 1
            : xpRequiredPerLevel.Length + 1;
    }


    public int GetXPRequiredForNextLevel(int currentLevel)
    {
        if (xpRequiredPerLevel == null ||
            currentLevel < 1 ||
            currentLevel >= GetMaxLevel())
        {
            return 0;
        }

        return Mathf.Max(
            1,
            xpRequiredPerLevel[currentLevel - 1]
        );
    }


    private void OnValidate()
    {
        if (xpRequiredPerLevel == null)
            return;

        for (int i = 0; i < xpRequiredPerLevel.Length; i++)
        {
            xpRequiredPerLevel[i] = Mathf.Max(
                1,
                xpRequiredPerLevel[i]
            );
        }
    }
}