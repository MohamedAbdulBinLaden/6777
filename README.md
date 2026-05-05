# VoxelCraft - A Minecraft-like 3D Game in Unity

A complete 3D voxel-based game built with C# and Unity, featuring terrain generation, block placement/removal, and immersive gameplay.

## Features

- **Procedural Terrain Generation**: Infinite terrain with Perlin noise
- **Voxel System**: Place and destroy blocks in real-time
- **Player Movement**: Smooth first-person controls
- **Inventory System**: Collect and manage blocks
- **Day/Night Cycle**: Dynamic lighting
- **Chunk Loading**: Optimized rendering with chunk-based loading
- **Collision Detection**: Physical interactions with the environment

## Project Structure

```
Assets/
├── Scenes/
│   └── MainGame.unity
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs
│   │   ├── WorldManager.cs
│   │   └── ChunkManager.cs
│   ├── Voxel/
│   │   ├── Block.cs
│   │   ├── BlockType.cs
│   │   └── Chunk.cs
│   ├── Player/
│   │   ├── PlayerController.cs
│   │   ├── PlayerCamera.cs
│   │   ├── Inventory.cs
│   │   └── BlockInteraction.cs
│   ├── Terrain/
│   │   ├── TerrainGenerator.cs
│   │   └── PerlinNoise.cs
│   ├── UI/
│   │   ├── UIManager.cs
│   │   ├── HotbarUI.cs
│   │   └── InventoryUI.cs
│   └── Utils/
│       ├── Vector3Int.cs
│       └── Constants.cs
├── Materials/
│   ├── BlockAtlas.mat
│   └── BlockTexture.png
├── Prefabs/
│   ├── Player.prefab
│   └── Chunk.prefab
└── Resources/
    └── BlockTextures/

```

## Requirements

- Unity 2022 LTS or later
- C# 9.0 or later

## Getting Started

1. Clone this repository
2. Open the project in Unity
3. Load the `Assets/Scenes/MainGame.unity` scene
4. Press Play to start the game

## Controls

- **W/A/S/D**: Move
- **Space**: Jump
- **Shift**: Sprint
- **Left Click**: Destroy Block
- **Right Click**: Place Block
- **1-9**: Select Hotbar Item
- **E**: Open Inventory
- **ESC**: Pause Menu

## Installation & Setup

See `SETUP.md` for detailed installation instructions.

## License

MIT License - feel free to use this project for personal or commercial use.
