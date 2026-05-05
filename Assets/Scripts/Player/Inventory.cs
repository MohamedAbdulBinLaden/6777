using UnityEngine;
using VoxelCraft.Voxel;

namespace VoxelCraft.Player
{
    /// <summary>
    /// Manages player inventory and hotbar
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [SerializeField] private int inventorySize = 36;
        [SerializeField] private int hotbarSize = 9;

        private Block[] inventory;
        private int selectedHotbarSlot = 0;
        private int[] itemCounts;

        private void Start()
        {
            inventory = new Block[inventorySize];
            itemCounts = new int[inventorySize];
            InitializeInventory();
        }

        private void Update()
        {
            HandleHotbarInput();
        }

        private void InitializeInventory()
        {
            for (int i = 0; i < inventorySize; i++)
            {
                inventory[i] = new Block(BlockType.Stone);
                itemCounts[i] = 64;
            }
        }

        private void HandleHotbarInput()
        {
            for (int i = 0; i < hotbarSize; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    selectedHotbarSlot = i;
                }
            }
        }

        public Block GetSelectedBlock()
        {
            return inventory[selectedHotbarSlot];
        }

        public void AddBlock(BlockType blockType)
        {
            for (int i = 0; i < inventorySize; i++)
            {
                if (inventory[i].type == blockType && itemCounts[i] < 64)
                {
                    itemCounts[i]++;
                    return;
                }
            }

            for (int i = 0; i < inventorySize; i++)
            {
                if (inventory[i].type == BlockType.Air)
                {
                    inventory[i] = new Block(blockType);
                    itemCounts[i] = 1;
                    return;
                }
            }
        }

        public void RemoveBlock()
        {
            if (itemCounts[selectedHotbarSlot] > 0)
            {
                itemCounts[selectedHotbarSlot]--;
                if (itemCounts[selectedHotbarSlot] == 0)
                {
                    inventory[selectedHotbarSlot] = new Block(BlockType.Air);
                }
            }
        }

        public int GetSelectedCount()
        {
            return itemCounts[selectedHotbarSlot];
        }
    }
}
