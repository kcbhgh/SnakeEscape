using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    private Rigidbody rb;
    public FallDetector detector;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Respawn()
    {
        transform.position = respawnPoint.position;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero; // Use rb.velocity in older Unity versions
            rb.angularVelocity = Vector3.zero;
        }

        detector.ResetFallState();
    }
}

//using UnityEngine;

//public class PlayerRespawn : MonoBehaviour
//{
//    public Transform respawnPoint;

//    public void Respawn()
//    {
//        transform.position =
//            respawnPoint.position;
//    }


//}