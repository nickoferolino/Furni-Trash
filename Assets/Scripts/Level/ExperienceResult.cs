using System;

[Serializable]
public class ExperienceResult
{
    public int dayNumber;


    // ==================== ACTIVITY EXPERIENCE ====================

    public int wasteSortingXP;

    public int recyclingXP;

    public int craftingXP;

    public int furnitureSalesXP;

    public int deliveryXP;


    // ==================== EXPERIENCE TOTALS ====================

    public int baseXP;

    public float performanceBonusMultiplier;

    public int performanceBonusXP;

    public int totalXP;
}