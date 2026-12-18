using UnityEngine;

public class PauseScript : MonoBehaviour
{
    private bool isPaused = false;

    // Assign this to your Pause button's OnClick() event
    public void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
    }

    // Assign this to a Resume button's OnClick() event
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Optional: Assign this to a single button that toggles between pause and play
    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }
}
