using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class TerrainGenerator : MonoBehaviour
{
    public enum TerrainRegionType { Plains = 0, Forest = 1, Mountains = 2, Blocky = 3 }

    [Header("Random")]
    [Tooltip("Seed (0 = random)")]
    public int seed = 0;

    [Header("Terrain Size")]
    public int terrainWidth = 512;
    public int terrainLength = 512;
    public int terrainHeight = 20;

    [Header("Flat Grassland Settings")]
    [Range(0f, 1f)]
    public float baseHeightNormalized = 0.2f;

    [Range(0f, 0.3f)]
    public float noiseAmplitudeNormalized = 0.1f;

    [Tooltip("Controls rolling-hills frequency (higher = more detail)")]
    public float noiseFrequency = 1.5f;

    [Header("Mountain Layer")]
    [Tooltip("Lower-frequency layer to create mountains/peaks")]
    public float mountainScale = 0.6f;
    [Range(0f, 1f)]
    public float mountainStrength = 0.45f;
    [Tooltip("Exponent used to sharpen mountain peaks")]
    [Range(1f, 3f)]
    public float mountainExponent = 1.8f;

    [Header("Textures")]
    public TerrainLayer grassLayer; // nền cỏ
    public TerrainLayer pathLayer;  // đường đất

    [Header("Path Settings")]
    [Range(1, 3)]
    public int loopCount = 2;

    [Range(0.005f, 0.05f)]
    public float pathWidthNormalized = 0.02f;

    [Range(0.1f, 0.5f)]
    public float pathRadius = 0.35f;

    [Header("Tree Prefabs (3D)")]
    public List<GameObject> treePrefabs;
    public int treeCount = 150;

    [Header("Grass Prefabs (3D)")]
    [Tooltip("Assign 3D grass/flower prefabs here (will be instantiated).")]
    public List<GameObject> grassPrefabs;

    [Header("Grass Spawn Settings")]
    public int grassClusterCount = 200;        // số cụm cỏ
    public int grassPerClusterNearTree = 8;    // số bụi trong cụm nếu gần cây
    public int grassPerClusterFar = 3;         // nếu xa cây
    public float grassClusterRadius = 2.5f;    // bán kính cụm (mét)
    public float grassNearTreeRadius = 6f;     // xét "gần cây" bao nhiêu mét
    public Vector2 grassScaleRange = new Vector2(0.6f, 1.2f); // scale ngẫu nhiên

    [Header("Smoothing")]
    [Range(0, 4)]
    public int heightSmoothIterations = 2;

    [Header("Blocky (Voxel-like) Settings")]
    [Range(2, 32)]
    public int blockLevels = 6; // số "tầng" cho vùng blocky (càng lớn càng mịn)
    [Tooltip("Extra height multiplier for blocky area to make blocks stand out")]
    public float blockHeightMultiplier = 1.0f;

    [Header("Editor")]
    [Tooltip("Auto-generate when script runs in Edit Mode")]
    public bool autoGenerateInEditor = true;

    [Header("Debug")]
    public bool debugDrawRegions = false;
    public Color[] debugRegionColors = new Color[] { Color.green, Color.magenta, Color.gray, Color.cyan };

    // Fully qualify UnityEngine.Terrain to avoid collision with any other 'Terrain' class in the project
    private UnityEngine.Terrain unityTerrain;
    private TerrainData terrainData;
    private System.Random prng;
    private float offsetX;
    private float offsetY;
    // mask đường (0 = không phải đường, 1 = đường)
    private float[,] pathMask;

    // region mask (indexed same as heights array: [y, x])
    private int[,] regionMask; // stores TerrainRegionType as int
    private float[] regionCutsNormalized = new float[3]; // three cut positions for 4 bands (normalized x)

    void Start()
    {
        // In edit mode, Start may get called — respect user's auto setting
        if (!Application.isPlaying && !autoGenerateInEditor) return;
        GenerateTerrain();
    }

    [ContextMenu("Generate Terrain")]
    public void GenerateTerrain()
    {
        // seed setup
        if (seed != 0)
            UnityEngine.Random.InitState(seed);
        prng = (seed == 0) ? new System.Random() : new System.Random(seed);
        offsetX = (float)(prng.NextDouble() * 10000.0);
        offsetY = (float)(prng.NextDouble() * 10000.0);

        // Get the Unity Terrain component explicitly (avoid type-name collisions)
        unityTerrain = GetComponent<UnityEngine.Terrain>();
        if (unityTerrain == null)
        {
            Debug.LogError("TerrainGenerator: Không tìm thấy component UnityEngine.Terrain!");
            return;
        }

        terrainData = unityTerrain.terrainData;
        if (terrainData == null)
        {
            Debug.LogError("TerrainGenerator: terrain.terrainData is null!");
            return;
        }

        // Ensure terrain size matches user values
        terrainData.size = new Vector3(terrainWidth, terrainHeight, terrainLength);

        // generate region map (based on heightmap resolution) — split by X into 4 bands left->right:
        // Forest | Blocky | Mountains | Plains (order fixed), widths random but sum = 1
        GenerateRegionsByX(terrainData.heightmapResolution);

        GenerateHeights();
        GeneratePathMask();
        ApplyTexturesWithPaths();
        SpawnTrees();
        SpawnGrassPrefabs();
        Debug.Log("TerrainGenerator: Generation complete.");
    }

    // =========================================================
    // Generate 4 vertical bands across X axis (left -> right)
    // Order: Forest | Blocky | Mountains | Plains
    // widths are random but kept non-zero
    // =========================================================
    void GenerateRegionsByX(int res)
    {
        regionMask = new int[res, res];

        // pick 4 random weights and normalize
        float a = Mathf.Max(0.05f, (float)prng.NextDouble());
        float b = Mathf.Max(0.05f, (float)prng.NextDouble());
        float c = Mathf.Max(0.05f, (float)prng.NextDouble());
        float d = Mathf.Max(0.05f, (float)prng.NextDouble());
        float sum = a + b + c + d;
        a /= sum; b /= sum; c /= sum; d /= sum;

        // compute cut positions (cumulative)
        float cut1 = a;
        float cut2 = a + b;
        float cut3 = a + b + c;
        regionCutsNormalized[0] = cut1;
        regionCutsNormalized[1] = cut2;
        regionCutsNormalized[2] = cut3;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / (res - 1); // 0..1 across X
                TerrainRegionType region;
                if (nx <= cut1)
                    region = TerrainRegionType.Forest;
                else if (nx <= cut2)
                    region = TerrainRegionType.Blocky;
                else if (nx <= cut3)
                    region = TerrainRegionType.Mountains;
                else
                    region = TerrainRegionType.Plains;

                regionMask[y, x] = (int)region;
            }
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!debugDrawRegions || regionMask == null || terrainData == null) return;
        int res = terrainData.heightmapResolution;
        float step = Mathf.Max(1, res / 64);
        Vector3 origin = transform.position;
        Vector3 size = terrainData.size;
        for (int y = 0; y < res; y += (int)step)
        {
            for (int x = 0; x < res; x += (int)step)
            {
                int r = regionMask[y, x];
                Color col = debugRegionColors[Mathf.Clamp(r, 0, debugRegionColors.Length - 1)];
                Gizmos.color = new Color(col.r, col.g, col.b, 0.35f);
                float nx = (float)x / (res - 1);
                float nz = (float)y / (res - 1);
                float worldX = origin.x + nx * size.x;
                float worldZ = origin.z + nz * size.z;
                float height = terrainData.GetInterpolatedHeight(nx, nz);
                Vector3 pos = new Vector3(worldX, origin.y + height + 0.05f, worldZ);
                Gizmos.DrawCube(pos, Vector3.one * (size.x / res) * 0.9f);
            }
        }

        // Draw region cut lines on top (optional visual aid)
        if (regionCutsNormalized != null && regionCutsNormalized.Length >= 3)
        {
            Handles.color = Color.white;
            foreach (var cut in regionCutsNormalized)
            {
                float worldX = transform.position.x + cut * terrainData.size.x;
                Vector3 a = new Vector3(worldX, transform.position.y + 0.01f, transform.position.z);
                Vector3 b = new Vector3(worldX, transform.position.y + 0.01f, transform.position.z + terrainData.size.z);
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(a, b);
            }
        }
    }
#endif

    // =========================================================
    // 1) HEIGHT GENERATION — uses FBM + mountain layer + region adjustments
    // Blocky region quantized into levels (keeps edges by skipping smoothing later)
    // =========================================================
    void GenerateHeights()
    {
        int res = terrainData.heightmapResolution;
        float[,] heights = new float[res, res];

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float nx = (float)x / (res - 1);
                float ny = (float)y / (res - 1);

                // FBM for gentle hills
                float f = FBM((nx * noiseFrequency) + offsetX, (ny * noiseFrequency) + offsetY, 3);

                // Mountain layer (lower frequency) to produce distinct peaks
                float mSampleX = (nx * mountainScale) + (offsetX * 0.01f);
                float mSampleY = (ny * mountainScale) + (offsetY * 0.01f);
                float mPerlin = Mathf.PerlinNoise(mSampleX, mSampleY);
                float mountain = Mathf.Pow(Mathf.Abs(mPerlin * 2f - 1f), mountainExponent);

                // default combine
                float hBase = baseHeightNormalized
                          + (f - 0.5f) * 2f * noiseAmplitudeNormalized
                          + mountain * mountainStrength * (1f - baseHeightNormalized);

                // apply region-specific adjustments
                TerrainRegionType region = GetRegionAtHeightmapCoords(x, y);

                float finalH = hBase;

                switch (region)
                {
                    case TerrainRegionType.Plains:
                        // keep default but slightly flatten
                        finalH = Mathf.Lerp(baseHeightNormalized, hBase, 0.95f);
                        break;

                    case TerrainRegionType.Forest:
                        // a bit more small-scale noise -> slightly bumpier
                        float forestFBM = FBM((nx * noiseFrequency * 2f) + offsetX * 0.3f, (ny * noiseFrequency * 2f) + offsetY * 0.3f, 2) - 0.5f;
                        finalH = Mathf.Clamp01(hBase + forestFBM * noiseAmplitudeNormalized * 0.6f);
                        break;

                    case TerrainRegionType.Mountains:
                        // amplify mountain effect for this region
                        float mountainBoost = mountain * Mathf.Clamp01(mountainStrength * 1.6f);
                        finalH = baseHeightNormalized + (f - 0.5f) * 2f * noiseAmplitudeNormalized * 0.9f + mountainBoost * (1f - baseHeightNormalized);
                        break;

                    case TerrainRegionType.Blocky:
                        // quantize into discrete terraces/blocks
                        float levels = Mathf.Max(2, blockLevels);
                        float raw = Mathf.Clamp01(hBase);
                        float q = Mathf.Round(raw * levels) / levels;
                        finalH = q * blockHeightMultiplier;
                        break;
                }

                heights[y, x] = Mathf.Clamp01(finalH);
            }
        }

        // Smoothing passes to avoid too many small waves (skip smoothing inside Blocky regions)
        for (int i = 0; i < Mathf.Max(0, heightSmoothIterations); i++)
        {
            heights = SmoothHeights(heights, res, res, regionMask);
        }

        terrainData.SetHeights(0, 0, heights);
    }

    // FBM with coordinates already possibly offset
    float FBM(float x, float y, int octaves)
    {
        float value = 0f;
        float amp = 0.5f;
        float freq = 1f;

        for (int i = 0; i < octaves; i++)
        {
            value += Mathf.PerlinNoise(x * freq, y * freq) * amp;
            freq *= 2f;
            amp *= 0.5f;
        }

        return value;
    }

    // =========================================================
    // 2) PATH MASK – ĐƯỜNG UỐN QUANH MAP
    // (kept from original full-featured implementation)
    // =========================================================
    void GeneratePathMask()
    {
        int aw = terrainData.alphamapWidth;
        int ah = terrainData.alphamapHeight;

        pathMask = new float[aw, ah];

        int resolution = 600;
        int brush = Mathf.Max(1, Mathf.RoundToInt(pathWidthNormalized * Mathf.Min(aw, ah)));

        for (int loop = 0; loop < loopCount; loop++)
        {
            float phase = (Mathf.PI * 2f / loopCount) * loop * 0.7f;

            for (int i = 0; i < resolution; i++)
            {
                float t = (float)i / (resolution - 1) * Mathf.PI * 2f;

                float u = 0.5f + pathRadius * Mathf.Sin(t + phase);
                float v = 0.5f + pathRadius * Mathf.Sin(2f * t + phase * 1.3f);

                u = Mathf.Clamp(u, 0.08f, 0.92f);
                v = Mathf.Clamp(v, 0.08f, 0.92f);

                int cx = Mathf.RoundToInt(u * (aw - 1));
                int cy = Mathf.RoundToInt(v * (ah - 1));

                for (int dx = -brush; dx <= brush; dx++)
                {
                    for (int dy = -brush; dy <= brush; dy++)
                    {
                        int px = cx + dx;
                        int py = cy + dy;

                        if (px < 0 || px >= aw || py < 0 || py >= ah)
                            continue;

                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist > brush) continue;

                        float strength = Mathf.Clamp01(1f - dist / brush);
                        pathMask[px, py] = Mathf.Max(pathMask[px, py], strength);
                    }
                }
            }
        }

        // optional slight blur on path mask to smooth edges
        pathMask = SmoothMask(pathMask, aw, ah);
    }

    // Small smoothing for mask
    private float[,] SmoothMask(float[,] src, int w, int h)
    {
        float[,] dst = new float[w, h];
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                float sum = 0f;
                int cnt = 0;
                for (int ox = -1; ox <= 1; ox++)
                {
                    for (int oy = -1; oy <= 1; oy++)
                    {
                        int nx = x + ox;
                        int ny = y + oy;
                        if (nx >= 0 && nx < w && ny >= 0 && ny < h)
                        {
                            sum += src[nx, ny];
                            cnt++;
                        }
                    }
                }
                dst[x, y] = sum / Mathf.Max(1, cnt);
            }
        }
        return dst;
    }

    // =========================================================
    // 3) TEXTURE: CỎ NỀN + ĐƯỜNG ĐẤT
    // (kept intact)
    // =========================================================
    void ApplyTexturesWithPaths()
    {
        if (grassLayer == null || pathLayer == null)
        {
            Debug.LogWarning("TerrainGenerator: Chưa gán GrassLayer hoặc PathLayer!");
            return;
        }

        terrainData.terrainLayers = new TerrainLayer[] { grassLayer, pathLayer };

        int aw = terrainData.alphamapWidth;
        int ah = terrainData.alphamapHeight;

        float[,,] splat = new float[aw, ah, 2];

        for (int x = 0; x < aw; x++)
        {
            for (int y = 0; y < ah; y++)
            {
                float p = pathMask[x, y];
                splat[x, y, 1] = p;        // path
                splat[x, y, 0] = 1f - p;   // grass
            }
        }

        terrainData.SetAlphamaps(0, 0, splat);
    }

    // =========================================================
    // 4) SPAWN CÂY 3D (TREE INSTANCES) - region-aware and avoids blocky & path
    // =========================================================
    void SpawnTrees()
    {
        if (treePrefabs == null || treePrefabs.Count == 0 || treeCount <= 0)
            return;

        List<TreePrototype> prototypes = new List<TreePrototype>();
        foreach (var prefab in treePrefabs)
        {
            if (prefab == null) continue;
            prototypes.Add(new TreePrototype() { prefab = prefab });
        }

        if (prototypes.Count == 0) return;

        terrainData.treePrototypes = prototypes.ToArray();

        List<TreeInstance> trees = new List<TreeInstance>();

        int attempts = Mathf.Max(treeCount * 3, treeCount + 200); // allow retries but cap logic via attempts variable

        for (int i = 0; i < attempts && trees.Count < treeCount; i++)
        {
            float nx = UnityEngine.Random.value;
            float nz = UnityEngine.Random.value;

            nx = Mathf.Lerp(0.02f, 0.98f, nx);
            nz = Mathf.Lerp(0.02f, 0.98f, nz);

            // avoid path areas (using alphamap)
            int aw = terrainData.alphamapWidth;
            int ah = terrainData.alphamapHeight;
            int px = Mathf.RoundToInt(nx * (aw - 1));
            int pz = Mathf.RoundToInt(nz * (ah - 1));
            if (pathMask != null && pathMask[px, pz] > 0.25f)
                continue;

            TerrainRegionType region = GetRegionAtNormalized(nx, nz);

            // avoid Blocky region for trees
            if (region == TerrainRegionType.Blocky)
                continue;

            // region chance controls
            float chance = 0.5f; // default
            if (region == TerrainRegionType.Forest) chance = 0.95f;
            else if (region == TerrainRegionType.Plains) chance = 0.35f;
            else if (region == TerrainRegionType.Mountains) chance = 0.6f;

            if (UnityEngine.Random.value > chance) continue;

            float h = terrainData.GetInterpolatedHeight(nx, nz);

            TreeInstance ti = new TreeInstance
            {
                prototypeIndex = UnityEngine.Random.Range(0, prototypes.Count),
                position = new Vector3(nx, h / terrainData.size.y, nz),
                rotation = UnityEngine.Random.Range(0f, 360f),
                heightScale = UnityEngine.Random.Range(0.9f, 1.2f),
                widthScale = UnityEngine.Random.Range(0.9f, 1.2f),
                color = Color.white,
                lightmapColor = Color.white
            };

            trees.Add(ti);
        }

        terrainData.treeInstances = trees.ToArray();
    }

    // =========================================================
    // 5) SPAWN GRASS FROM 3D PREFABS – CLUSTER, AVOID PATH + BLOCKY
    // (preserved original logic)
    // =========================================================
    void SpawnGrassPrefabs()
    {
        // clear existing grass objects
        Transform holder = GetOrCreateHolder("GrassHolder");

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            for (int i = holder.childCount - 1; i >= 0; i--)
                DestroyImmediate(holder.GetChild(i).gameObject);
        }
        else
        {
            foreach (Transform child in holder)
                Destroy(child.gameObject);
        }
#else
        foreach (Transform child in holder)
            Destroy(child.gameObject);
#endif

        if (grassPrefabs == null || grassPrefabs.Count == 0 || grassClusterCount <= 0)
            return;

        int aw = terrainData.alphamapWidth;
        int ah = terrainData.alphamapHeight;

        int res = terrainData.heightmapResolution;

        for (int i = 0; i < grassClusterCount; i++)
        {
            // Choose cluster center (normalized)
            float nx = UnityEngine.Random.value;
            float nz = UnityEngine.Random.value;

            int px = Mathf.RoundToInt(nx * (aw - 1));
            int pz = Mathf.RoundToInt(nz * (ah - 1));

            if (pathMask[px, pz] > 0.2f) // skip clusters on paths
                continue;

            // skip clusters in blocky region
            TerrainRegionType region = GetRegionAtNormalized(nx, nz);
            if (region == TerrainRegionType.Blocky)
                continue;

            Vector3 centerWorld = new Vector3(
                nx * terrainData.size.x,
                terrainData.GetInterpolatedHeight(nx, nz),
                nz * terrainData.size.z
            );

            bool nearTree = IsNearTree(centerWorld, grassNearTreeRadius);

            int perCluster = nearTree ? grassPerClusterNearTree : grassPerClusterFar;
            perCluster = Mathf.Max(1, perCluster);

            for (int j = 0; j < perCluster; j++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * grassClusterRadius;

                float gx = Mathf.Clamp01(nx + offset.x / terrainData.size.x);
                float gz = Mathf.Clamp01(nz + offset.y / terrainData.size.z);

                int gxMap = Mathf.RoundToInt(gx * (aw - 1));
                int gzMap = Mathf.RoundToInt(gz * (ah - 1));

                if (pathMask[gxMap, gzMap] > 0.2f)
                    continue;

                // ensure not in blocky region for individual grass patches
                TerrainRegionType r2 = GetRegionAtNormalized(gx, gz);
                if (r2 == TerrainRegionType.Blocky)
                    continue;

                Vector3 pos = new Vector3(
                    gx * terrainData.size.x,
                    terrainData.GetInterpolatedHeight(gx, gz),
                    gz * terrainData.size.z
                );

                GameObject prefab = grassPrefabs[UnityEngine.Random.Range(0, grassPrefabs.Count)];
                if (prefab == null) continue;

#if UNITY_EDITOR
                GameObject inst = (GameObject)UnityEngine.Object.Instantiate(prefab, pos, Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f), holder);
#else
                GameObject inst = Instantiate(prefab, pos, Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f), holder);
#endif
                float s = UnityEngine.Random.Range(grassScaleRange.x, grassScaleRange.y);
                inst.transform.localScale = new Vector3(s, s, s);
                inst.SetActive(true);
            }
        }
    }

    // =========================================================
    // 6) UTIL
    // =========================================================
    bool IsNearTree(Vector3 pos, float radius)
    {
        foreach (TreeInstance t in terrainData.treeInstances)
        {
            Vector3 world = new Vector3(
                t.position.x * terrainData.size.x,
                t.position.y * terrainData.size.y,
                t.position.z * terrainData.size.z
            );

            if (Vector3.Distance(world, pos) < radius)
                return true;
        }
        return false;
    }

    Transform GetOrCreateHolder(string name)
    {
        GameObject go = GameObject.Find(name);
        if (go == null)
        {
            go = new GameObject(name);
        }
        // parent under the generator for cleanliness
        if (go.transform.parent == null)
            go.transform.SetParent(transform, false);
        return go.transform;
    }

    // smoothing helper (simple 3x3 box blur) but SKIP smoothing inside Blocky regions
    private float[,] SmoothHeights(float[,] src, int w, int h, int[,] region)
    {
        float[,] dst = new float[h, w];
        for (int j = 0; j < h; j++)
        {
            for (int i = 0; i < w; i++)
            {
                // if this cell belongs to Blocky region, keep original to preserve sharp edges
                if (region != null && region[j, i] == (int)TerrainRegionType.Blocky)
                {
                    dst[j, i] = src[j, i];
                    continue;
                }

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

    // smoothing helper used earlier (kept for compatibility, but unused)
    private float[,] SmoothHeights(float[,] src, int w, int h)
    {
        return SmoothHeights(src, w, h, null);
    }

    // =========================================================
    // helpers to sample region by normalized coords
    // =========================================================
    TerrainRegionType GetRegionAtNormalized(float nx, float nz)
    {
        if (regionMask == null || terrainData == null) return TerrainRegionType.Plains;
        int res = terrainData.heightmapResolution;
        int ix = Mathf.RoundToInt(nx * (res - 1));
        int iz = Mathf.RoundToInt(nz * (res - 1));
        ix = Mathf.Clamp(ix, 0, res - 1);
        iz = Mathf.Clamp(iz, 0, res - 1);
        return (TerrainRegionType)regionMask[iz, ix];
    }

    TerrainRegionType GetRegionAtHeightmapCoords(int x, int y)
    {
        if (regionMask == null) return TerrainRegionType.Plains;
        x = Mathf.Clamp(x, 0, regionMask.GetLength(1) - 1);
        y = Mathf.Clamp(y, 0, regionMask.GetLength(0) - 1);
        return (TerrainRegionType)regionMask[y, x];
    }

    // smoothing helper (simple 3x3 box blur) — ORIGINAL (kept in file bottom)
    private float[,] SmoothHeights_original(float[,] src, int w, int h)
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
}