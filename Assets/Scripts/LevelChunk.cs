using UnityEngine;

public class LevelChunk : MonoBehaviour
{
    [Tooltip("Empty GameObject placed at the exact entrance of this chunk.")]
    public Transform startSocket;

    [Tooltip("Empty GameObject placed at the exact exit of this chunk.")]
    public Transform endSocket;

    public void AlignTo(Transform targetExit)
    {
        // 1. Match the rotation first so local offsets calculate properly
        Quaternion rotationOffset = targetExit.rotation * Quaternion.Inverse(startSocket.localRotation);
        transform.rotation = rotationOffset;

        // 2. Move the root object so startSocket lands exactly on targetExit
        Vector3 positionOffset = targetExit.position - startSocket.position;
        transform.position += positionOffset;
    }
}
