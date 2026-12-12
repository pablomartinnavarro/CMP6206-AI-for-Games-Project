using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("HUD Elements")]
    [SerializeField] private TMP_Text keycardsText;
    [SerializeField] private TMP_Text statusText;

    [Header("End Game Panel")]
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text resultSubtitleText;
    [SerializeField] private Button restartButton;

    [Header("Status Colors")]
    [SerializeField] private Color lockedStatusColor = new Color(1f, 0.9f, 0.3f);
    [SerializeField] private Color unlockedStatusColor = new Color(0.3f, 1f, 0.4f);
    [SerializeField] private Color victoryTitleColor = new Color(0.3f, 1f, 0.4f);
    [SerializeField] private Color gameOverTitleColor = new Color(1f, 0.3f, 0.3f);

    private void Start()
    {
        if (endGamePanel != null)
            endGamePanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(HandleRestartClicked);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnKeycardsChanged += UpdateKeycardsUI;
            GameManager.Instance.OnExtractionUnlocked += HandleExtractionUnlocked;
            GameManager.Instance.OnGameOver += HandleGameOver;
            GameManager.Instance.OnVictory += HandleVictory;

            // Sync initial HUD values regardless of script execution order
            UpdateKeycardsUI(GameManager.Instance.CollectedKeycards, GameManager.Instance.TotalKeycards);
        }

        if (statusText != null)
        {
            statusText.text = "Collect all 4 keycards";
            statusText.color = lockedStatusColor;
        }
    }

    private void Update()
    {
        // Allow quick restart with R once the match has ended
        if (GameManager.Instance != null && GameManager.Instance.IsGameEnded && Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.RestartGame();
        }
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(HandleRestartClicked);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnKeycardsChanged -= UpdateKeycardsUI;
            GameManager.Instance.OnExtractionUnlocked -= HandleExtractionUnlocked;
            GameManager.Instance.OnGameOver -= HandleGameOver;
            GameManager.Instance.OnVictory -= HandleVictory;
        }
    }

    private void UpdateKeycardsUI(int collected, int total)
    {
        if (keycardsText != null)
            keycardsText.text = $"Keycards: {collected} / {total}";
    }

    private void HandleExtractionUnlocked()
    {
        if (statusText != null)
        {
            statusText.text = "Extraction unlocked! Reach the green zone";
            statusText.color = unlockedStatusColor;
        }
    }

    private void HandleGameOver(string reason)
    {
        ShowEndScreen("GAME OVER", reason, gameOverTitleColor);
    }

    private void HandleVictory()
    {
        ShowEndScreen("MISSION COMPLETE", "All keycards extracted successfully!", victoryTitleColor);
    }

    private void ShowEndScreen(string title, string subtitle, Color titleColor)
    {
        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        if (resultTitleText != null)
        {
            resultTitleText.text = title;
            resultTitleText.color = titleColor;
        }

        if (resultSubtitleText != null)
            resultSubtitleText.text = subtitle;

        // Unlock cursor so the player can click the Restart button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandleRestartClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }
}
