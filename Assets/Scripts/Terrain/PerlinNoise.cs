using UnityEngine;

namespace VoxelCraft.Terrain
{
    /// <summary>
    /// Perlin noise utility for terrain generation
    /// </summary>
    public static class PerlinNoise
    {
        public static float Noise(float x, float y, int octaves = 1, float persistence = 0.5f, float lacunarity = 2f)
        {
            float total = 0f;
            float frequency = 1f;
            float amplitude = 1f;
            float maxValue = 0f;

            for (int i = 0; i < octaves; i++)
            {
                total += Mathf.PerlinNoise(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            return total / maxValue;
        }
    }
}
