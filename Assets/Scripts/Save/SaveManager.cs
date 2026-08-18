using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int currency = 0;
    public string[] unlockedCharacters;
    public string[] unlockedWeapons;
    public SerializableDictionary<string, int> permanentUpgrades;
    public PlayerStatistics stats = new PlayerStatistics();
}

[Serializable]
public class PlayerStatistics
{
    public int totalKills = 0;
    public int runsCompleted = 0;
    public float bestTime = 0f;
    public int bossesDefeated = 0;
    public int highestLevel = 0;
}

public static class SaveManager
{
    static string path => Path.Combine(Application.persistentDataPath, "savemain.json");
    public static SaveData Data { get; private set; }

    public static void Load()
    {
        try
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                Data = JsonUtility.FromJson<SaveData>(json);
                if (Data == null) throw new Exception("save invalid");
            }
            else CreateDefault();
        }
        catch
        {
            Debug.LogWarning("Save corrupted or unreadable — recreating default");
            CreateDefault();
            Save();
        }
    }

    static void CreateDefault()
    {
        Data = new SaveData
        {
            currency = 0,
            unlockedCharacters = new string[] { "Runner" }, // default character
            unlockedWeapons = new string[] { "RapidBlaster" },
            permanentUpgrades = new SerializableDictionary<string, int>()
        };
    }

    public static void Save()
    {
        try
        {
            var json = JsonUtility.ToJson(Data, true);
            File.WriteAllText(path, json);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to save: " + e);
        }
    }
}
