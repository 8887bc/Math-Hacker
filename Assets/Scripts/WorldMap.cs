using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WorldMap : MonoBehaviour
{
    // Selectable Text Objects
    public Text Easy;
    public Text Medium;
    public Text Hard;
    public Text ReplayLevels;
    public Text Back;

    // # of levels
    public int EasyLevels;
    public int MediumLevels;
    public int HardLevels;

    // # of levels to unlock next difficulty
    public int ToUnlockMedium;
    public int ToUnlockHard;

    // Audio
    public AudioSource Navigate;
    public AudioSource Select;

    private int index;
    void Start()
    {
        index = 0;
        Easy.text = ">Easy";
        Medium.text = "\nMedium";
        Hard.text = "\n\nHard";
        ReplayLevels.text = "\n\n\n\nReplay Levels";
        Back.text = "\n\n\n\n\nBack";
        UpdateSelector();
    }

    void Update()
    {
        // Navigate up
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Navigate.Play();
            index--;
            if (index < 0) index = 4;

            bool mediumUnlocked = IsMediumUnlocked();
            bool hardUnlocked = IsHardUnlocked();

            if (index == 2 && !hardUnlocked) index = (mediumUnlocked ? 1 : 0);
            if (index == 1 && !mediumUnlocked) index = 0;

            UpdateSelector();
        }

        // Navigate down
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Navigate.Play();
            index++;
            if (index > 4) index = 0;

            SkipLockedDifficultiesDown();
            UpdateSelector();
        }

        // Select option
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            Select.Play();
            if (index == 0)
            {
                SceneManager.LoadScene("LevelE" + Random.Range(1, EasyLevels+1)); // Load random easy level
            }
            else if (index == 1)
            {
                if (IsMediumUnlocked())
                    SceneManager.LoadScene("LevelM" + Random.Range(1, MediumLevels + 1)); // Load random medium level
            }
            else if (index == 2)
            {
                if (IsHardUnlocked())
                    SceneManager.LoadScene("LevelH" + Random.Range(1, HardLevels + 1)); // Load random hard level
            }
            else if (index == 3)
            {
                SceneManager.LoadScene("LevelList");
            }
            else if (index == 4)
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }

    void UpdateSelector()
    {
        bool mediumUnlocked = IsMediumUnlocked();
        bool hardUnlocked = IsHardUnlocked();

        SkipLockedDifficultiesDown();

        // Text colors
        string lockedColor = "<color=#008C13>";
        string unlockedColor = "<color=#00FF21>";
        string endColor = "</color>";

        // Easy
        Easy.text = (index == 0 ? ">" : "") + unlockedColor + "Easy" + endColor;

        // Medium
        if (mediumUnlocked)
            Medium.text = (index == 1 ? "\n>" : "\n") + unlockedColor + "Medium" + endColor;
        else
        {
            int completed = FindObjectOfType<LevelDatabaseManager>()
                            .database.levels.FindAll(l => l.sceneName.StartsWith("LevelE") && l.unlocked).Count;
            int remaining = Mathf.Max(0, ToUnlockMedium - completed);
            Medium.text = "\n" + lockedColor + $"Medium (Complete {remaining} more easy level{(remaining == 1 ? "" : "s")}.)" + endColor;
        }

        // Hard
        if (hardUnlocked)
            Hard.text = (index == 2 ? "\n\n>" : "\n\n") + unlockedColor + "Hard" + endColor;
        else
        {
            int completed = FindObjectOfType<LevelDatabaseManager>()
                            .database.levels.FindAll(l => l.sceneName.StartsWith("LevelM") && l.unlocked).Count;
            int remaining = Mathf.Max(0, ToUnlockHard - completed);
            Hard.text = "\n\n" + lockedColor + $"Hard (Complete {remaining} more medium level{(remaining == 1 ? "" : "s")}.)" + endColor;
        }

        // Replay & Back
        ReplayLevels.text = (index == 3 ? "\n\n\n\n>" : "\n\n\n\n") + "Replay Levels";
        Back.text = (index == 4 ? "\n\n\n\n\n>" : "\n\n\n\n\n") + "Back";
    }

    // Check if Medium difficulty unlocked
    bool IsMediumUnlocked()
    {
        int easyCount = FindObjectOfType<LevelDatabaseManager>()
                        .database.levels.FindAll(l => l.sceneName.StartsWith("LevelE") && l.unlocked).Count;

        return easyCount >= ToUnlockMedium;
    }

    // Check if Hard difficulty unlocked
    bool IsHardUnlocked()
    {
        int medCount = FindObjectOfType<LevelDatabaseManager>()
                       .database.levels.FindAll(l => l.sceneName.StartsWith("LevelM") && l.unlocked).Count;

        return medCount >= ToUnlockHard;
    }

    // Skip down past locked difficulties
    void SkipLockedDifficultiesDown()
    {
        bool mediumUnlocked = IsMediumUnlocked();
        bool hardUnlocked = IsHardUnlocked();

        if (index == 1 && !mediumUnlocked)
        {
            index = 2;
        }

        if (index == 2 && !hardUnlocked)
        {
            index = 3;
        }
    }
}
