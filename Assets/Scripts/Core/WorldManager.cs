using UnityEngine;
using VoxelCraft.Terrain;
using VoxelCraft.Voxel;
using System.Collections.Generic;

namespace VoxelCraft.Core
{
    /// <summary>
    /// Manages the voxel world, chunk loading/unloading
    /// </summary>
    public class WorldManager
    {
        private ChunkManager chunkManager;
        private TerrainGenerator terrainGenerator;
        private int renderDistance;
        private Dictionary<Vector3Int, Chunk> loadedChunks = new Dictionary<Vector3Int, Chunk>();
        private Vector3Int lastPlayerChunkPos = Vector3Int.zero;

        public WorldManager(ChunkManager chunkManager, TerrainGenerator terrainGenerator, int renderDistance)
        {
            this.chunkManager = chunkManager;
            this.terrainGenerator = terrainGenerator;
            this.renderDistance = renderDistance;
        }

        public void Update()
        {
            UpdateChunksAroundPlayer();
        }

        private void UpdateChunksAroundPlayer()
        {
            Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (playerTransform == null) return;

            Vector3Int playerChunkPos = GetChunkCoordinate(playerTransform.position);

            if (playerChunkPos == lastPlayerChunkPos) return;
            lastPlayerChunkPos = playerChunkPos;

            // Load new chunks
            for (int x = -renderDistance; x <= renderDistance; x++)
            {
                for (int z = -renderDistance; z <= renderDistance; z++)
                {
                    Vector3Int chunkPos = new Vector3Int(
                        playerChunkPos.x + x,
                        0,
                        playerChunkPos.z + z
                    );

                    if (!loadedChunks.ContainsKey(chunkPos))
                    {
                        LoadChunk(chunkPos);
                    }
                }
            }

            // Unload distant chunks
            List<Vector3Int> chunksToUnload = new List<Vector3Int>();
            foreach (var chunkPos in loadedChunks.Keys)
            {
                if (Vector3Int.Distance(chunkPos, playerChunkPos) > renderDistance + 2)
                {
                    chunksToUnload.Add(chunkPos);
                }
            }

            foreach (var chunkPos in chunksToUnload)
            {
                UnloadChunk(chunkPos);
            }
        }

        private void LoadChunk(Vector3Int chunkPos)
        {
            Chunk chunk = terrainGenerator.GenerateChunk(chunkPos);
            loadedChunks[chunkPos] = chunk;
            chunkManager.RenderChunk(chunk);
        }

        private void UnloadChunk(Vector3Int chunkPos)
        {
            if (loadedChunks.TryGetValue(chunkPos, out Chunk chunk))
            {
                chunkManager.DestroyChunk(chunk);
                loadedChunks.Remove(chunkPos);
            }
        }

        private Vector3Int GetChunkCoordinate(Vector3 worldPosition)
        {
            return new Vector3Int(
                Mathf.FloorToInt(worldPosition.x / Constants.CHUNK_WIDTH),
                0,
                Mathf.FloorToInt(worldPosition.z / Constants.CHUNK_DEPTH)
            );
        }

        public Block GetBlock(Vector3Int worldPos)
        {
            Vector3Int chunkPos = GetChunkCoordinate(worldPos);
            if (loadedChunks.TryGetValue(chunkPos, out Chunk chunk))
            {
                Vector3Int localPos = worldPos - chunkPos * new Vector3Int(Constants.CHUNK_WIDTH, 1, Constants.CHUNK_DEPTH);
                return chunk.GetBlock(localPos);
            }
            return new Block { type = BlockType.Air };
        }

        public void SetBlock(Vector3Int worldPos, BlockType blockType)
        {
            Vector3Int chunkPos = GetChunkCoordinate(worldPos);
            if (loadedChunks.TryGetValue(chunkPos, out Chunk chunk))
            {
                Vector3Int localPos = worldPos - chunkPos * new Vector3Int(Constants.CHUNK_WIDTH, 1, Constants.CHUNK_DEPTH);
                chunk.SetBlock(localPos, blockType);
                chunkManager.RenderChunk(chunk);

                // Update neighboring chunks if block is on edge
                if (localPos.x == 0 || localPos.x == Constants.CHUNK_WIDTH - 1 || 
                    localPos.z == 0 || localPos.z == Constants.CHUNK_DEPTH - 1)
                {
                    UpdateNeighboringChunks(chunkPos);
                }
            }
        }

        private void UpdateNeighboringChunks(Vector3Int chunkPos)
        {
            Vector3Int[] neighbors = new Vector3Int[]
            {
                chunkPos + Vector3Int.right,
                chunkPos - Vector3Int.right,
                chunkPos + Vector3Int.forward,
                chunkPos - Vector3Int.forward
            };

            foreach (var neighbor in neighbors)
            {
                if (loadedChunks.TryGetValue(neighbor, out Chunk chunk))
                {
                    chunkManager.RenderChunk(chunk);
                }
            }
        }

        public void Cleanup()
        {
            foreach (var chunk in loadedChunks.Values)
            {
                chunkManager.DestroyChunk(chunk);
            }
            loadedChunks.Clear();
        }
    }
}
