static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        var counts = new Dictionary<string, int>();

        foreach (var commit in commits)
        {
            if (counts.TryGetValue(commit.Author, out int current))
                counts[commit.Author] = current + 1;
            else
                counts[commit.Author] = 1;
        }

        return counts;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
       if (commits.Count == 0)
            return -1;

        int[] hourCounts = new int[24];
        foreach (var commit in commits)
        {
            if (commit.Hour >= 0 && commit.Hour < 24)
                hourCounts[commit.Hour]++;
        }

        int bestHour = 0;
        int maxCount = hourCounts[0];

        // Строгое '>' гарантирует, что при равенстве останется более ранний час
        for (int hour = 1; hour < 24; hour++)
        {
            if (hourCounts[hour] > maxCount)
            {
                maxCount = hourCounts[hour];
                bestHour = hour;
            }
        }

        return bestHour;
    }
}
