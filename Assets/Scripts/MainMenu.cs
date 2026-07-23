using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Text Buttons;
    public AudioSource Navigate;
    public AudioSource Select;
    public GameObject DatabaseManager;

    private bool onPlay;
    void Awake()
    {
        DontDestroyOnLoad(DatabaseManager); // Ensure existence of file management
        onPlay = true;
    }

    void Update()
    {
        // Navigate menu
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            onPlay = !onPlay;
            Navigate.Play();
        }
        if (onPlay)
        {
            Buttons.text = ">Play\nQuit";
        }
        else
        {
            Buttons.text = "Play\n>Quit";
        }

        // Select button
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            Select.Play();
            if (onPlay)
            {
                SceneManager.LoadScene("WorldMap");
            }
            else
            {
                Application.Quit();
            }
        }
    }
}
