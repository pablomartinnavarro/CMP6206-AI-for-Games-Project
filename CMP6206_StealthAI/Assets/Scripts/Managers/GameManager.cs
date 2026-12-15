using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Mission Configuration")]
    [SerializeField] private int totalKeycards = 4;

    public int TotalKeycards => totalKeycards;
    public int CollectedKeycards { get; private set; }
    public bool AllKeycardsCollected => CollectedKeycards >= totalKeycards;
    public bool IsGameEnded { get; private set; }

    // Events to decouple gameplay logic from the HUD and extraction zone
    public event Action<int, int> OnKeycardsChanged;
    public event Action OnExtractionUnlocked;
    public event Action<string> OnGameOver;
    public event Action OnVictory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f; // Ensure the scene starts unpaused after restarting
    }

    private void Start()
    {
        CollectedKeycards = 0;
        IsGameEnded = false;
        OnKeycardsChanged?.Invoke(CollectedKeycards, totalKeycards);
    }

    public void CollectKeycard()
    {
        if (IsGameEnded) return;

        CollectedKeycards++;
        Debug.Log($"[GameManager] Keycard collected: {CollectedKeycards}/{totalKeycards}");
        OnKeycardsChanged?.Invoke(CollectedKeycards, totalKeycards);

        if (AllKeycardsCollected)
        {
            Debug.Log("[GameManager] All keycards collected! Extraction zone unlocked.");
            OnExtractionUnlocked?.Invoke();
        }
    }

    public void TriggerGameOver(string capturedBy = "a guard")
    {
        if (IsGameEnded) return;

        IsGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log($"[GameManager] GAME OVER: Captured by {capturedBy}.");
        OnGameOver?.Invoke($"Captured by {capturedBy}");
    }

    public void TriggerVictory()
    {
        if (IsGameEnded) return;

        IsGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log("[GameManager] MISSION COMPLETE! Extraction successful.");
        OnVictory?.Invoke();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}