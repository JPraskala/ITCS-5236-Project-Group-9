using UnityEngine;
using UnityEngine.SceneManagement;

public enum Scenes {
    Title,
    TestScene,
    Pause
}

public class GameManager : MonoBehaviour
{
    // Singleton instance. Only one instance of GameManager should exist at any time.
    public static GameManager instance { get; private set; }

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
        SceneManager.LoadScene((int)Scenes.TestScene);
    }

    public static void LoadTitleScene()
    {
        SceneManager.LoadScene((int)Scenes.Title);
    }


    public static void LoadPause()
    {
        SceneManager.LoadScene((int)Scenes.Pause);
    }
}
