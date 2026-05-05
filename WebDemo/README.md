# VoxelCraft Web Demo

A Minecraft-like 3D voxel game that runs directly in your web browser using Three.js!

## 🌐 How to Run

### Option 1: Open Directly
Simply open `index.html` in your web browser:
```bash
open index.html
# or
chrome index.html
firefox index.html
```

### Option 2: Local Server
If opening directly doesn't work, run a local server:

**Using Python 3:**
```bash
python -m http.server 8000
# Open http://localhost:8000
```

**Using Node.js:**
```bash
npx http-server
```

**Using Live Server (VS Code):**
- Install Live Server extension
- Right-click `index.html` → "Open with Live Server"

### Option 3: Deploy Online
Deploy to free hosting services:
- **GitHub Pages** - Push to `gh-pages` branch
- **Netlify** - Drag and drop the folder
- **Vercel** - Connect your GitHub repo
- **Replit** - Import from GitHub

## 🎮 Controls

| Input | Action |
|-------|--------|
| **W/A/S/D** | Move forward/left/backward/right |
| **Space** | Jump (or fly up in flight mode) |
| **Shift** | Sprint / Fly down |
| **Mouse** | Look around (click canvas first) |
| **Left Click** | Break blocks |
| **Right Click** | Place blocks |
| **F** | Toggle flight mode |

## ✨ Features

- 🌍 **Infinite Procedural Terrain** - Generated on the fly using noise functions
- 🏗️ **8 Block Types** - Stone, Dirt, Grass, Wood, Leaves, Sand, Water, Bedrock
- 🌲 **Procedural Trees** - Automatically generated trees with leaves and trunks
- 🎥 **First-Person Camera** - Smooth camera control with mouse look
- ✈️ **Flight Mode** - Toggle flight for easy exploration
- 📊 **Real-time Stats** - FPS, position, block count, chunk count
- 🎨 **Dynamic Lighting** - Sun and ambient lighting
- 🌫️ **Fog Effect** - Distance fog for immersion
- 🎯 **Crosshair** - Center screen crosshair for targeting

## 📱 Browser Compatibility

- ✅ Chrome/Edge (Recommended)
- ✅ Firefox
- ✅ Safari (newer versions)
- ✅ Mobile browsers (with touch controls)

## ⚙️ Technical Details

### Built With
- **Three.js** - 3D graphics library
- **WebGL** - Graphics rendering
- **Vanilla JavaScript** - Game logic
- **HTML5/CSS3** - User interface

### Performance
- Render distance: 3 chunks (48 blocks)
- LOD (Level of Detail) culling
- Efficient mesh generation
- 60 FPS target

### File Structure
```
WebDemo/
├── index.html      - Main HTML file with UI
├── game.js         - Game logic and Three.js implementation
├── README.md       - This file
└── (Optional) assets/ - Textures and models (if added)
```

## 🚀 Performance Tips

1. **Lower Render Distance** - Edit `RENDER_DISTANCE` in game.js for faster performance
2. **Disable Shadows** - Comment out shadow-related code for speed
3. **WebGL 2.0** - Modern browsers use WebGL 2.0 for better performance
4. **Chrome** - Usually offers the best performance

## 🎨 Customization

### Change Block Colors
Edit the `blockColors` object in `game.js`:
```javascript
this.blockColors = {
    1: 0x808080, // Stone - Change hex color
    2: 0x6B4423, // Dirt
    // ...
};
```

### Adjust Terrain Height
Modify `getTerrainHeight()` function:
```javascript
return Math.floor((noise + 1) * 0.5 * HEIGHT_MULTIPLIER + BASE_HEIGHT);
```

### Add More Block Types
1. Add to `blockTypes` object
2. Add color to `blockColors`
3. Modify terrain generation logic

## 🐛 Troubleshooting

### Black Screen
- Make sure JavaScript is enabled
- Check browser console for errors (F12)
- Try a different browser

### Low FPS
- Reduce render distance in code
- Close other browser tabs
- Update GPU drivers

### No Pointer Lock
- Click on the canvas to lock pointer
- Make sure browser allows pointer lock
- Try full-screen mode (F11)

## 📝 Future Improvements

- [ ] Texture mapping with atlases
- [ ] Improved block physics
- [ ] Water shader effects
- [ ] Day/night cycle
- [ ] Crafting system
- [ ] Inventory UI
- [ ] Multiplayer support
- [ ] Sound effects
- [ ] Touch controls for mobile
- [ ] Save/load world

## 📄 License

MIT - Free to use and modify

## 🙏 Credits

- Three.js library
- Minecraft (inspiration)
- Web community

---

**Enjoy building!** 🎮✨
