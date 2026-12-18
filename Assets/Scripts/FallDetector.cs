using UnityEngine;

public class FallDetector : MonoBehaviour
{
    [Header("Fall Settings")]
    [Tooltip("The Y-coordinate threshold that triggers losing a life.")]
    public float fallThreshold = -10f;

    [Header("References")]
    public LivesManager livesManager;

    private bool hasFallen = false;

    void Start()
    {
        // Automatically finds the LivesManager in the scene if not assigned in the Inspector
        if (livesManager == null)
        {
            livesManager = FindFirstObjectByType<LivesManager>();
        }
    }

    void Update()
    {
        // Check if the player's Y position drops below the threshold
        if (transform.position.y < fallThreshold && !hasFallen)
        {
            hasFallen = true;
            TriggerFall();
        }
    }

    private void TriggerFall()
    {
        if (livesManager != null)
        {
            livesManager.Fall();
        }
        else
        {
            Debug.LogWarning("LivesManager reference is missing on " + gameObject.name);
        }
    }

    // Call this method when respawning the player so they can trigger a fall again
    public void ResetFallState()
    {
        hasFallen = false;
    }
}
