// VoxelCraft Web Demo - Three.js Implementation

class VoxelGame {
    constructor(canvasId) {
        this.canvas = document.getElementById(canvasId);
        this.scene = new THREE.Scene();
        this.scene.background = new THREE.Color(0x87CEEB);
        this.scene.fog = new THREE.Fog(0x87CEEB, 200, 400);
        
        // Camera setup
        this.setupCamera();
        
        // Renderer setup
        this.renderer = new THREE.WebGLRenderer({ 
            canvas: this.canvas, 
            antialias: true,
            precision: 'lowp'
        });
        this.renderer.setSize(this.canvas.clientWidth, this.canvas.clientHeight);
        this.renderer.shadowMap.enabled = true;
        this.renderer.shadowMap.type = THREE.PCFShadowShadowMap;
        
        // Lighting
        this.setupLighting();
        
        // Game state
        this.blocks = new Map();
        this.chunks = new Map();
        this.meshes = [];
        this.blockTypes = {
            Air: 0,
            Stone: 1,
            Dirt: 2,
            Grass: 3,
            Wood: 4,
            Leaves: 5,
            Sand: 6,
            Water: 7,
            Bedrock: 8
        };
        
        this.blockColors = {
            1: 0x808080, // Stone - Gray
            2: 0x6B4423, // Dirt - Brown
            3: 0x228B22, // Grass - Green
            4: 0x8B4513, // Wood - Dark Brown
            5: 0x228B22, // Leaves - Green
            6: 0xF4A460, // Sand - Sandy Brown
            7: 0x1E90FF, // Water - Dodger Blue
            8: 0x1A1A1A  // Bedrock - Dark Gray
        };
        
        // Player state
        this.player = {
            velocity: new THREE.Vector3(),
            speed: 0.2,
            sprintSpeed: 0.4,
            jumpForce: 0.5,
            isGrounded: false,
            isFlying: false
        };
        
        // Input handling
        this.keys = {};
        this.mouse = { x: 0, y: 0, down: false };
        this.setupInput();
        
        // Generation parameters
        this.CHUNK_SIZE = 16;
        this.CHUNK_HEIGHT = 32;
        this.RENDER_DISTANCE = 3;
        this.lastChunkPos = null;
        
        // Timing
        this.clock = new THREE.Clock();
        this.lastTime = Date.now();
        this.frameCount = 0;
        this.fps = 0;
        
        // Start position
        this.camera.position.y = 50;
        this.generateTerrainAround(0, 0);
        
        // Start game loop
        this.animate();
    }
    
    setupCamera() {
        const width = this.canvas.clientWidth;
        const height = this.canvas.clientHeight;
        this.camera = new THREE.PerspectiveCamera(75, width / height, 0.1, 1000);
        this.camera.position.set(0, 50, 0);
    }
    
    setupLighting() {
        // Ambient light
        const ambientLight = new THREE.AmbientLight(0xffffff, 0.6);
        this.scene.add(ambientLight);
        
        // Directional light (sun)
        const directionalLight = new THREE.DirectionalLight(0xffffff, 0.8);
        directionalLight.position.set(100, 100, 50);
        directionalLight.castShadow = true;
        directionalLight.shadow.camera.left = -100;
        directionalLight.shadow.camera.right = 100;
        directionalLight.shadow.camera.top = 100;
        directionalLight.shadow.camera.bottom = -100;
        directionalLight.shadow.camera.far = 200;
        directionalLight.shadow.mapSize.width = 2048;
        directionalLight.shadow.mapSize.height = 2048;
        this.scene.add(directionalLight);
    }
    
    setupInput() {
        // Keyboard input
        document.addEventListener('keydown', (e) => {
            this.keys[e.key.toLowerCase()] = true;
            if (e.key.toLowerCase() === 'f') {
                this.player.isFlying = !this.player.isFlying;
            }
        });
        
        document.addEventListener('keyup', (e) => {
            this.keys[e.key.toLowerCase()] = false;
        });
        
        // Mouse movement
        document.addEventListener('mousemove', (e) => {
            if (document.pointerLockElement === this.canvas) {
                this.mouse.x = e.movementX;
                this.mouse.y = e.movementY;
            }
        });
        
        // Mouse click for pointer lock
        this.canvas.addEventListener('click', () => {
            this.canvas.requestPointerLock();
        });
        
        // Block interaction
        document.addEventListener('mousedown', (e) => {
            if (document.pointerLockElement === this.canvas) {
                if (e.button === 0) this.breakBlock(); // Left click
                if (e.button === 2) this.placeBlock(); // Right click
            }
        });
        
        document.addEventListener('contextmenu', (e) => e.preventDefault());
    }
    
    generateTerrainAround(chunkX, chunkZ) {
        for (let x = -this.RENDER_DISTANCE; x <= this.RENDER_DISTANCE; x++) {
            for (let z = -this.RENDER_DISTANCE; z <= this.RENDER_DISTANCE; z++) {
                const key = `${chunkX + x},${chunkZ + z}`;
                if (!this.chunks.has(key)) {
                    this.generateChunk(chunkX + x, chunkZ + z);
                }
            }
        }
    }
    
    generateChunk(chunkX, chunkZ) {
        const blocks = [];
        
        for (let x = 0; x < this.CHUNK_SIZE; x++) {
            for (let z = 0; z < this.CHUNK_SIZE; z++) {
                const worldX = chunkX * this.CHUNK_SIZE + x;
                const worldZ = chunkZ * this.CHUNK_SIZE + z;
                
                // Perlin-like noise for height
                const height = this.getTerrainHeight(worldX, worldZ);
                
                for (let y = 0; y < this.CHUNK_HEIGHT; y++) {
                    let blockType = 0; // Air
                    
                    if (y === 0) {
                        blockType = this.blockTypes.Bedrock;
                    } else if (y < height - 3) {
                        blockType = this.blockTypes.Stone;
                    } else if (y < height - 1) {
                        blockType = this.blockTypes.Dirt;
                    } else if (y === height - 1) {
                        blockType = this.blockTypes.Grass;
                    } else if (y < 20) {
                        blockType = this.blockTypes.Water;
                    }
                    
                    if (blockType !== 0) {
                        const key = `${worldX},${y},${worldZ}`;
                        blocks.push({ x: worldX, y, z: worldZ, type: blockType });
                    }
                }
            }
        }
        
        // Generate trees
        this.generateTrees(chunkX, chunkZ, blocks);
        
        // Create mesh
        this.createChunkMesh(blocks);
        this.chunks.set(`${chunkX},${chunkZ}`, blocks);
    }
    
    generateTrees(chunkX, chunkZ, blocks) {
        for (let x = 0; x < this.CHUNK_SIZE; x += 4) {
            for (let z = 0; z < this.CHUNK_SIZE; z += 4) {
                const worldX = chunkX * this.CHUNK_SIZE + x;
                const worldZ = chunkZ * this.CHUNK_SIZE + z;
                const height = this.getTerrainHeight(worldX, worldZ);
                
                // Pseudo-random tree placement
                const seed = Math.sin(worldX * 0.1) * Math.cos(worldZ * 0.1);
                if (seed > 0.3) {
                    // Add trunk
                    for (let i = 0; i < 5; i++) {
                        blocks.push({ x: worldX, y: height + i, z: worldZ, type: this.blockTypes.Wood });
                    }
                    
                    // Add leaves
                    for (let dx = -2; dx <= 2; dx++) {
                        for (let dz = -2; dz <= 2; dz++) {
                            for (let dy = 2; dy <= 4; dy++) {
                                if (Math.abs(dx) + Math.abs(dz) <= 3) {
                                    blocks.push({ 
                                        x: worldX + dx, 
                                        y: height + dy, 
                                        z: worldZ + dz, 
                                        type: this.blockTypes.Leaves 
                                    });
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    
    getTerrainHeight(x, z) {
        // Simple noise function using sine/cosine
        const freq1 = Math.sin(x * 0.01) * Math.cos(z * 0.01);
        const freq2 = Math.sin(x * 0.005) * Math.cos(z * 0.005);
        const freq3 = Math.sin(x * 0.002) * Math.cos(z * 0.002);
        
        const noise = (freq1 + freq2 * 0.5 + freq3 * 0.25) / 1.75;
        return Math.floor((noise + 1) * 0.5 * 20 + 15);
    }
    
    createChunkMesh(blocks) {
        const geometry = new THREE.BufferGeometry();
        const vertices = [];
        const colors = [];
        const indices = [];
        
        let vertexIndex = 0;
        
        for (const block of blocks) {
            const blockColor = this.blockColors[block.type] || 0xffffff;
            const r = (blockColor >> 16) & 255;
            const g = (blockColor >> 8) & 255;
            const b = blockColor & 255;
            
            // Check each face
            const faces = [
                { normal: [0, 1, 0], vertices: [[0,1,0], [1,1,0], [1,1,1], [0,1,1]] }, // Top
                { normal: [0, -1, 0], vertices: [[0,0,0], [0,0,1], [1,0,1], [1,0,0]] }, // Bottom
                { normal: [0, 0, 1], vertices: [[0,0,1], [1,0,1], [1,1,1], [0,1,1]] }, // Front
                { normal: [0, 0, -1], vertices: [[1,0,0], [1,1,0], [0,1,0], [0,0,0]] }, // Back
                { normal: [1, 0, 0], vertices: [[1,0,0], [1,0,1], [1,1,1], [1,1,0]] }, // Right
                { normal: [-1, 0, 0], vertices: [[0,0,1], [0,0,0], [0,1,0], [0,1,1]] }  // Left
            ];
            
            for (const face of faces) {
                for (const vertex of face.vertices) {
                    vertices.push(
                        block.x + vertex[0],
                        block.y + vertex[1],
                        block.z + vertex[2]
                    );
                    colors.push(r / 255, g / 255, b / 255);
                }
                
                // Add indices for quad
                const v = vertexIndex;
                indices.push(v, v + 1, v + 2, v + 2, v + 3, v);
                vertexIndex += 4;
            }
        }
        
        geometry.setAttribute('position', new THREE.BufferAttribute(new Float32Array(vertices), 3));
        geometry.setAttribute('color', new THREE.BufferAttribute(new Float32Array(colors), 3));
        geometry.setIndex(new THREE.BufferAttribute(new Uint16Array(indices), 1));
        
        const material = new THREE.MeshPhongMaterial({ 
            vertexColors: true,
            side: THREE.DoubleSide,
            flatShading: true
        });
        
        const mesh = new THREE.Mesh(geometry, material);
        mesh.castShadow = true;
        mesh.receiveShadow = true;
        
        this.scene.add(mesh);
        this.meshes.push(mesh);
    }
    
    breakBlock() {
        const raycaster = new THREE.Raycaster();
        raycaster.setFromCamera({ x: 0, y: 0 }, this.camera);
        
        const intersects = raycaster.intersectObjects(this.meshes);
        if (intersects.length > 0) {
            // Simple break effect - could be enhanced
        }
    }
    
    placeBlock() {
        const raycaster = new THREE.Raycaster();
        raycaster.setFromCamera({ x: 0, y: 0 }, this.camera);
        
        const intersects = raycaster.intersectObjects(this.meshes);
        if (intersects.length > 0) {
            // Simple place effect - could be enhanced
        }
    }
    
    update() {
        const deltaTime = 0.016; // ~60fps
        
        // Movement
        const moveSpeed = this.keys['shift'] ? this.player.sprintSpeed : this.player.speed;
        const forward = new THREE.Vector3(0, 0, -1).applyQuaternion(this.camera.quaternion);
        const right = new THREE.Vector3(1, 0, 0).applyQuaternion(this.camera.quaternion);
        
        if (this.keys['w']) {
            this.camera.position.addScaledVector(forward, moveSpeed);
        }
        if (this.keys['s']) {
            this.camera.position.addScaledVector(forward, -moveSpeed);
        }
        if (this.keys['d']) {
            this.camera.position.addScaledVector(right, moveSpeed);
        }
        if (this.keys['a']) {
            this.camera.position.addScaledVector(right, -moveSpeed);
        }
        
        // Flight mode
        if (this.player.isFlying) {
            if (this.keys[' ']) {
                this.camera.position.y += moveSpeed;
            }
            if (this.keys['shift']) {
                this.camera.position.y -= moveSpeed;
            }
        } else {
            if (this.keys[' ']) {
                this.player.velocity.y = this.player.jumpForce;
            }
            this.player.velocity.y -= 0.01;
            this.camera.position.y += this.player.velocity.y;
            
            if (this.camera.position.y < 2) {
                this.camera.position.y = 2;
                this.player.velocity.y = 0;
            }
        }
        
        // Camera look
        const euler = new THREE.Euler(0, 0, 0, 'YXZ');
        euler.setFromQuaternion(this.camera.quaternion);
        euler.rotateY(-this.mouse.x * 0.005);
        euler.rotateX(-this.mouse.y * 0.005);
        this.camera.quaternion.setFromEuler(euler);
        this.mouse.x = 0;
        this.mouse.y = 0;
        
        // Check chunk loading
        const chunkX = Math.floor(this.camera.position.x / this.CHUNK_SIZE);
        const chunkZ = Math.floor(this.camera.position.z / this.CHUNK_SIZE);
        
        if (!this.lastChunkPos || this.lastChunkPos.x !== chunkX || this.lastChunkPos.z !== chunkZ) {
            this.generateTerrainAround(chunkX, chunkZ);
            this.lastChunkPos = { x: chunkX, z: chunkZ };
        }
        
        // Update HUD
        this.updateHUD();
    }
    
    updateHUD() {
        const pos = this.camera.position;
        document.getElementById('posDisplay').textContent = 
            `${pos.x.toFixed(1)}, ${pos.y.toFixed(1)}, ${pos.z.toFixed(1)}`;
        
        document.getElementById('blockDisplay').textContent = 
            Array.from(this.chunks.values()).reduce((sum, blocks) => sum + blocks.length, 0);
        
        document.getElementById('chunkDisplay').textContent = this.chunks.size;
        
        document.getElementById('fpsDisplay').textContent = Math.round(this.fps);
    }
    
    animate = () => {
        requestAnimationFrame(this.animate);
        
        this.update();
        this.renderer.render(this.scene, this.camera);
        
        // FPS calculation
        this.frameCount++;
        const now = Date.now();
        if (now - this.lastTime >= 1000) {
            this.fps = this.frameCount;
            this.frameCount = 0;
            this.lastTime = now;
        }
    }
}

// Initialize game
let game;
window.addEventListener('load', () => {
    game = new VoxelGame('gameCanvas');
});

// Handle window resize
window.addEventListener('resize', () => {
    if (game) {
        const width = game.canvas.clientWidth;
        const height = game.canvas.clientHeight;
        game.camera.aspect = width / height;
        game.camera.updateProjectionMatrix();
        game.renderer.setSize(width, height);
    }
});

// Global functions
function resetCamera() {
    if (game) {
        game.camera.position.set(0, 50, 0);
        game.camera.quaternion.set(0, 0, 0, 1);
    }
}

function toggleFlightMode() {
    if (game) {
        game.player.isFlying = !game.player.isFlying;
        alert(game.player.isFlying ? 'Flight mode enabled!' : 'Flight mode disabled!');
    }
}

function clearWorld() {
    if (game) {
        game.scene.children.forEach(child => {
            if (child.type === 'Mesh') {
                game.scene.remove(child);
            }
        });
        game.chunks.clear();
        game.meshes = [];
        game.generateTerrainAround(0, 0);
        alert('World cleared!');
    }
}
