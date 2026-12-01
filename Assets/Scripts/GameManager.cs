using UnityEngine;
using UnityEngine.SceneManagement;

public enum Scenes {
    Title,
    TestScene,
    Pause,
    Track1,
    Result
}

public class GameManager : MonoBehaviour
{
    // Singleton instance. Only one instance of GameManager should exist at any time.
    public static GameManager instance { get; private set; }
    public static bool playerWon { get; private set; } // Will be passed to the SetText method in ResultScript.cs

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

    // For the button to work, these functions need to be separate and public. They are called when the corresponding button is pressed in the UI.
    public static void LoadTestScene()
    {
        Time.timeScale = 1f; // In case if the game was paused, reset the time scale to normal before loading the test scene.
        SceneManager.LoadScene((int)Scenes.Track1);
        // NOTE: I put the track I created here to test it for this purpose, as a bigger track was needed to test reworked player movement and the CPU.
    }

    public static void LoadTitleScene()
    {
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
        SceneManager.LoadScene((int)Scenes.Result); // Loads the result screen.
    }
}
