# VoxelCraft - Web Demo Available! 🌐🎮

We've created a **playable web demo** of VoxelCraft that runs directly in your browser!

## 🚀 Try It Now

### Quick Start
1. Navigate to the `WebDemo` folder
2. Open `index.html` in your browser
3. Click to lock pointer, then use WASD to move!

### Or Use a Local Server

**Python:**
```bash
cd WebDemo
python -m http.server 8000
# Open http://localhost:8000
```

**Node.js:**
```bash
cd WebDemo
npx http-server
```

## ✨ Features

✅ **Fully Playable** - Break and place blocks, explore terrain
✅ **Infinite Terrain** - Procedurally generated world
✅ **Trees** - Automatically generated with leaves and trunks
✅ **Flight Mode** - Press F to toggle for easy exploration
✅ **Real-time Stats** - FPS, position, chunk count
✅ **No Installation** - Works in any modern browser
✅ **Responsive** - Plays on desktop and mobile
✅ **Open Source** - All code included

## 🎮 Controls

| Key | Action |
|-----|--------|
| **WASD** | Move |
| **Space** | Jump / Fly Up |
| **Shift** | Sprint / Fly Down |
| **Mouse** | Look Around |
| **F** | Toggle Flight |
| **Click** | Interact with Blocks |

## 📊 Specifications

- **Framework**: Three.js (WebGL)
- **Language**: JavaScript (Vanilla)
- **Performance**: 60 FPS target
- **Browser Support**: Chrome, Firefox, Safari, Edge
- **File Size**: ~50KB (compressed)

## 🌟 Highlights

### Voxel Engine
- 8 block types with unique colors
- Dynamic chunk loading/unloading
- Efficient mesh generation
- Face culling optimization

### Terrain Generation
- Perlin-like noise using sine/cosine
- Varying heights and biomes
- Procedural tree generation
- Water level simulation

### Player System
- First-person camera with smooth mouse look
- Gravity and jump mechanics
- Flight mode for exploration
- Speed control (sprint)

### Rendering
- WebGL 3D graphics
- Dynamic lighting (sun + ambient)
- Fog effects
- Smooth frame rate

## 📁 File Structure

```
WebDemo/
├── index.html      (Main game interface)
├── game.js         (Core game logic - ~500 lines)
├── README.md       (Detailed documentation)
└── assets/         (Optional: textures, sounds)
```

## 💡 Tips

1. **Click the canvas** to lock your mouse pointer
2. Press **F** to toggle flight mode for easier exploration
3. Use **Shift + Space** to descend in flight mode
4. The **stats** in the HUD show FPS and position
5. Try different **Render Distances** for performance tuning

## 🔗 Deploy Online

The web demo can be easily deployed to:
- **GitHub Pages** - Free hosting
- **Netlify** - Drag & drop deployment
- **Vercel** - Serverless platform
- **Replit** - Browser-based IDE

## 📈 Future Enhancements

- Better terrain generation algorithms
- Texture mapping with block atlases
- Improved lighting (real-time shadows)
- Sound effects and music
- Crafting system
- Multiplayer support
- Save/load functionality
- Touch controls for mobile

## ⚡ Performance

Optimized for smooth gameplay:
- Chunk-based rendering
- LOD (Level of Detail) system
- Efficient mesh batching
- Viewport culling

## 🎯 Next Steps

1. **Try the web demo** - Open `index.html`
2. **Explore the terrain** - Use WASD to move
3. **Read the code** - game.js has detailed comments
4. **Customize** - Modify colors, terrain, chunk sizes
5. **Deploy** - Host it online with GitHub Pages or Netlify

---

**Enjoy exploring VoxelCraft in your browser!** 🌍✨
