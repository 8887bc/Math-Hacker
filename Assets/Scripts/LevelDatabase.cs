using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LevelDatabase
{
    public List<LevelData> levels = new List<LevelData>();
    private static readonly string fileName = "levels.json";

    public void Save() // Save level data to file
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        string json = JsonUtility.ToJson(this, true);
        File.WriteAllText(path, json);
        Debug.Log($"Saved level database to {path}");
    }

    public static LevelDatabase Load() // Load level data from file
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"No level save file found at {path}, creating new database.");
            return new LevelDatabase();
        }

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<LevelDatabase>(json);
    }
}

[Serializable]
public class LevelData
{
    public string sceneName;
    public string displayTitle;
    public bool unlocked;

    public LevelData(string sceneName, string displayTitle, bool unlocked)
    {
        this.sceneName = sceneName;
        this.displayTitle = displayTitle;
        this.unlocked = unlocked;
    }
}