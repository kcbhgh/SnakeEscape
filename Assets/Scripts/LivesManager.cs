using UnityEngine;
using System.Collections;
using TMPro;

public class LivesManager : MonoBehaviour
{
    public int lives = 3;
    public GameObject FailCanvas;
    public TMP_Text livesText;
    public GameObject PlayerCanvas;

    // 1. Add a public field for the player's respawn script
    public PlayerRespawn playerRespawnScript;

    void Start()
    {
        UpdateLivesUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateLivesUI();

        if (lives <= 0)
        {
            Debug.Log("Game Over");
            PlayerCanvas.SetActive(false);
            // You can trigger your game over logic here
            if (playerRespawnScript != null)
            {
                playerRespawnScript.Respawn();
                lives = 3;
                FailCanvas.SetActive(true);
                
                
                UpdateLivesUI();
            }
        }
        
    }

    public void Fall()
    {
        lives = 0;
        Debug.Log("Game Over");
        PlayerCanvas.SetActive(false);
        // You can trigger your game over logic here
        if (playerRespawnScript != null)
        {
            playerRespawnScript.Respawn();
            lives = 3;
            FailCanvas.SetActive(true);


            UpdateLivesUI();
        }
    }
   
    void UpdateLivesUI()
    {
        livesText.text = " " + lives + " ";
    }
}
