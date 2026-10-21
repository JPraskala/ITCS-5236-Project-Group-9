using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI lapText;
    public TextMeshProUGUI timeText;

    [SerializeField] private PlayerController playerController;
    // Reference Variables.
    private int currentLap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpeedText();
        UpdateLapText();
        UpdateTimeText();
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
}
