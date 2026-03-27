using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Score Settings")]
    [SerializeField] private int throwPenalty = -5;
    [SerializeField] private int wrongServingPenalty = -15;
    [SerializeField] private int correctServingReward = 30;
    
    [Header("Timer Settings")]
    [SerializeField] private float gameDuration = 300f;
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button quitButton;
    
    [Header("Player References")]
    [SerializeField] private GameObject playerObject;
    [SerializeField] private GameObject handObject;
    
    private int currentScore = 0;
    private float currentTime;
    private bool isGameActive = true;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        currentTime = gameDuration;
        UpdateScoreUI();
        UpdateTimerUI();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        if (retryButton != null)
            retryButton.onClick.AddListener(RetryGame);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }
    
    void Update()
    {
        if (!isGameActive) return;
        
        currentTime -= Time.deltaTime;
        UpdateTimerUI();
        
        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver();
        }
    }
    
    public void AddPoints(int points)
    {
        if (!isGameActive) return;
        
        currentScore += points;
        UpdateScoreUI();
        Debug.Log($"Score: {currentScore} ({(points > 0 ? "+" : "")}{points})");
    }
    
    public void OnItemThrown()
    {
        AddPoints(throwPenalty);
    }
    
    public void OnWrongServing()
    {
        AddPoints(wrongServingPenalty);
    }
    
    public void OnCorrectServing()
    {
        AddPoints(correctServingReward);
    }
    
    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{currentScore}";
    }
    
    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60f);
            int seconds = Mathf.FloorToInt(currentTime % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    void GameOver()
    {
        isGameActive = false;
        
        // Disable player movement
        if (playerObject != null)
        {
            PlayerMovement playerMovement = playerObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
                playerMovement.enabled = false;
        }
        
        // Disable player interaction
        if (handObject != null)
        {
            PlayerInteraction playerInteraction = handObject.GetComponent<PlayerInteraction>();
            if (playerInteraction != null)
                playerInteraction.enabled = false;
        }
        
        // Disable serving counter
        ServingCounter servingCounter = FindObjectOfType<ServingCounter>();
        if (servingCounter != null)
            servingCounter.enabled = false;
        
        // Freeze player position
        Rigidbody2D rb = playerObject != null ? playerObject.GetComponent<Rigidbody2D>() : null;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
        
        // Show game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            if (finalScoreText != null)
                finalScoreText.text = $"{currentScore}";
        }
        
        Debug.Log($"Game Over! Final Score: {currentScore}");
    }
    
    void RetryGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
    
    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    public bool IsGameActive() => isGameActive;
    public int GetCurrentScore() => currentScore;
}