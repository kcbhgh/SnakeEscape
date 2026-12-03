using TMPro;
using UnityEngine;
using System.Collections;

public class SuccessScript : MonoBehaviour
{
    public PlayerRespawn playerRespawnScript;
    public GameObject SuccessCanvas;
    public GameObject PlayerCanvas;


    public void SetupGoal(PlayerRespawn respawn, GameObject Success, GameObject Player)
    {
        playerRespawnScript = respawn;
        SuccessCanvas = Success;
        PlayerCanvas = Player;
    }
    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("You Win");
            PlayerCanvas.SetActive(false);
            SuccessCanvas.SetActive(true);
            //if (playerRespawnScript != null)
            //{
            //    StartCoroutine(RespawnDelay(3f));
            //}
            
            
        }
    }
    private IEnumerator RespawnDelay(float delay)
    {
        // Wait for the specified number of seconds
        yield return new WaitForSeconds(delay);

        playerRespawnScript.Respawn();
    }
}
