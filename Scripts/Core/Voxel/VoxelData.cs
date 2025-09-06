using System.Collections.Generic;
using UnityEngine;

namespace Core.Voxel
{
    /// <summary>
    /// VoxelData
    /// This is used for the core values of the voxel engine.
    /// </summary>
    public class VoxelData
    {
        public const int ChunkWidth = 32;
        public const int ChunkHeight = 128;
        public const int WorldSizeInChunks = 15;
        public const int ViewDistanceInChunks = 8; 

        public static int WorldSizeInBlocks => WorldSizeInChunks * ChunkWidth;

        public static readonly int TextureAtlasSizeInBlocks = 4;
        public static float NormalizedBlockTextureSize => 1f / (float)TextureAtlasSizeInBlocks;
        
        public static readonly IReadOnlyList<Vector3> voxelVerts = new List<Vector3>()
        {
            new Vector3(0.0f, 0.0f, 0.0f),
            new Vector3(1.0f, 0.0f, 0.0f),
            new Vector3(1.0f, 1.0f, 0.0f),
            new Vector3(0.0f, 1.0f, 0.0f),
            new Vector3(0.0f, 0.0f, 1.0f),
            new Vector3(1.0f, 0.0f, 1.0f),
            new Vector3(1.0f, 1.0f, 1.0f),
            new Vector3(0.0f, 1.0f, 1.0f),
        };

        public static readonly IReadOnlyList<Vector3> faceChecks = new List<Vector3>()
        {
            new Vector3(0.0f, 0.0f, -1.0f),
            new Vector3(0.0f, 0.0f, 1.0f),
            new Vector3(0.0f, 1.0f, 0.0f),
            new Vector3(0.0f, -1.0f, 0.0f),
            new Vector3(-1.0f, 0.0f, 0.0f),
            new Vector3(1.0f, 0.0f, 0.0f),
        };

        public static readonly int[,] voxelTris =
        {
            {0, 3, 1, 2}, // Back Face
            {5, 6, 4, 7}, // Front Face
            {3, 7, 2, 6}, // Top Face
            {1, 5, 0, 4}, // Bottom Face
            {4, 7, 0, 3}, // Left Face
            {1, 2, 5, 6} // Right Face
        };
        
        public static readonly IReadOnlyList<Vector2> voxelUvs = new List<Vector2>() {

            new Vector2 (0.0f, 0.0f),
            new Vector2 (0.0f, 1.0f),
            new Vector2 (1.0f, 0.0f),
            new Vector2 (1.0f, 1.0f)

        };
    }
}