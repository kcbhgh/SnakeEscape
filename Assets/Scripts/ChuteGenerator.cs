using System.Collections.Generic;
using UnityEngine;

public class ChuteGenerator : MonoBehaviour
{
    [Header("Chunk Prefabs")]
    public LevelChunk startingChunkPrefab; // Optional safe zone at the top
    public List<LevelChunk> randomChunkPrefabs;
    public LevelChunk endingChunkPrefab;   // Optional finish line / boss room

    [Header("Settings")]
    public Transform chuteStartPoint;

    [Header("Goal Stage Settings")]
    public PlayerRespawn playerRespawnScript;
    public GameObject SuccessCanvas;
    public GameObject PlayerCanvas;

    void Start()
    {
        GenerateChute();
    }

    public void GenerateChute()
    {
        // Track where the next chunk should attach
        Transform currentAttachPoint = chuteStartPoint;

        // 1. Spawn the guaranteed starting chunk (if assigned)
        if (startingChunkPrefab != null)
        {
            currentAttachPoint = SpawnChunk(startingChunkPrefab, currentAttachPoint);
        }

        // 2. Copy and shuffle the middle chunks
        List<LevelChunk> shuffledChunks = new List<LevelChunk>(randomChunkPrefabs);
        ShuffleList(shuffledChunks);

        // 3. Snap all shuffled chunks together end-to-end
        foreach (LevelChunk chunkPrefab in shuffledChunks)
        {
            currentAttachPoint = SpawnChunk(chunkPrefab, currentAttachPoint);
        }

        // 4. Spawn the guaranteed ending chunk (if assigned)
        if (endingChunkPrefab != null)
        {
            LevelChunk spawnedEndChunk = Instantiate(endingChunkPrefab, transform);
            spawnedEndChunk.AlignTo(currentAttachPoint);

            // Grab your goal script from the spawned chunk (or its children) and pass values
            SuccessScript goal = spawnedEndChunk.GetComponentInChildren<SuccessScript>();
            if (goal != null)
            {
                goal.SetupGoal(playerRespawnScript, SuccessCanvas, PlayerCanvas);
            }
        }
    }

    private Transform SpawnChunk(LevelChunk prefab, Transform attachPoint)
    {
        // Spawn the chunk first
        LevelChunk spawnedChunk = Instantiate(prefab, transform);

        // Snap its startSocket to the previous chunk's endSocket
        spawnedChunk.AlignTo(attachPoint);

        // Return this chunk's exit socket for the next piece
        return spawnedChunk.endSocket;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
