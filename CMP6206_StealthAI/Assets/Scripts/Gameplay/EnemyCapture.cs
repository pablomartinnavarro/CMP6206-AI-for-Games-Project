using UnityEngine;

public class EnemyCapture : MonoBehaviour
{
    [SerializeField] private string enemyLabel = "un guardia";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver(enemyLabel);
        }
    }
}