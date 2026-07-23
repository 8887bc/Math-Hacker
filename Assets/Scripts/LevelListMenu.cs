using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelListMenu : MonoBehaviour
{
    public Text listText;
    public AudioSource Navigate;
    public AudioSource Select;

    private LevelDatabase database;
    private int selectionIndex = 0;

    void Awake()
    {
        database = LevelDatabase.Load(); // Load level database
    }

    void Start()
    {
        UpdateListDisplay();
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        int totalOptions = database.levels.Count + 1;

        // Navigate up
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            selectionIndex--;
            if (selectionIndex < 0) selectionIndex = totalOptions - 1;
            Navigate.Play();
            UpdateListDisplay();
        }

        // Navigate down
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            selectionIndex++;
            if (selectionIndex >= totalOptions) selectionIndex = 0;
            Navigate.Play();
            UpdateListDisplay();
        }

        // Select option
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            if (selectionIndex < database.levels.Count)
            {
                var level = database.levels[selectionIndex];

                if (level.unlocked) // Open level if unlcoked
                {
                    Select.Play();
                    SceneManager.LoadScene(level.sceneName);
                }
            }
            else
            {
                Select.Play();
                SceneManager.LoadScene("WorldMap");
            }
        }
    }

    // Update list based on unlocked levels
    void UpdateListDisplay()
    {
        listText.text = "";

        for (int i = 0; i < database.levels.Count; i++)
        {
            bool unlocked = database.levels[i].unlocked;
            string title = unlocked ? database.levels[i].displayTitle : "???";

            string prefix = (i == selectionIndex) ? ">" : "";
            listText.text += prefix + title + "\n";
        }

        listText.text += "\n";

        string backPrefix = (selectionIndex == database.levels.Count) ? ">" : "";
        listText.text += backPrefix + "Back";
    }
}