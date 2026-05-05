using UnityEngine;
using VoxelCraft.Core;
using VoxelCraft.Voxel;

namespace VoxelCraft.Player
{
    /// <summary>
    /// Handles block breaking and placing
    /// </summary>
    public class BlockInteraction : MonoBehaviour
    {
        [SerializeField] private float interactionRange = 5f;
        [SerializeField] private Camera playerCamera;

        private Inventory inventory;
        private WorldManager worldManager;

        private void Start()
        {
            inventory = GetComponent<Inventory>();
            worldManager = GameManager.Instance.GetComponent<GameManager>();
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0)) // Left click - break block
            {
                BreakBlock();
            }

            if (Input.GetMouseButtonDown(1)) // Right click - place block
            {
                PlaceBlock();
            }
        }

        private void BreakBlock()
        {
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactionRange))
            {
                Vector3Int blockPos = Vector3Int.FloorToInt(hit.point - playerCamera.transform.forward * 0.1f);
                // This would need access to WorldManager to actually remove the block
                Debug.Log($"Block break attempt at {blockPos}");
            }
        }

        private void PlaceBlock()
        {
            if (inventory.GetSelectedCount() > 0)
            {
                if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactionRange))
                {
                    Vector3Int blockPos = Vector3Int.FloorToInt(hit.point + playerCamera.transform.forward * 0.1f);
                    Debug.Log($"Block place attempt at {blockPos}");
                }
            }
        }
    }
}
