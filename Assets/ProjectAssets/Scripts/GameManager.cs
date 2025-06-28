using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Timer gameTimer;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private JumpingJackData jumpingJackData;

    [Header("Game Config")]
    [SerializeField] private int requiredReps = 10;

    private void OnEnable()
    {
        gameTimer.OnTimerTick += UpdateTimerDisplay;
        gameTimer.OnTimerEnded += EvaluateGameResult;
    }

    private void OnDisable()
    {
        gameTimer.OnTimerTick -= UpdateTimerDisplay;
        gameTimer.OnTimerEnded -= EvaluateGameResult;
    }

    void Start()
    {
        resultText.text = "";
        UpdateTimerDisplay(gameTimer.RemainingTime);
    }

    private void UpdateTimerDisplay(float timeLeft)
    {
        timerText.text = FormatTime(timeLeft);
    }

    private string FormatTime(float seconds)
    {
        int minutes = (int)seconds / 60;
        int secs = (int)seconds % 60;
        return $"{minutes:00}:{secs:00}";
    }

    private void EvaluateGameResult()
    {
        if (jumpingJackData.CorrectReps >= requiredReps)
        {
            resultText.text = "¡VICTORIA!";
            resultText.color = Color.green;
        }
        else
        {
            resultText.text = "¡PERDISTE!";
            resultText.color = Color.red;
        }

        Debug.Log($"Repeticiones completadas: {jumpingJackData.CorrectReps}/{requiredReps}");
    }

    public void RestartGame()
    {
        jumpingJackData.ResetCounter();
        resultText.text = "";
        gameTimer.StartTimer();
    }
}