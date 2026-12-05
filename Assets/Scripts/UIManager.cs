using System.Collections.Generic;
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
    [SerializeField] private GameObject player; // The player has a child object containing the player controller. Attach that to this.

    [SerializeField] private GameObject[] CPUs; // A list is used so the ranking system is dynamic meaning it can be used if there is more than 1 CPU.
    private PlayerController[] cpuControllers;

    private int numRacers; // Will be used in a loop statement to append the ranking text. This will tell us how many iterations to loop.

    private Dictionary<GameObject, int> laps; // Will be used to get the current lap for all players and CPUs.

    private Dictionary<GameObject, float> checkpointProgress; // Used if there is a tie in the number of laps.

    private Dictionary<GameObject, float> checkpointDistances; // Will be used to get all checkpoint distances if there is a tie with the number of checkpoints.

    private List<GameObject> rankedRacers;
    private bool resultScreenLoading;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameCanvas = GameObject.Find("GameCanvas").GetComponent<Canvas>();
        numRacers = CPUs.Length + 1; // The + 1 accounts for the player.

        rankingText.text = "Ranking: \n"; // Staring text.

        laps = new Dictionary<GameObject, int>();
        checkpointProgress = new Dictionary<GameObject, float>();
        checkpointDistances = new Dictionary<GameObject, float>();

        cpuControllers = new PlayerController[CPUs.Length];

        for (int i = 0; i < CPUs.Length; i++)
        {
            if (CPUs[i] != null)
            {
                cpuControllers[i] = CPUs[i].GetComponentInChildren<PlayerController>();
            }
        }

        rankedRacers = new List<GameObject>();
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

        // The game will load the results screen at 4 laps.
        if (currentLap == 4 && !resultScreenLoading)
        {
            resultScreenLoading = true;
            GameManager.LoadResultScreen(rankedRacers[0] == player);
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
        if (currentLap >= 4)
            lapText.text = "Finish!";
        else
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
        // Get the current laps for each object. Additionally, we get the checkpoint and the distance to the next checkpoint in case they are equal.
        if (player != null && playerController != null)
        {
            laps[player] = playerController.GetLapCounter();
            checkpointProgress[player] = playerController.GetNextCheckpoint();
            checkpointDistances[player] = playerController.GetDistanceToNextCheckpoint();
        }

        for (int i = 0; i < CPUs.Length; i++)
        {
            if (CPUs[i] != null && cpuControllers[i] != null)
            {
                laps[CPUs[i]] = cpuControllers[i].GetLapCounter();
                checkpointProgress[CPUs[i]] = cpuControllers[i].GetNextCheckpoint();
                checkpointDistances[CPUs[i]] = cpuControllers[i].GetDistanceToNextCheckpoint();
            }
        }

        rankedRacers = new List<GameObject>(laps.Keys);
        // Here, the racers will be ranked. This will be used to fill out the text on the screen. C#'s built-in Sort method allows us to do this.
        rankedRacers.Sort((first, second) =>
        {
            // First, we're comparing the number of laps by comparing two racers (first and second).
            int lapComparison = laps[second].CompareTo(laps[first]);

            // If the laps are not equal, return it. This means the checkpoints do not have to be checked. A value of 0 means they're equal.
            if (lapComparison != 0)
                return lapComparison;

            // Using CompareTo now to compare to the checkpoints.
            int checkpointComparison = checkpointProgress[second].CompareTo(checkpointProgress[first]);

            // If the checkpoints are different, then we don't need to continue.
            if (checkpointComparison != 0)
                return checkpointComparison;

            // If we make it here, then that means the number of laps and the number of checkpoints are equal.
            return checkpointDistances[first].CompareTo(checkpointDistances[second]);
        });


        // NOTE: Keep this otherwise duplicates will appear.
        rankingText.text = "Ranking:\n";

        // Using the rankedRacers list above, we start with whoever is in first place and append that racer to the ranking text.
        for (int i = 0; i < rankedRacers.Count; i++)
        {
            rankingText.text += (i + 1) + ". " + rankedRacers[i].name + "\n";
        }
    }
}
