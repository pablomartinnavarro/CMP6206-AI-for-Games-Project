using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuración de la misión")]
    [SerializeField] private int totalKeycards = 4;

    public int TotalKeycards => totalKeycards;
    public int CollectedKeycards { get; private set; }
    public bool AllKeycardsCollected => CollectedKeycards >= totalKeycards;
    public bool IsGameEnded { get; private set; }

    // Eventos para desacoplar la lógica del HUD y la zona de extracción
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
        Time.timeScale = 1f; // Asegura que la escena arranca sin pausa tras reiniciar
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
        Debug.Log($"[GameManager] Tarjeta recogida: {CollectedKeycards}/{totalKeycards}");
        OnKeycardsChanged?.Invoke(CollectedKeycards, totalKeycards);

        if (AllKeycardsCollected)
        {
            Debug.Log("[GameManager] ¡Todas las tarjetas recogidas! Zona de extracción desbloqueada.");
            OnExtractionUnlocked?.Invoke();
        }
    }

    public void TriggerGameOver(string capturedBy = "un guardia")
    {
        if (IsGameEnded) return;

        IsGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log($"[GameManager] GAME OVER: Capturado por {capturedBy}.");
        OnGameOver?.Invoke($"Capturado por {capturedBy}");
    }

    public void TriggerVictory()
    {
        if (IsGameEnded) return;

        IsGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log("[GameManager] ¡MISIÓN COMPLETADA! Extracción exitosa.");
        OnVictory?.Invoke();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}