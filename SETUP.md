# VoxelCraft - Setup Guide

## Prerequisites

- **Unity 2022 LTS** or later
- **C# 9.0** or later support
- **Minimum 4GB RAM** for development
- **2GB disk space** for project

## Installation Steps

### 1. Clone the Repository

```bash
git clone https://github.com/MohamedAbdulBinLaden/6777.git
cd 6777
```

### 2. Open in Unity

1. Launch **Unity Hub**
2. Click **Open Project**
3. Navigate to the cloned folder
4. Click **Open**
5. Wait for Unity to import all assets (2-5 minutes)

### 3. Create Main Scene

1. In the Project window, navigate to `Assets/Scenes`
2. Right-click and select **Create → Scene**
3. Name it `MainGame`
4. Save it (Ctrl+S)

### 4. Setup Game Hierarchy

#### Create GameManager GameObject

1. In the Hierarchy, right-click and select **Create Empty**
2. Rename it to `GameManager`
3. In the Inspector, click **Add Component**
4. Search for and add `GameManager` script
5. Configure settings:
   - **Block Material**: Create new Material (see below)
   - **Render Distance**: 8
   - **Enable Debug**: true

#### Create Player GameObject

1. Right-click in Hierarchy → **Create Empty**
2. Rename to `Player`
3. Set position to `(0, 100, 0)`
4. Tag the object as "Player" (add tag if needed)
5. Add Component: **Rigidbody**
   - Set Mass: 1
   - Drag: 5
   - Freeze Rotation: XYZ
6. Add Component: **Capsule Collider**
   - Radius: 0.3
   - Height: 1.8

#### Add Player Scripts

Add these components to the Player GameObject:
- `PlayerController`
- `PlayerCamera`
- `Inventory`
- `BlockInteraction`

#### Create Camera

1. Select Player in Hierarchy
2. Right-click → **Create Empty Child**
3. Rename to `Camera`
4. Add Component: **Camera**
5. Position: (0, 0.6, 0)
6. Add Component: `PlayerCamera`
   - **Player Body**: Drag Player to field
   - **Mouse Sensitivity**: 2

### 5. Create Block Material

1. In Project window, right-click → **Create → Material**
2. Name it `BlockMaterial`
3. In Inspector:
   - **Shader**: Unlit/Color or Standard
   - **Color**: White (255,255,255)
4. Drag into GameManager's **Block Material** field

### 6. Configure Layers & Tags

#### Create Tags

1. Go to **Edit → Project Settings → Tags and Layers**
2. Add new tags:
   - "Player"
   - "Block"
   - "Chunk"

#### Create Layers

1. In Tags and Layers:
2. Add layers:
   - "World" (layer 8)
   - "Player" (layer 9)

3. Set Player to Player layer
4. Go to **Edit → Project Settings → Physics**
5. Disable collisions between Player and World layers where appropriate

### 7. Scene Settings

1. In Hierarchy, click the Main Camera
2. Delete it (we use Player Camera instead)
3. Set up Lighting (optional):
   - **Window → Rendering → Lighting**
   - Adjust ambient light for better visibility

### 8. Save and Run

1. Save the scene: **Ctrl+S** (or Cmd+S on Mac)
2. Press **Play** button (Ctrl+Enter)
3. Start playing!

## Controls

| Input | Action |
|-------|--------|
| **W/A/S/D** | Move |
| **Space** | Jump |
| **Shift** | Sprint |
| **Left Click** | Break Block |
| **Right Click** | Place Block |
| **1-9** | Select Hotbar Item |
| **E** | Open Inventory (future) |
| **Esc** | Pause/Unlock Cursor |

## Troubleshooting

### Black Screen
- Check that Main Camera exists and is enabled
- Verify Lighting settings in Scene
- Ensure Player Camera script is assigned

### Terrain Not Generating
- Check GameManager is in the scene
- Verify all scripts are in `Assets/Scripts/`
- Check console for errors (Window → General → Console)

### Performance Issues
- Reduce **Render Distance** in GameManager (try 4-6)
- Check Graphics Settings (Edit → Project Settings → Graphics)
- Update GPU drivers

### Physics Not Working
- Verify Rigidbody component on Player
- Check Collider components are enabled
- Ensure Physics settings are default (Edit → Project Settings → Physics)

### Controls Not Responding
- Verify Input Manager (Edit → Project Settings → Input Manager)
- Check Player Camera script has cursor locking
- Press Esc to unlock cursor if needed

## Building for Release

1. **File → Build Settings**
2. Add `MainGame` scene to build
3. Select target platform
4. Click **Build**
5. Choose output folder

## Performance Tips

- Use Render Distance 4-6 for lower-end hardware
- Enable GPU Instancing on BlockMaterial
- Use Forward Rendering for better performance
- Limit shadow quality in Quality Settings

## Next Steps

1. Experiment with terrain generation parameters
2. Add more block types
3. Implement block textures with atlas
4. Add crafting system
5. Create inventory UI
6. Add sound effects
7. Implement multiplayer (advanced)

## Support

For issues:
1. Check console for error messages
2. Review this setup guide
3. Check game manager's Debug mode output
4. Post on GitHub Issues

Happy building! 🎮
