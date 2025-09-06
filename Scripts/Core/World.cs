using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Core.Blocks;
using Core.Chunks;
using Core.Voxel;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Core
{
    public class World : MonoBehaviour
    {
        [Header("World Seed")]
        [SerializeField] private int seed;
        
        [Header("Finite World Generation")]
        [SerializeField] private bool isFiniteWorld;

        [Header("Biomes")] 
        [SerializeField] private BiomeObject biomeObject;
        
        [Header("Player Reference")]
        [SerializeField] private GameObject playerReference;
        
        [Header("World Material for Block Registration")]
        [SerializeField] private Material material;
        
        [Header("World Block Array for Valid Blocks for Terrain Generation")]
        [SerializeField] private BlockType[] blocks;

        private ChunkCoordinates lastPlayerChunk;
        
        private ConcurrentQueue<ChunkTaskData> chunkDataQueue = new();
        private Dictionary<(int, int), Chunk> worldChunks = new();

        private PlayerSpawner _playerSpawner;

        private void Awake()
        {
            _playerSpawner = GetComponent<PlayerSpawner>();
            GenerateWorld();
        }

        private void Start()
        {
            Random.InitState(seed);
            
            PlacePlayerLocation();
            
            if (playerReference != null)
                lastPlayerChunk = GetChunkCordsFromVector3(playerReference.transform.position);
            
            StartCoroutine(CreateChunks());
        }

        private void Update()
        {
            if (playerReference == null)
                return;
            
            CheckViewDistance();

            ChunkCoordinates currentPlayerChunk = GetChunkCordsFromVector3(playerReference.transform.position);
            if (!currentPlayerChunk.Equals(lastPlayerChunk))
            {
                if (isFiniteWorld)
                    return;
                
                lastPlayerChunk = currentPlayerChunk;
                StartCoroutine(CreateChunks());
            }
        }

        public void GenerateWorld()
        {
            for (int x = 0; x < VoxelData.WorldSizeInChunks; x++)
            {
                for (int z = 0; z < VoxelData.WorldSizeInChunks; z++)
                {
                    ChunkCoordinates coords = new ChunkCoordinates(x, z);
                    CreateChunk(coords);
                }
            }
        }
        
        public void CreateChunk(ChunkCoordinates coords)
        {
            if (!worldChunks.ContainsKey((coords.X, coords.Z)))
            {
                Chunk newChunk = new Chunk(coords, this, true);
                worldChunks.Add((coords.X, coords.Z), newChunk);
            }
        }

        public IEnumerator CreateChunks()
        {
            if (playerReference == null)
            {
                yield break;
            }

            IEnumerable<ChunkCoordinates> chunksToCreate = GetChunksInRange(GetChunkCordsFromVector3(playerReference.transform.position));

            int chunksPerFrame = 0;
            int maxChunksPerFrame = 3;

            foreach (ChunkCoordinates coords in chunksToCreate)
            {
                if (!worldChunks.ContainsKey((coords.X, coords.Z)))
                {
                    CreateChunk(coords);
                    chunksPerFrame++;

                    if (chunksPerFrame >= maxChunksPerFrame)
                    {
                        chunksPerFrame = 0;
                        yield return null;
                    }
                }
            }
        }

        public void PlacePlayerLocation()
        {
            if (playerReference != null)
            {
                float spawnX = (VoxelData.WorldSizeInChunks * VoxelData.ChunkWidth) / 2f;
                float spawnZ = (VoxelData.WorldSizeInChunks * VoxelData.ChunkWidth) / 2f;
                float spawnY = VoxelData.ChunkHeight;
                playerReference.transform.position = new Vector3(spawnX, spawnY, spawnZ);
            }
        }

        public ChunkCoordinates GetChunkCordsFromVector3(Vector3 pos)
        {
            int x = Mathf.FloorToInt(pos.x) / VoxelData.ChunkWidth;
            int z = Mathf.FloorToInt(pos.z) / VoxelData.ChunkWidth;
            return new ChunkCoordinates(x, z);
        }
        
        public IEnumerable<ChunkCoordinates> GetChunksInRange(ChunkCoordinates playerChunk)
        {
            int viewDistance = VoxelData.ViewDistanceInChunks;
            for (int x = playerChunk.X - viewDistance; x <= playerChunk.X + viewDistance; x++)
            {
                for (int z = playerChunk.Z - viewDistance; z <= playerChunk.Z + viewDistance; z++)
                {
                    yield return new ChunkCoordinates(x, z);
                }
            }
        }

        private void CheckViewDistance()
        {
            ChunkCoordinates playerChunkCoords = GetChunkCordsFromVector3(playerReference.transform.position);
            int viewDistance = VoxelData.ViewDistanceInChunks;

            foreach (var kvp in worldChunks)
            {
                (int chunkX, int chunkZ) = kvp.Key;
                Chunk chunk = kvp.Value;

                int distanceX = Mathf.Abs(chunkX - playerChunkCoords.X);
                int distanceZ = Mathf.Abs(chunkZ - playerChunkCoords.Z);

                if (distanceX <= viewDistance && distanceZ <= viewDistance)
                {
                    if (chunk != null)
                        chunk.IsActive = true;
                }
                else
                {
                    if (chunk != null)
                        chunk.IsActive = false;
                }
            }
        }

        public bool CheckForVoxel(Vector3 pos)
        {
            ChunkCoordinates thisChunk = new ChunkCoordinates(pos);

            if (pos.y < 0 || pos.y > VoxelData.ChunkHeight)
                return false;

            if (worldChunks.TryGetValue((thisChunk.X, thisChunk.Z), out Chunk chunk) && chunk != null && chunk.IsEditable)
            {
                int voxelIndex = chunk.GetVoxelFromGlobalVector3(pos);
                return GetWorldBlocks[voxelIndex].IsBlockSolid;
            }

            return GetWorldBlocks[GetVoxel(pos)].IsBlockSolid;
        }
        
        public bool CheckForVoxelTransparent(Vector3 pos)
        {
            ChunkCoordinates thisChunk = new ChunkCoordinates(pos);

            if (pos.y < 0 || pos.y > VoxelData.ChunkHeight)
                return false;

            if (worldChunks.TryGetValue((thisChunk.X, thisChunk.Z), out Chunk chunk) && chunk != null && chunk.IsEditable)
            {
                int voxelIndex = chunk.GetVoxelFromGlobalVector3(pos);
                return GetWorldBlocks[voxelIndex].IsBlockTransparent;
            }

            return GetWorldBlocks[GetVoxel(pos)].IsBlockTransparent;
        }

        public byte GetVoxel(Vector3 pos)
        {
            int yPos = Mathf.FloorToInt(pos.y);

            if (!IsVoxelInWorld(pos))
                return 0;

            if (yPos == 0)
                return 1;

            int terrainHeight;
            int solidGroundHeight;
            float terrainScale;

            if (biomeObject != null)
            {
                terrainHeight = Mathf.FloorToInt(biomeObject.terrainHeight *
                                                 Noise.Get2DPerlin(new Vector2(pos.x, pos.z), 0, biomeObject.terrainScale))
                                + biomeObject.solidGroundHeight;
                solidGroundHeight = biomeObject.solidGroundHeight;
                terrainScale = biomeObject.terrainScale;
            }
            else
            {
                solidGroundHeight = 32;
                terrainHeight = Mathf.FloorToInt(16 * Noise.Get2DPerlin(new Vector2(pos.x, pos.z), 0, 0.1f)) + solidGroundHeight;
                terrainScale = 0.1f;
            }

            byte voxelValue = 2;

            if (yPos == terrainHeight)
                voxelValue = 3;
            else if (yPos < terrainHeight && yPos >= terrainHeight - 4)
                voxelValue = 5;
            else if (yPos > terrainHeight)
                return 0;

            if (voxelValue == 2 && biomeObject != null && biomeObject.lodes != null)
            {
                foreach (var lode in biomeObject.lodes)
                {
                    if (yPos < terrainHeight - 4 &&
                        yPos >= lode.minHeight && yPos <= lode.maxHeight)
                    {
                        if (Noise.Get3DPerlin(pos, lode.noiseOffset, lode.scale, lode.threshold))
                            voxelValue = lode.blockID;
                    }
                }
            }

            return voxelValue;
        }

        bool IsChunkInWorld(ChunkCoordinates chunkCoordinates)
        {
            return chunkCoordinates != null &&
                   chunkCoordinates.X >= 0 && chunkCoordinates.X < VoxelData.WorldSizeInChunks &&
                   chunkCoordinates.Z >= 0 && chunkCoordinates.Z < VoxelData.WorldSizeInChunks;
        }

        bool IsVoxelInWorld(Vector3 pos)
        {
            return pos.y >= 0 && pos.y < VoxelData.ChunkHeight;
        }

        private bool IsPlayerAtEdge(ChunkCoordinates playerChunkCoords)
        {
            int viewDistance = VoxelData.ViewDistanceInChunks;
            for (int x = playerChunkCoords.X - viewDistance; x <= playerChunkCoords.X + viewDistance; x++)
            {
                for (int z = playerChunkCoords.Z - viewDistance; z <= playerChunkCoords.Z + viewDistance; z++)
                {
                    if (!worldChunks.ContainsKey((x, z)))
                        return true;
                }
            }
            return false;
        }

        public Material GetWorldMaterial => material;
        public BlockType[] GetWorldBlocks => BlockTypeRegistry.BlockTypes.Values.ToArray();
        public Dictionary<(int, int), Chunk> GetWorldChunks => worldChunks;
    }
}