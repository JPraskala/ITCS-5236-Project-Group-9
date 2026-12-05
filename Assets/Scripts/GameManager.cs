using UnityEngine;
using UnityEngine.SceneManagement;

public enum Scenes {
    Title,
    Pause,
    Result,
    Track1,
    Track2,
    Track3
}

public class GameManager : MonoBehaviour
{
    // Singleton instance. Only one instance of GameManager should exist at any time.
    public static GameManager instance { get; private set; }
    public static bool playerWon { get; private set; } // Will be passed to the SetText method in ResultScript.cs

    private static Scenes currentTrack; // Tracks the current track being played. This is used to determine which track to load when restarting the game.

    // Awake is called when the script instance is being loaded. If an instance already exists, destroy the new one to ensure only one instance persists.
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void LoadTrack1()
    {
        currentTrack = Scenes.Track1; // Set the current track to Track1
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)Scenes.Track1);
    }

    public static void LoadTrack2()
    {
        currentTrack = Scenes.Track2; // Set the current track to Track2
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)Scenes.Track2);
    }

    public static void LoadTrack3()
    {
        currentTrack = Scenes.Track3; // Set the current track to Track3
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)Scenes.Track3);
    }

    public static void LoadTitleScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)Scenes.Title);
    }


    public static void LoadPause()
    {
        Time.timeScale = 0f; // Pause the game by setting time scale to 0
        SceneManager.LoadScene((int)Scenes.Pause, LoadSceneMode.Additive);
        UIManager.SetCanvasActive(false); // Disable the game canvas when the pause menu is active
    }

    public static void ResumeGame()
    {
        Time.timeScale = 1f; // Resume the game by setting time scale back to 1
        SceneManager.UnloadSceneAsync((int)Scenes.Pause);
        UIManager.SetCanvasActive(true); // Enable the game canvas when the pause menu is closed
    }

    public static void LoadResultScreen(bool won) {
        playerWon = won;
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)Scenes.Result); // Loads the result screen.
    }

    public void Restart() { 
        Time.timeScale = 1f;
        SceneManager.LoadScene((int)currentTrack); // Loads the current track again, effectively restarting the game.
    }
}
