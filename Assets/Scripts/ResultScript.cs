using TMPro;
using UnityEngine;

public class ResultScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText;

    private void Start()
    {
        SetText(GameManager.playerWon); // Call the SetText method from start since the object the script is attached to is not persistent.
    }

    public void SetText(bool won)
    {
        // Prevents a Null Reference Exception.
        if (resultText == null)
        {
            Debug.LogError("ResultScript: resultText is not assigned.", this);
            return;
        }

        resultText.text = won ? "You win!!!" : "You lose.";
    }
}
