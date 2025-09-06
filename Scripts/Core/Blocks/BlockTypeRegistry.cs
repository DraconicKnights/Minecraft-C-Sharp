using System.Collections.Generic;

namespace Core.Blocks
{
    /// <summary>
    /// BlockTypeRegistry
    /// Home of block types
    /// </summary>
    public static class BlockTypeRegistry
    {
        public static Dictionary<byte, BlockType> BlockTypes = new();

        /// <summary>
        /// Block Types are registered here.
        /// </summary>
        static BlockTypeRegistry()
        {
            BlockTypes.Add(0, new BlockType()
            {
                BlockName = "Air",
                IsBlockSolid = false,
                IsBlockTransparent = true,
                BlockIcon = null,
                backFaceTexture = 0,
                frontFaceTexture = 0,
                topFaceTexture = 0,
                bottomFaceTexture = 0,
                leftFaceTexture = 0,
                rightFaceTexture = 0,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(1, new BlockType()
            {
                BlockName = "Bedrock",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 9,
                frontFaceTexture = 9,
                topFaceTexture = 9,
                bottomFaceTexture = 9,
                leftFaceTexture = 9,
                rightFaceTexture = 9,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(2, new BlockType()
            {
                BlockName = "Stone",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 0,
                frontFaceTexture = 0,
                topFaceTexture = 0,
                bottomFaceTexture = 0,
                leftFaceTexture = 0,
                rightFaceTexture = 0,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(3, new BlockType()
            {
                BlockName = "Grass",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 2,
                frontFaceTexture = 2,
                topFaceTexture = 7,
                bottomFaceTexture = 1,
                leftFaceTexture = 2,
                rightFaceTexture = 2,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(4, new BlockType()
            {
                BlockName = "Sand",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 10,
                frontFaceTexture = 10,
                topFaceTexture = 10,
                bottomFaceTexture = 10,
                leftFaceTexture = 10,
                rightFaceTexture = 10,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(5, new BlockType()
            {
                BlockName = "Dirt",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 1,
                frontFaceTexture = 1,
                topFaceTexture = 1,
                bottomFaceTexture = 1,
                leftFaceTexture = 1,
                rightFaceTexture = 1,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
            
            BlockTypes.Add(6, new BlockType()
            {
                BlockName = "Coal",
                IsBlockSolid = true,
                IsBlockTransparent = false,
                BlockIcon = null,
                backFaceTexture = 3,
                frontFaceTexture = 3,
                topFaceTexture = 3,
                bottomFaceTexture = 3,
                leftFaceTexture = 3,
                rightFaceTexture = 3,
                BlockHardness = 0,
                BlockResistance = 0,
                ExplosionRessistance = 0f,
            });
        }
        
        /// <summary>
        /// Returns the block type by it's identifier.
        /// We use bytes as they are better for storing with networking
        /// We can use a total type of 256 blocks
        /// </summary>
        public static BlockType GetBlockType(byte id)
        {
            return BlockTypes.GetValueOrDefault(id);
        }

    }
}