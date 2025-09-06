
using System.Collections.Generic;
using System.Threading;
using Core.Blocks;
using Core.Voxel;
using UnityEngine;

namespace Core.Chunks
{
    public class Chunk
    {
        private ChunkCoordinates _chunkCoordinates;
        private GameObject _chunkObject;
        private MeshRenderer _meshRenderer;
        private MeshFilter _meshFilter;
        private MeshCollider _meshCollider;

        private World _world;

        int _vertexIndex = 0;
        readonly List<Vector3> _vertices = new();
        readonly List<int> _triangles = new();
        readonly List<Vector2> _uvs = new();

        public Vector3 Position;

        private bool _isActive;
        private bool isVoxelMapPopulated = false;
        private bool generateOnLoad;

        private byte[,,] _voxelMap;

        public Chunk(ChunkCoordinates coordinates, World world, bool generateOnLoad)
        {
            _chunkCoordinates = coordinates;
            _world = world;
            _isActive = true;
            this.generateOnLoad = generateOnLoad;
            _voxelMap = new byte[VoxelData.ChunkWidth, VoxelData.ChunkHeight, VoxelData.ChunkWidth];
            Init();
        }

        public void Init()
        {
            _chunkObject = new GameObject($"Chunk-{_chunkCoordinates.X}-{_chunkCoordinates.Z}");

            _meshRenderer = _chunkObject.AddComponent<MeshRenderer>();
            _meshFilter = _chunkObject.AddComponent<MeshFilter>();
            _meshCollider = _chunkObject.AddComponent<MeshCollider>();

            _meshRenderer.material = GetWorld.GetWorldMaterial;
            _chunkObject.transform.SetParent(GetWorld.transform);
            _chunkObject.transform.position = new Vector3(_chunkCoordinates.X * VoxelData.ChunkWidth, 0f,
                _chunkCoordinates.Z * VoxelData.ChunkWidth);

            Position = _chunkObject.transform.position;

            if (_world.GetWorldMaterial != null)
            {
                _meshRenderer.material = _world.GetWorldMaterial;
            }

            PopulateVoxelMap();

            if (generateOnLoad)
            {
                InitiateChunkMesh();
            }
        }

        void PopulateVoxelMap()
        {
            Vector3 chunkPosition = Position;
            for (int y = 0; y < VoxelData.ChunkHeight; y++)
            {
                for (int x = 0; x < VoxelData.ChunkWidth; x++)
                {
                    for (int z = 0; z < VoxelData.ChunkWidth; z++)
                    {
                        _voxelMap[x, y, z] =
                            GetWorld.GetVoxel(new Vector3(x + chunkPosition.x, y, z + chunkPosition.z));
                    }
                }
            }

            isVoxelMapPopulated = true;
        }

        public void SetVoxelMap(byte[,,] newVoxelMap)
        {
            _voxelMap = newVoxelMap;
        }

        public void InitiateChunkMesh()
        {
            CreateMesh();
        }

        bool IsVoxelInChunk(int x, int y, int z)
        {
            if (x < 0 || x > VoxelData.ChunkWidth - 1 || y < 0 || y > VoxelData.ChunkHeight - 1 || z < 0 ||
                z > VoxelData.ChunkWidth - 1)
                return false;
            return true;
        }

        bool CheckVoxel(Vector3 pos)
        {
            int x = (int)pos.x, y = (int)pos.y, z = (int)pos.z;

            if (!IsVoxelInChunk(x, y, z))
                return GetWorld.CheckForVoxel(pos + Position);

            return GetWorld.GetWorldBlocks[_voxelMap[x, y, z]].IsBlockSolid;
        }

        public byte GetVoxelFromGlobalVector3(Vector3 pos)
        {
            int xCheck = Mathf.FloorToInt(pos.x - Position.x);
            int yCheck = Mathf.FloorToInt(pos.y);
            int zCheck = Mathf.FloorToInt(pos.z - Position.z);

            xCheck = Mathf.Clamp(xCheck, 0, VoxelData.ChunkWidth - 1);
            yCheck = Mathf.Clamp(yCheck, 0, VoxelData.ChunkHeight - 1);
            zCheck = Mathf.Clamp(zCheck, 0, VoxelData.ChunkWidth - 1);

            return _voxelMap[xCheck, yCheck, zCheck];
        }

        void AddVoxelDataToChunk(Vector3 pos)
        {
            int x = (int)pos.x, y = (int)pos.y, z = (int)pos.z;
            byte blockId = _voxelMap[x, y, z];

            bool isTransparent = GetWorld.GetWorldBlocks[blockId].IsBlockTransparent;

            for (int p = 0; p < 6; p++)
            {
                if (CheckVoxel(pos + VoxelData.faceChecks[p])) continue;

                int vertexBase = _vertexIndex;
                for (int i = 0; i < 4; i++)
                {
                    _vertices.Add(pos + VoxelData.voxelVerts[VoxelData.voxelTris[p, i]]);
                }

                AddTexture(_world.GetWorldBlocks[blockId].GetTextureID(p));

                if (!isTransparent)
                {
                    _triangles.Add(vertexBase);
                    _triangles.Add(vertexBase + 1);
                    _triangles.Add(vertexBase + 2);
                    _triangles.Add(vertexBase + 2);
                    _triangles.Add(vertexBase + 1);
                    _triangles.Add(vertexBase + 3);
                }

                _vertexIndex += 4;
            }
        }

        void CreateMesh()
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            int vertexIndex = 0;

            for (int x = 0; x < VoxelData.ChunkWidth; x++)
            {
                for (int y = 0; y < VoxelData.ChunkHeight; y++)
                {
                    for (int z = 0; z < VoxelData.ChunkWidth; z++)
                    {
                        byte block = _voxelMap[x, y, z];

                        if (block != 0)
                        {
                            var blockType = BlockTypeRegistry.GetBlockType(block);
                            if (blockType == null) continue;

                            Vector3 blockPos = new Vector3(x, y, z);

                            for (int face = 0; face < 6; face++)
                            {
                                int nx = x + (int)VoxelData.faceChecks[face].x;
                                int ny = y + (int)VoxelData.faceChecks[face].y;
                                int nz = z + (int)VoxelData.faceChecks[face].z;

                                bool drawFace = false;

                                if (!IsVoxelInChunk(nx, ny, nz))
                                {
                                    drawFace = true;
                                }
                                else if (_voxelMap[nx, ny, nz] == 0)
                                {
                                    drawFace = true;
                                }

                                if (drawFace)
                                {
                                    Vector2 textureOffset = blockType.GetTextureOffset(face);

                                    for (int i = 0; i < 4; i++)
                                    {
                                        Vector3 vertex = VoxelData.voxelVerts[VoxelData.voxelTris[face, i]];
                                        vertices.Add(blockPos + vertex);

                                        Vector2 baseUV = VoxelData.voxelUvs[i];
                                        Vector2 uv = new Vector2(
                                            textureOffset.x + baseUV.x * VoxelData.NormalizedBlockTextureSize,
                                            textureOffset.y + baseUV.y * VoxelData.NormalizedBlockTextureSize);
                                        uvs.Add(uv);
                                    }

                                    triangles.Add(vertexIndex + 0);
                                    triangles.Add(vertexIndex + 1);
                                    triangles.Add(vertexIndex + 2);

                                    triangles.Add(vertexIndex + 2);
                                    triangles.Add(vertexIndex + 1);
                                    triangles.Add(vertexIndex + 3);

                                    vertexIndex += 4;
                                }
                            }
                        }
                    }
                }
            }

            if (vertices.Count > 0)
            {
                Mesh mesh = new Mesh
                {
                    vertices = vertices.ToArray(),
                    triangles = triangles.ToArray(),
                    uv = uvs.ToArray()
                };

                mesh.RecalculateNormals();

                _meshFilter.mesh = mesh;
                _meshCollider.sharedMesh = mesh;
            }
        }

        void AddTexture(int textureId)
        {
            float y = textureId / VoxelData.TextureAtlasSizeInBlocks;
            float x = textureId - (y * VoxelData.TextureAtlasSizeInBlocks);

            x *= VoxelData.NormalizedBlockTextureSize;
            y *= VoxelData.NormalizedBlockTextureSize;

            y = 1f - y - VoxelData.NormalizedBlockTextureSize;
            
            _uvs.Add(new Vector2(x, y));
            _uvs.Add(new Vector2(x, y + VoxelData.NormalizedBlockTextureSize));
            _uvs.Add(new Vector2(x + VoxelData.NormalizedBlockTextureSize, y));
            _uvs.Add(new Vector2(x + VoxelData.NormalizedBlockTextureSize, y + VoxelData.NormalizedBlockTextureSize));
        }
        
        public World GetWorld => _world;
        
        public bool IsEditable => true;
        
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                if (_chunkObject != null)
                    _chunkObject.SetActive(value);
            }
        }
    }
}