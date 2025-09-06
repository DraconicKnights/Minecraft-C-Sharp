using Core.Voxel;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    private Vector3 spawnPos;
    
    public void SpawnPlayer(GameObject playerObject)
    {
        // Set the spawnPos to the center of your world + additional height
        spawnPos = new Vector3((VoxelData.WorldSizeInChunks * VoxelData.ChunkWidth) / 2f, VoxelData.ChunkHeight + 2f, (VoxelData.WorldSizeInChunks * VoxelData.ChunkWidth) / 2f);
        
        Rigidbody playerRigidbody = playerObject.GetComponent<Rigidbody>();

        /*// Temporarily disable interpolation
        playerRigidbody.interpolation = RigidbodyInterpolation.None;

        // Logic for position and rotation setup
        playerObject.transform.position = spawnPos;

        // Enable interpolation after setup
        playerRigidbody.interpolation = RigidbodyInterpolation.Interpolate; //Or Extrapolate based on your needs*/
    }
}