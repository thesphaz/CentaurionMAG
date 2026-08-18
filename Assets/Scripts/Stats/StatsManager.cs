using UnityEngine;

public static class StatsManager
{
    public static void AddKill()
    {
        SaveManager.Load();
        SaveManager.Data.stats.totalKills++;
        SaveManager.Save();
    }

    public static void BossDefeated()
    {
        SaveManager.Load();
        SaveManager.Data.stats.bossesDefeated++;
        SaveManager.Save();
    }
}
