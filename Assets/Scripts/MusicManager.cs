using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public AudioSource audioSource;

    public AudioClip mathMenu;
    public AudioClip mathHacker;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMenuMusic();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu" || scene.name == "WorldMap" || scene.name == "LevelList")
        {
            PlayMenuMusic(); // Menu Music
        }
        else
        {
            PlayLevelMusic(); // Level Music
        }
    }

    private void PlayMenuMusic()
    {
        if (audioSource.clip != mathMenu)
        {
            audioSource.clip = mathMenu;
            audioSource.Play();
        }
    }

    private void PlayLevelMusic()
    {
        if (audioSource.clip != mathHacker)
        {
            audioSource.clip = mathHacker;
            audioSource.Play();
        }
    }
}