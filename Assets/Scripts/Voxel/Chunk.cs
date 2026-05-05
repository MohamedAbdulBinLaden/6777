using UnityEngine;

namespace VoxelCraft.Voxel
{
    /// <summary>
    /// A chunk is a 16x256x16 container of blocks
    /// </summary>
    public class Chunk
    {
        public Vector3Int position { get; private set; }
        private Block[,,] blocks;
        public bool isDirty { get; set; }

        public Chunk(Vector3Int chunkPosition)
        {
            position = chunkPosition;
            blocks = new Block[Constants.CHUNK_WIDTH, Constants.CHUNK_HEIGHT, Constants.CHUNK_DEPTH];
            isDirty = false;
        }

        public Block GetBlock(Vector3Int localPosition)
        {
            if (IsValidPosition(localPosition))
                return blocks[localPosition.x, localPosition.y, localPosition.z];
            return new Block(BlockType.Air);
        }

        public void SetBlock(Vector3Int localPosition, BlockType blockType)
        {
            if (IsValidPosition(localPosition))
            {
                blocks[localPosition.x, localPosition.y, localPosition.z] = new Block(blockType);
                isDirty = true;
            }
        }

        public void SetBlock(Vector3Int localPosition, Block block)
        {
            if (IsValidPosition(localPosition))
            {
                blocks[localPosition.x, localPosition.y, localPosition.z] = block;
                isDirty = true;
            }
        }

        private bool IsValidPosition(Vector3Int pos)
        {
            return pos.x >= 0 && pos.x < Constants.CHUNK_WIDTH &&
                   pos.y >= 0 && pos.y < Constants.CHUNK_HEIGHT &&
                   pos.z >= 0 && pos.z < Constants.CHUNK_DEPTH;
        }
    }
}
