using UnityEngine;

public class ExtractionZone : MonoBehaviour
{
    [Header("Feedback visual")]
    [SerializeField] private Renderer zoneRenderer;
    [SerializeField] private Color lockedColor = new Color(1f, 0.2f, 0.2f, 0.4f);
    [SerializeField] private Color unlockedColor = new Color(0.2f, 1f, 0.3f, 0.4f);

    private bool isUnlocked = false;

    private void Start()
    {
        if (zoneRenderer == null)
            zoneRenderer = GetComponent<Renderer>();

        SetColor(lockedColor);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnExtractionUnlocked += UnlockZone;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnExtractionUnlocked -= UnlockZone;
        }
    }

    private void UnlockZone()
    {
        isUnlocked = true;
        SetColor(unlockedColor);
    }

    private void SetColor(Color color)
    {
        if (zoneRenderer != null)
        {
            zoneRenderer.material.color = color;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (isUnlocked && GameManager.Instance != null)
        {
            GameManager.Instance.TriggerVictory();
        }
        else
        {
            Debug.Log("[ExtractionZone] Bloqueada: necesitas las 4 tarjetas de acceso.");
        }
    }
}