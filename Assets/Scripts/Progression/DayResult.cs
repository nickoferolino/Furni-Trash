using System;

[Serializable]
public class DayResult
{
    public int dayNumber;

    public DailyStats dailyStats;

    public PerformanceResult performanceResult;

    public ExperienceResult experienceResult;

    public LevelUpResult levelUpResult;
}