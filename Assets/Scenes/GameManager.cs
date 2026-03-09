using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool gameStarted = false;
    public bool isGameOver = false;

    [Header("Score")]
    public int score = 0;

    [Header("Survival")]
    public float survivalTime = 0f;

    [Header("UI Screens")]
    public GameObject startScreen;
    public GameObject gameOverScreen;

    [Header("UI Text")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;

    StompManager stompManager;

    void Awake()
    {
        Instance = this;
        stompManager = GetComponent<StompManager>();
    }

    void Start()
    {
        if (startScreen != null) startScreen.SetActive(true);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
    }

    void Update()
    {
        // Tap to start
        if (!gameStarted && !isGameOver && Input.GetMouseButtonDown(0))
        {
            gameStarted = true;
            if (startScreen != null) startScreen.SetActive(false);
        }
        // Tap to restart
        else if (isGameOver && Input.GetMouseButtonDown(0))
        {
            RestartGame();
        }

        // Survival timer + difficulty
        if (gameStarted && !isGameOver)
        {
            survivalTime += Time.deltaTime;
            UpdateDifficulty();
            UpdateUI(); // ⭐ ADD THIS
        }
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = "Time: " + Mathf.FloorToInt(survivalTime).ToString();

        if (scoreText != null)
            scoreText.text = "Crumbs: " + score.ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI(); // ⭐ update instantly on crumb collect
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);

        Debug.Log("Game Over");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateDifficulty()
    {
        if (stompManager == null) return;

        if (survivalTime < 20f)
        {
            stompManager.stompInterval = 1.2f;
            stompManager.stompsPerWave = 3;
            stompManager.warningDuration = 0.8f;
        }
        else if (survivalTime < 40f)
        {
            stompManager.stompInterval = 1.0f;
        }
        else if (survivalTime < 60f)
        {
            stompManager.stompsPerWave = 4;
        }
        else if (survivalTime < 90f)
        {
            stompManager.warningDuration = 0.6f;
        }
        else
        {
            stompManager.stompInterval = 0.7f;
            stompManager.stompsPerWave = 5;
            stompManager.warningDuration = 0.5f;
        }
    }
}