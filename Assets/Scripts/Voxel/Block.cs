using UnityEngine;

namespace VoxelCraft.Voxel
{
    /// <summary>
    /// Represents a single voxel block in the world
    /// </summary>
    public struct Block
    {
        public BlockType type;

        public Block(BlockType blockType)
        {
            type = blockType;
        }

        public bool IsSolid() => type != BlockType.Air && type != BlockType.Water;
        public bool IsTransparent() => type == BlockType.Air || type == BlockType.Water || type == BlockType.Leaves;
    }
}
