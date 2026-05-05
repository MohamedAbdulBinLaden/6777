using UnityEngine;
using VoxelCraft.Voxel;

namespace VoxelCraft.Terrain
{
    /// <summary>
    /// Generates procedural terrain using Perlin noise
    /// </summary>
    public class TerrainGenerator
    {
        private const float SCALE = 100f;
        private const float HEIGHT_SCALE = 30f;
        private const int WATER_LEVEL = 62;
        private const int TREE_CHANCE = 15; // 1 in X chance

        public Chunk GenerateChunk(Vector3Int chunkPosition)
        {
            Chunk chunk = new Chunk(chunkPosition);
            
            for (int x = 0; x < Constants.CHUNK_WIDTH; x++)
            {
                for (int z = 0; z < Constants.CHUNK_DEPTH; z++)
                {
                    Vector3Int worldX = new Vector3Int(
                        chunkPosition.x * Constants.CHUNK_WIDTH + x,
                        0,
                        chunkPosition.z * Constants.CHUNK_DEPTH + z
                    );

                    int height = GetTerrainHeight(worldX.x, worldX.z);

                    for (int y = 0; y < Constants.CHUNK_HEIGHT; y++)
                    {
                        BlockType blockType = GetBlockType(y, height);
                        chunk.SetBlock(new Vector3Int(x, y, z), blockType);
                    }
                }
            }

            // Generate trees
            GenerateTrees(chunk, chunkPosition);

            return chunk;
        }

        private int GetTerrainHeight(int x, int z)
        {
            float noise = PerlinNoise.Noise(
                x / SCALE,
                z / SCALE,
                octaves: 4,
                persistence: 0.5f,
                lacunarity: 2f
            );
            
            return Mathf.FloorToInt((noise + 1f) / 2f * HEIGHT_SCALE + 50f);
        }

        private BlockType GetBlockType(int y, int height)
        {
            if (y == 0) return BlockType.Bedrock;
            if (y < height - 3) return BlockType.Stone;
            if (y < height - 1) return BlockType.Dirt;
            if (y == height - 1) return y < WATER_LEVEL ? BlockType.Dirt : BlockType.Grass;
            if (y < WATER_LEVEL) return BlockType.Water;
            return BlockType.Air;
        }

        private void GenerateTrees(Chunk chunk, Vector3Int chunkPosition)
        {
            for (int x = 0; x < Constants.CHUNK_WIDTH; x++)
            {
                for (int z = 0; z < Constants.CHUNK_DEPTH; z++)
                {
                    int worldX = chunkPosition.x * Constants.CHUNK_WIDTH + x;
                    int worldZ = chunkPosition.z * Constants.CHUNK_DEPTH + z;
                    
                    Block topBlock = chunk.GetBlock(new Vector3Int(x, Constants.CHUNK_HEIGHT - 1, z));
                    if (topBlock.type == BlockType.Grass)
                    {
                        // Use world position as seed for tree generation
                        int seed = (worldX * 73856093) ^ (worldZ * 19349663);
                        if ((seed & 0xFFFF) % TREE_CHANCE == 0)
                        {
                            GenerateTree(chunk, new Vector3Int(x, Constants.CHUNK_HEIGHT - 2, z));
                        }
                    }
                }
            }
        }

        private void GenerateTree(Chunk chunk, Vector3Int trunkBase)
        {
            int treeHeight = Random.Range(4, 8);
            
            // Generate trunk
            for (int i = 0; i < treeHeight; i++)
            {
                Vector3Int trunkPos = trunkBase + Vector3Int.up * i;
                if (IsValidChunkPosition(trunkPos))
                    chunk.SetBlock(trunkPos, BlockType.Wood);
            }

            // Generate foliage
            Vector3Int foliageBase = trunkBase + Vector3Int.up * (treeHeight - 1);
            int foliageRadius = 3;

            for (int dx = -foliageRadius; dx <= foliageRadius; dx++)
            {
                for (int dz = -foliageRadius; dz <= foliageRadius; dz++)
                {
                    for (int dy = -foliageRadius; dy <= foliageRadius; dy++)
                    {
                        if (Vector3Int.Distance(Vector3Int.zero, new Vector3Int(dx, dy, dz)) <= foliageRadius)
                        {
                            Vector3Int leafPos = foliageBase + new Vector3Int(dx, dy, dz);
                            if (IsValidChunkPosition(leafPos) && chunk.GetBlock(leafPos).type == BlockType.Air)
                            {
                                chunk.SetBlock(leafPos, BlockType.Leaves);
                            }
                        }
                    }
                }
            }
        }

        private bool IsValidChunkPosition(Vector3Int pos)
        {
            return pos.x >= 0 && pos.x < Constants.CHUNK_WIDTH &&
                   pos.y >= 0 && pos.y < Constants.CHUNK_HEIGHT &&
                   pos.z >= 0 && pos.z < Constants.CHUNK_DEPTH;
        }
    }
}
