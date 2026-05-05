using UnityEngine;
using VoxelCraft.Terrain;
using VoxelCraft.Voxel;

namespace VoxelCraft.Core
{
    /// <summary>
    /// Central game manager that coordinates all systems
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private Material blockMaterial;
        [SerializeField] private int renderDistance = 8;
        [SerializeField] private bool enableDebug = true;

        private WorldManager worldManager;
        private TerrainGenerator terrainGenerator;
        private ChunkManager chunkManager;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Initialize chunk manager
            chunkManager = new ChunkManager(blockMaterial);
            
            // Initialize terrain generator
            terrainGenerator = new TerrainGenerator();
            
            // Initialize world manager
            worldManager = new WorldManager(chunkManager, terrainGenerator, renderDistance);
            
            if (enableDebug)
                Debug.Log("[GameManager] VoxelCraft initialized successfully!");
        }

        private void Update()
        {
            if (worldManager != null)
            {
                worldManager.Update();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                worldManager?.Cleanup();
            }
        }
    }
}
