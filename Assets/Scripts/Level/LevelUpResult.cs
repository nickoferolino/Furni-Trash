using System;

[Serializable]
public class LevelUpResult
{
    public int previousLevel;

    public int currentLevel;

    public int previousXP;

    public int currentXP;

    public int xpAwarded;

    public int xpRequiredForNextLevel;

    public int levelsGained;

    public bool hasReachedMaxLevel;


    public bool HasLeveledUp()
    {
        return levelsGained > 0;
    }
}