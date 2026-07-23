using UnityEngine;

public class LevelDatabaseManager : MonoBehaviour
{
    public static LevelDatabaseManager Instance;
    public LevelDatabase database;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load database
        database = LevelDatabase.Load();

        // If there are no levels, add them
        if (database.levels.Count == 0)
        {
            AddAllLevels();
            database.Save();
        }
    }

    // Lock all levels
    public void ResetAllLevels()
    {
        foreach (var level in database.levels)
            level.unlocked = false;

        database.Save();
    }

    // Unlock all levels
    public void UnlockAllLevels()
    {
        foreach (var level in database.levels)
            level.unlocked = true;

        database.Save();
    }

    // All predetermined levels
    private void AddAllLevels()
    {
        string[] easyTitles = {
            "E1: Minor Bug",
            "E2: Major Bug",
            "E3: Blip",
            "E4: Blips"
        };

        for (int i = 0; i < easyTitles.Length; i++)
        {
            string sceneName = $"LevelE{i + 1}";
            bool unlocked = false;
            database.levels.Add(new LevelData(sceneName, easyTitles[i], unlocked));
        }

        string[] mediumTitles = {
            "M1: The Brute",
            "M2: Two Strangers",
            "M3: Village Gates",
            "M4: Yellow Brawl",
            "M5: The Sidestepper",
            "M6: Switch",
            "M7: Below Zero"
        };

        for (int i = 0; i < mediumTitles.Length; i++)
        {
            string sceneName = $"LevelM{i + 1}";
            database.levels.Add(new LevelData(sceneName, mediumTitles[i], false));
        }

        string[] hardTitles = {
            "H1: Yellow Swarm",
            "H2: Three Strangers",
            "H3: City Gates",
            "H4: Chaos",
            "H5: Trojan Horse",
            "H6: Switchboard",
            "H7: Antimatter",
            "H8: Trojan Herd",
            "H9: Ballroom"
        };

        for (int i = 0; i < hardTitles.Length; i++)
        {
            string sceneName = $"LevelH{i + 1}";
            database.levels.Add(new LevelData(sceneName, hardTitles[i], false));
        }
    }

    // Unlock specific level
    public void UnlockLevel(string sceneName)
    {
        var level = database.levels.Find(l => l.sceneName == sceneName);

        if (level != null)
        {
            level.unlocked = true;
            database.Save();
        }
    }
}