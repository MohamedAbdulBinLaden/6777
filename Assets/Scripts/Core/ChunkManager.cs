using UnityEngine;
using VoxelCraft.Voxel;
using System.Collections.Generic;

namespace VoxelCraft.Core
{
    /// <summary>
    /// Manages chunk mesh generation and rendering
    /// </summary>
    public class ChunkManager
    {
        private Material blockMaterial;
        private Dictionary<Chunk, GameObject> chunkGameObjects = new Dictionary<Chunk, GameObject>();

        public ChunkManager(Material blockMaterial)
        {
            this.blockMaterial = blockMaterial;
        }

        public void RenderChunk(Chunk chunk)
        {
            if (chunkGameObjects.TryGetValue(chunk, out GameObject go))
            {
                DestroyChunk(chunk);
            }

            go = new GameObject($"Chunk_{chunk.position}");
            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            MeshCollider meshCollider = go.AddComponent<MeshCollider>();

            meshRenderer.material = blockMaterial;
            
            Mesh mesh = GenerateMesh(chunk);
            meshFilter.mesh = mesh;
            meshCollider.convex = false;
            meshCollider.mesh = mesh;

            Vector3 chunkWorldPos = new Vector3(
                chunk.position.x * Constants.CHUNK_WIDTH,
                0,
                chunk.position.z * Constants.CHUNK_DEPTH
            );
            go.transform.position = chunkWorldPos;

            chunkGameObjects[chunk] = go;
        }

        private Mesh GenerateMesh(Chunk chunk)
        {
            Mesh mesh = new Mesh();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uv = new List<Vector2>();

            for (int x = 0; x < Constants.CHUNK_WIDTH; x++)
            {
                for (int y = 0; y < Constants.CHUNK_HEIGHT; y++)
                {
                    for (int z = 0; z < Constants.CHUNK_DEPTH; z++)
                    {
                        Block block = chunk.GetBlock(new Vector3Int(x, y, z));
                        if (block.type == BlockType.Air) continue;

                        AddBlockFaces(block, new Vector3Int(x, y, z), chunk, vertices, triangles, uv);
                    }
                }
            }

            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.uv = uv.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private void AddBlockFaces(Block block, Vector3Int pos, Chunk chunk, List<Vector3> vertices, List<int> triangles, List<Vector2> uv)
        {
            // Check each face and add if exposed
            Vector3Int[] directions = new Vector3Int[] {
                Vector3Int.up, Vector3Int.down, Vector3Int.forward, Vector3Int.back, Vector3Int.right, Vector3Int.left
            };

            for (int i = 0; i < 6; i++)
            {
                Vector3Int neighborPos = pos + directions[i];
                
                if (IsBlockEmpty(neighborPos, chunk))
                {
                    AddFace(pos, i, vertices, triangles, uv);
                }
            }
        }

        private bool IsBlockEmpty(Vector3Int pos, Chunk chunk)
        {
            if (pos.y < 0 || pos.y >= Constants.CHUNK_HEIGHT) return true;
            if (pos.x < 0 || pos.x >= Constants.CHUNK_WIDTH) return true;
            if (pos.z < 0 || pos.z >= Constants.CHUNK_DEPTH) return true;

            Block block = chunk.GetBlock(pos);
            return block.type == BlockType.Air || block.type == BlockType.Water;
        }

        private void AddFace(Vector3Int pos, int faceIndex, List<Vector3> vertices, List<int> triangles, List<Vector2> uv)
        {
            int vertexStart = vertices.Count;
            Vector3[] faceVertices = GetFaceVertices(pos, faceIndex);
            
            foreach (var v in faceVertices)
            {
                vertices.Add(v);
            }

            triangles.Add(vertexStart);
            triangles.Add(vertexStart + 1);
            triangles.Add(vertexStart + 2);
            triangles.Add(vertexStart + 2);
            triangles.Add(vertexStart + 3);
            triangles.Add(vertexStart);

            // Add UV coordinates
            uv.Add(new Vector2(0, 0));
            uv.Add(new Vector2(1, 0));
            uv.Add(new Vector2(1, 1));
            uv.Add(new Vector2(0, 1));
        }

        private Vector3[] GetFaceVertices(Vector3Int pos, int faceIndex)
        {
            Vector3 p = new Vector3(pos.x, pos.y, pos.z);
            
            return faceIndex switch
            {
                0 => new[] { p + Vector3.up, p + Vector3.up + Vector3.right, p + Vector3.up + Vector3.right + Vector3.forward, p + Vector3.up + Vector3.forward }, // Top
                1 => new[] { p, p + Vector3.right, p + Vector3.right + Vector3.forward, p + Vector3.forward }, // Bottom
                2 => new[] { p + Vector3.forward, p + Vector3.right + Vector3.forward, p + Vector3.up + Vector3.right + Vector3.forward, p + Vector3.up + Vector3.forward }, // Front
                3 => new[] { p, p + Vector3.up, p + Vector3.up + Vector3.right, p + Vector3.right }, // Back
                4 => new[] { p + Vector3.right, p + Vector3.right + Vector3.up, p + Vector3.right + Vector3.up + Vector3.forward, p + Vector3.right + Vector3.forward }, // Right
                5 => new[] { p, p + Vector3.forward, p + Vector3.up + Vector3.forward, p + Vector3.up }, // Left
                _ => new Vector3[4]
            };
        }

        public void DestroyChunk(Chunk chunk)
        {
            if (chunkGameObjects.TryGetValue(chunk, out GameObject go))
            {
                Object.Destroy(go);
                chunkGameObjects.Remove(chunk);
            }
        }
    }
}
