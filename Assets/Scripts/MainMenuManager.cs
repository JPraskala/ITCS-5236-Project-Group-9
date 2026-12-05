using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    // Manages anything in the main menu, particularly the Canvas.
    public GameObject titleScreen;
    public GameObject instructionsScreen;

    public GameObject tracksScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GoToTitlePage() { 
        titleScreen.SetActive(true);
        instructionsScreen.SetActive(false);
        tracksScreen.SetActive(false);
    }
    public void GoToInstructionsPage() {
        titleScreen.SetActive(false);
        tracksScreen.SetActive(false);
        instructionsScreen.SetActive(true);
    }
    public void GoToTracksPage() {
        titleScreen.SetActive(false);
        instructionsScreen.SetActive(false);
        tracksScreen.SetActive(true);
    }
}
