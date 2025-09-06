using Core.Voxel;
using UnityEngine;

namespace Core.Chunks
{
    /// <summary>
    /// ChunkCoordinates
    /// </summary>
    public class ChunkCoordinates
    {
        public int X;
        public int Z;

        public ChunkCoordinates()
        {
            X = 0;
            Z = 0;
        }

        public ChunkCoordinates(int xCord, int zCord)
        {
            X = xCord;
            Z = zCord;
        }

        public ChunkCoordinates(Vector3 pos)
        {
            int xCheck = Mathf.FloorToInt(pos.x);
            int zCheck = Mathf.FloorToInt(pos.z);
            
            X = xCheck / VoxelData.ChunkWidth;
            Z = zCheck / VoxelData.ChunkWidth;
        }

        public bool Equals(ChunkCoordinates other)
        {
            if (other == null)
                return false;
            if (other.X == X && other.Z == Z)
                return true;
            return false;
        }
    }
}