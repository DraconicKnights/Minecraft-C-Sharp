using UnityEngine;

namespace Core.Blocks
{
    [System.Serializable]
    public class BlockType
    {
        [Header("Block Core Values")]
        public string BlockName;
        public bool IsBlockSolid;
        public bool IsBlockTransparent;
        public Sprite BlockIcon;

        [Header("Texture Values")] 
        public byte backFaceTexture;
        public byte frontFaceTexture;
        public byte topFaceTexture;
        public byte bottomFaceTexture;
        public byte leftFaceTexture;
        public byte rightFaceTexture;
        
        [Header("Additional Properties")]
        public float BlockHardness;
        public float BlockResistance;
        public float ExplosionRessistance;

        public byte GetTextureID(int faceIndex)
        {
            return faceIndex switch
            {
                0 => backFaceTexture,
                1 => frontFaceTexture,
                2 => topFaceTexture,
                3 => bottomFaceTexture,
                4 => leftFaceTexture,
                5 => rightFaceTexture,
                _ => 0
            };
        }

        public Vector2 GetTextureOffset(int faceIndex)
        {
            byte textureId = GetTextureID(faceIndex);
            float y = textureId / Core.Voxel.VoxelData.TextureAtlasSizeInBlocks;
            float x = textureId - (y * Core.Voxel.VoxelData.TextureAtlasSizeInBlocks);
            
            x *= Core.Voxel.VoxelData.NormalizedBlockTextureSize;
            y *= Core.Voxel.VoxelData.NormalizedBlockTextureSize;
            
            y = 1f - y - Core.Voxel.VoxelData.NormalizedBlockTextureSize;
            
            return new Vector2(x, y);
        }
    }
}