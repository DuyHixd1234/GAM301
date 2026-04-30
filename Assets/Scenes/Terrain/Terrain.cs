using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.Terrain))]
public class Terrain : MonoBehaviour
{
    [Header("Noise / Mountain")]
    [Tooltip("Random seed (0 = random)")]
    public int seed = 0;
    [Tooltip("Base noise scale (lower = larger features)")]
    public float noiseScale = 0.005f;
    [Tooltip("Number of noise octaves for rolling hills")]
    [Range(1, 8)] public int octaves = 4;
    [Tooltip("Controls amplitude falloff between octaves")]
    [Range(0f, 1f)] public float persistence = 0.5f;
    [Tooltip("Controls frequency increase between octaves")]
    public float lacunarity = 2f;

    [Tooltip("Mountain layer: low-frequency strong peaks")]
    public float mountainScale = 0.0015f;
    [Tooltip("How much mountains influence final height (0..1)")]
    [Range(0f, 1f)] public float mountainStrength = 0.6f;

    [Header("Path carving")]
    [Tooltip("How many paths to carve")]
    public int pathCount = 2;
    [Tooltip("Path width in world units")]
    public float pathWidth = 4f;
    [Tooltip("Depth to lower along path (normalized height 0..1)")]
    [Range(0f, 1f)] public float pathDepth = 0.18f;
    [Tooltip("Edge smoothness of path (higher = smoother falloff)")]
    [Range(0.5f, 4f)] public float pathEdgeFalloff = 1.5f;

    [Header("Smoothing")]
    [Tooltip("Number of smoothing passes to reduce waves")]
    [Range(0, 4)] public int smoothIterations = 2;

    [Header("Optional")]
    [Tooltip("Auto-run on Start")]
    public bool generateOnStart = true;

    // fully qualify UnityEngine.Terrain to avoid name conflict with this class
    private UnityEngine.Terrain _terrain;
    private TerrainData _data;
    private System.Random _prng;

    private void Awake()
    {
        _terrain = GetComponent<UnityEngine.Terrain>();
        if (_terrain == null) Debug.LogError("Unity Terrain component not found on GameObject.");
        else _data = _terrain.terrainData;  
    }

    private void Start()
    {
        if (generateOnStart) Generate();
    }

    // Run from editor via context menu or call at runtime
    [ContextMenu("Generate Heightmap")]
    public void Generate()
    {
        if (_data == null) return;

        _prng = (seed == 0) ? new System.Random() : new System.Random(seed);
        float offsetX = (float)_prng.NextDouble() * 10000f;
        float offsetY = (float)_prng.NextDouble() * 10000f;

        int res = _data.heightmapResolution;
        int w = res;
        int h = res;
        float[,] heights = new float[h, w];

        Vector3 size = _data.size; // world size of terrain (x,z)
        float invW = 1f / (w - 1);
        float invH = 1f / (h - 1);

        // Precompute combined noise
        for (int j = 0; j < h; j++)
        {
            for (int i = 0; i < w; i++)
            {
                // world coords for noise sampling
                float worldX = i * invW * size.x;
                float worldZ = j * invH * size.z;

                // fractal noise for rolling hills (kept low frequency to avoid lots of waves)
                float amplitude = 1f;
                float frequency = 1f;
                float noiseValue = 0f;
                for (int o = 0; o < octaves; o++)
                {
                    float sampleX = (worldX * noiseScale * frequency) + offsetX;
                    float sampleZ = (worldZ * noiseScale * frequency) + offsetY;
                    float perlin = Mathf.PerlinNoise(sampleX, sampleZ) * 2f - 1f;
                    noiseValue += perlin * amplitude;

                    amplitude *= persistence;
                    frequency *= lacunarity;
                }

                // Mountain layer - emphasize peaks by using powered absolute value of low freq noise
                float mSampleX = worldX * mountainScale + offsetX * 0.1f;
                float mSampleZ = worldZ * mountainScale + offsetY * 0.1f;
                float mPerlin = Mathf.PerlinNoise(mSampleX, mSampleZ);
                // create sharp peaks: raise peaks and flatten valleys
                float mountain = Mathf.Pow(Mathf.Abs(mPerlin * 2f - 1f), 1.8f);

                // Combine: base small hills + mountain peaks
                float combined = (noiseValue * 0.35f) + (mountain * mountainStrength);

                // normalize roughly into 0..1 (clamp later)
                heights[j, i] = Mathf.Clamp01(0.5f + combined * 0.5f);
            }
        }

        // Carve paths: choose random start/end points for each path
        for (int p = 0; p < Mathf.Max(0, pathCount); p++)
        {
            Vector2 a = new Vector2((float)_prng.NextDouble() * size.x, (float)_prng.NextDouble() * size.z);
            Vector2 b = new Vector2((float)_prng.NextDouble() * size.x, (float)_prng.NextDouble() * size.z);

            // For each sample, compute shortest distance to segment AB (in world space)
            float pathWidthLocal = Mathf.Max(0.1f, pathWidth);
            float maxDist = pathWidthLocal;
            for (int j = 0; j < h; j++)
            {
                for (int i = 0; i < w; i++)
                {
                    float worldX = i * invW * size.x;
                    float worldZ = j * invH * size.z;
                    Vector2 pnt = new Vector2(worldX, worldZ);
                    float dist = DistancePointToSegment(pnt, a, b);
                    if (dist <= maxDist)
                    {
                        // falloff 0..1
                        float t = Mathf.Clamp01(dist / maxDist);
                        float falloff = Mathf.Pow(1f - t, pathEdgeFalloff);
                        // Lower the height; ensure we don't go below 0
                        heights[j, i] = Mathf.Clamp01(heights[j, i] * (1f - falloff * pathDepth));
                    }
                }
            }
        }

        // Smoothing passes (simple box blur) to remove small waves
        for (int s = 0; s < smoothIterations; s++)
        {
            heights = SmoothHeights(heights, w, h);
        }

        // Apply heights
        _data.SetHeights(0, 0, heights);
        Debug.Log($"Terrain heightmap generated (res {res}x{res}).");
    }

    [ContextMenu("Clear Heights")]
    public void Clear()
    {
        if (_data == null) return;
        int res = _data.heightmapResolution;
        float[,] flat = new float[res, res];
        for (int j = 0; j < res; j++)
            for (int i = 0; i < res; i++)
                flat[j, i] = 0f;
        _data.SetHeights(0, 0, flat);
    }

    // Helper: smoothing
    private float[,] SmoothHeights(float[,] src, int w, int h)
    {
        float[,] dst = new float[h, w];
        for (int j = 0; j < h; j++)
        {
            for (int i = 0; i < w; i++)
            {
                float sum = 0f;
                int count = 0;
                for (int y = j - 1; y <= j + 1; y++)
                {
                    for (int x = i - 1; x <= i + 1; x++)
                    {
                        if (x >= 0 && x < w && y >= 0 && y < h)
                        {
                            sum += src[y, x];
                            count++;
                        }
                    }
                }
                dst[j, i] = sum / Mathf.Max(1, count);
            }
        }
        return dst;
    }

    // Helper: distance from point to segment in 2D
    private static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float ab2 = Vector2.SqrMagnitude(ab);
        if (ab2 == 0f) return Vector2.Distance(p, a);
        float t = Vector2.Dot(p - a, ab) / ab2;
        t = Mathf.Clamp01(t);
        Vector2 proj = a + ab * t;
        return Vector2.Distance(p, proj);
    }
}
