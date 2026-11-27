using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI lapText;
    public TextMeshProUGUI timeText;

    [SerializeField] private TextMeshProUGUI rankingText;

    private static Canvas gameCanvas;

    [SerializeField] private PlayerController playerController;
    // Reference Variables.
    private int currentLap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameCanvas = GameObject.Find("GameCanvas").GetComponent<Canvas>();
    }

    // If game is paused, the canvas will be disabled. If the game is resumed, the canvas will be enabled.
    public static void SetCanvasActive(bool isActive)
    {
        if (gameCanvas != null)
        {
            gameCanvas.gameObject.SetActive(isActive);
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpeedText();
        UpdateLapText();
        UpdateTimeText();
        UpdateRankingText();

        // For now, the game will return to the title screen after 4 laps. This is a temporary solution until a proper end-of-game screen is implemented.
        if (currentLap == 4)
        {
            GameManager.LoadTitleScene();
        }
    }
    // Display the player's speed.
    private void UpdateSpeedText()
    {
        if (playerController == null || speedText == null)
            return;

        float speed = playerController.GetSpeed();

        speedText.text = "Speed: " + speed.ToString("F1");
    }
    // Display the player's current lap.
    private void UpdateLapText()
    {
        if (playerController == null || lapText == null)
            return;

        // Display lap number. It is one higher than the laps completed.
        currentLap = playerController.GetLapCounter() + 1;
        lapText.text = "Lap: " + currentLap;
        //Debug.Log("Current Lap: " + currentLap);
    }
    // Display the time.
    private void UpdateTimeText()
    {
        if (timeText == null)
            return;

        float elapsedTime = Time.timeSinceLevelLoad;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt(
            (elapsedTime % 1f) * 100f
        );

        timeText.text = string.Format(
            "{0:00}:{1:00}.{2:00}",
            minutes,
            seconds,
            milliseconds
        );
    }

    private void UpdateRankingText() {
        
    }
}
