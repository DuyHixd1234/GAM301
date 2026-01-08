using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class TerrainGenerator : MonoBehaviour
{
    [Header("Terrain Size")]
    public int terrainWidth = 512;
    public int terrainLength = 512;
    public int terrainHeight = 20;

    [Header("Flat Grassland Settings")]
    [Range(0f, 1f)]
    public float baseHeightNormalized = 0.2f;

    [Range(0f, 0.3f)]
    public float noiseAmplitudeNormalized = 0.1f;

    public float noiseFrequency = 1.5f;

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

    [Header("Grass Textures (.tga)")]
    [Tooltip("Kéo thẳng các texture cỏ/hoa .tga vào đây.")]
    public List<Texture2D> grassTextures;

    [Header("Grass Spawn Settings")]
    public int grassClusterCount = 200;        // số cụm cỏ
    public int grassPerClusterNearTree = 8;    // số bụi trong cụm nếu gần cây
    public int grassPerClusterFar = 3;         // nếu xa cây
    public float grassClusterRadius = 2.5f;    // bán kính cụm (mét)
    public float grassNearTreeRadius = 6f;     // xét "gần cây" bao nhiêu mét
    public Vector2 grassScaleRange = new Vector2(0.6f, 1.2f); // scale ngẫu nhiên

    private Terrain terrain;
    private TerrainData terrainData;

    // mask đường (0 = không phải đường, 1 = đường)
    private float[,] pathMask;

    void Start()
    {
        if (!Application.isPlaying)
        {
            GenerateTerrain();
        }
    }

    [ContextMenu("Generate Terrain")]
    public void GenerateTerrain()
    {
        terrain = GetComponent<Terrain>();
        if (terrain == null)
        {
            Debug.LogError("TerrainGenerator: Không tìm thấy component Terrain!");
            return;
        }

        terrainData = terrain.terrainData;
        terrainData.size = new Vector3(terrainWidth, terrainHeight, terrainLength);

        GenerateHeights();
        GeneratePathMask();
        ApplyTexturesWithPaths();
        SpawnTrees();
        SpawnGrassFromTga();
    }

    // =========================================================
    // 1) ĐỊA HÌNH CỰC PHẲNG, GỢN NHẸ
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

                float f = FBM(nx * noiseFrequency, ny * noiseFrequency, 3);

                float h = baseHeightNormalized +
                          (f - 0.5f) * 2f * noiseAmplitudeNormalized;

                heights[y, x] = Mathf.Clamp01(h);
            }
        }

        terrainData.SetHeights(0, 0, heights);
    }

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
    // =========================================================
    void GeneratePathMask()
    {
        int aw = terrainData.alphamapWidth;
        int ah = terrainData.alphamapHeight;

        pathMask = new float[aw, ah];

        int resolution = 600;
        int brush = Mathf.RoundToInt(pathWidthNormalized * Mathf.Min(aw, ah));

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
    }

    // =========================================================
    // 3) TEXTURE: CỎ NỀN + ĐƯỜNG ĐẤT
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
    // 4) SPAWN CÂY 3D (TREE INSTANCES)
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

        for (int i = 0; i < treeCount; i++)
        {
            float nx = Random.value;
            float nz = Random.value;

            nx = Mathf.Lerp(0.05f, 0.95f, nx);
            nz = Mathf.Lerp(0.05f, 0.95f, nz);

            float h = terrainData.GetInterpolatedHeight(nx, nz);

            TreeInstance ti = new TreeInstance
            {
                prototypeIndex = Random.Range(0, prototypes.Count),
                position = new Vector3(nx, h / terrainData.size.y, nz),
                rotation = Random.Range(0f, 360f),
                heightScale = Random.Range(0.9f, 1.2f),
                widthScale = Random.Range(0.9f, 1.2f),
                color = Color.white,
                lightmapColor = Color.white
            };

            trees.Add(ti);
        }

        terrainData.treeInstances = trees.ToArray();
    }

    // =========================================================
    // 5) SPAWN CỎ/HOA TỪ TEXTURE .TGA – CLUSTER, NÉ ĐƯỜNG
    // =========================================================
    void SpawnGrassFromTga()
    {
        // xoá cỏ cũ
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

        if (grassTextures == null || grassTextures.Count == 0 || grassClusterCount <= 0)
            return;

        // tạo “template” quad cho từng texture
        List<GameObject> grassTemplates = new List<GameObject>();
        foreach (Texture2D tex in grassTextures)
        {
            if (tex == null) continue;
            GameObject template = CreateGrassTemplate(tex, holder);
            grassTemplates.Add(template);
        }

        if (grassTemplates.Count == 0) return;

        int aw = terrainData.alphamapWidth;
        int ah = terrainData.alphamapHeight;

        for (int i = 0; i < grassClusterCount; i++)
        {
            // Chọn một điểm trung tâm cho cụm
            float nx = Random.value;
            float nz = Random.value;

            int px = Mathf.RoundToInt(nx * (aw - 1));
            int pz = Mathf.RoundToInt(nz * (ah - 1));

            if (pathMask[px, pz] > 0.2f) // trên đường thì bỏ
                continue;

            Vector3 centerWorld = new Vector3(
                nx * terrainWidth,
                terrainData.GetInterpolatedHeight(nx, nz),
                nz * terrainLength
            );

            bool nearTree = IsNearTree(centerWorld, grassNearTreeRadius);

            int perCluster = nearTree ? grassPerClusterNearTree : grassPerClusterFar;
            perCluster = Mathf.Max(1, perCluster);

            for (int j = 0; j < perCluster; j++)
            {
                Vector2 offset = Random.insideUnitCircle * grassClusterRadius;

                float gx = Mathf.Clamp01(nx + offset.x / terrainWidth);
                float gz = Mathf.Clamp01(nz + offset.y / terrainLength);

                int gxMap = Mathf.RoundToInt(gx * (aw - 1));
                int gzMap = Mathf.RoundToInt(gz * (ah - 1));

                if (pathMask[gxMap, gzMap] > 0.2f)
                    continue;

                Vector3 pos = new Vector3(
                    gx * terrainWidth,
                    terrainData.GetInterpolatedHeight(gx, gz),
                    gz * terrainLength
                );

                GameObject template = grassTemplates[Random.Range(0, grassTemplates.Count)];
                GameObject inst = Instantiate(template, pos,
                    Quaternion.Euler(0f, Random.Range(0f, 360f), 0f),
                    holder);

                float s = Random.Range(grassScaleRange.x, grassScaleRange.y);
                inst.transform.localScale = new Vector3(s, s, s);
                inst.SetActive(true);
            }
        }
    }

    GameObject CreateGrassTemplate(Texture2D tex, Transform parent)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "GrassTemplate_" + tex.name;
        go.transform.SetParent(parent);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        go.SetActive(false);

        // xóa collider cho đỡ nặng
        Collider col = go.GetComponent<Collider>();
        if (col != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) DestroyImmediate(col);
            else Destroy(col);
#else
            Destroy(col);
#endif
        }

        // Tạo material Unlit/Transparent Cutout
        Shader shader = Shader.Find("Unlit/Transparent Cutout");
        if (shader == null)
        {
            Debug.LogWarning("Không tìm thấy shader Unlit/Transparent Cutout, dùng Unlit/Transparent tạm.");
            shader = Shader.Find("Unlit/Transparent");
        }

        Material mat = new Material(shader);
        mat.mainTexture = tex;

        MeshRenderer mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = mat;

        return go;
    }

    // =========================================================
    // 6) UTIL
    // =========================================================
    bool IsNearTree(Vector3 pos, float radius)
    {
        foreach (TreeInstance t in terrainData.treeInstances)
        {
            Vector3 world = new Vector3(
                t.position.x * terrainWidth,
                t.position.y * terrainHeight,
                t.position.z * terrainLength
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
        return go.transform;
    }
}
