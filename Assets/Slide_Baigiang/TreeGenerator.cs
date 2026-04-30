using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.Terrain))]
[ExecuteInEditMode]
public class TreeGenerator : MonoBehaviour
{
    [Header("Prefab Spawn")]
    [Tooltip("Prefab to instantiate as a tree (use a 3D tree prefab)")]
    public GameObject treePrefab;
    [Tooltip("Number of prefab trees to spawn on the terrain surface")]
    public int treeCount = 50;

    [Header("Placement Constraints")]
    [Tooltip("Maximum slope (degrees) where trees are allowed")]
    [Range(0f, 60f)]
    public float maxSlopeForTrees = 30f;
    [Tooltip("Minimum horizontal spacing (meters) between spawned prefabs. 0 = no spacing")]
    public float minSpacing = 1.5f;

    [Header("Behaviour")]
    [Tooltip("If true the generator will run in Edit Mode when the component is enabled")]
    public bool spawnOnEnableInEditor = true;
    [Tooltip("If true the generator runs when entering Play Mode")]
    public bool spawnOnStartInPlay = true;
    [Tooltip("Random seed (0 = random)")]
    public int seed = 0;

    private UnityEngine.Terrain unityTerrain;
    private TerrainData terrainData;
    private System.Random prng;
    private const string HolderName = "GeneratedTrees";

    void OnEnable()
    {
        // Respect user's choice about when to spawn.
        if (!Application.isPlaying)
        {
            if (spawnOnEnableInEditor)
                SpawnPrefabTrees();
            return;
        }

        if (Application.isPlaying && spawnOnStartInPlay)
        {
            SpawnPrefabTrees();
        }
    }

    // Also support explicit call from Inspector (context menu)
    [ContextMenu("Spawn Prefab Trees")]
    public void SpawnPrefabTrees()
    {
        // basic validation
        if (treePrefab == null)
        {
            Debug.LogWarning("TreeGenerator: treePrefab not assigned.");
            return;
        }

        if (treeCount <= 0)
        {
            Debug.LogWarning("TreeGenerator: treeCount <= 0.");
            return;
        }

        unityTerrain = GetComponent<UnityEngine.Terrain>();
        if (unityTerrain == null)
        {
            Debug.LogError("TreeGenerator: No Unity Terrain component found on this GameObject.");
            return;
        }

        terrainData = unityTerrain.terrainData;
        if (terrainData == null)
        {
            Debug.LogError("TreeGenerator: terrain.terrainData is null.");
            return;
        }

        if (seed != 0)
            UnityEngine.Random.InitState(seed);
        prng = (seed == 0) ? new System.Random() : new System.Random(seed);

        Transform holder = GetOrCreateHolder();

        // Clear existing children
        if (!Application.isPlaying)
        {
#if UNITY_EDITOR
            for (int i = holder.childCount - 1; i >= 0; i--)
                DestroyImmediate(holder.GetChild(i).gameObject);
#else
            for (int i = holder.childCount - 1; i >= 0; i--)
                Destroy(holder.GetChild(i).gameObject);
#endif
        }
        else
        {
            for (int i = holder.childCount - 1; i >= 0; i--)
                Destroy(holder.GetChild(i).gameObject);
        }

        List<Vector2> placedPositions = new List<Vector2>();
        int attempts = treeCount * 8;
        int placed = 0;

        float terrainWidth = terrainData.size.x;
        float terrainLength = terrainData.size.z;
        Vector3 terrainPos = unityTerrain.GetPosition();

        for (int a = 0; a < attempts && placed < treeCount; a++)
        {
            // pick a random normalized coordinate on terrain (0..1)
            float nx = (float)prng.NextDouble();
            float nz = (float)prng.NextDouble();

            // slope check - use terrainData.GetSteepness which expects normalized coords (x,z)
            float slope = terrainData.GetSteepness(nx, nz);
            if (slope > maxSlopeForTrees) continue;

            // compute world position on terrain surface
            float worldX = terrainPos.x + nx * terrainWidth;
            float worldZ = terrainPos.z + nz * terrainLength;
            float worldY = unityTerrain.SampleHeight(new Vector3(worldX, 0f, worldZ)) + terrainPos.y;

            // spacing check (XZ)
            Vector2 candidateXZ = new Vector2(worldX, worldZ);
            bool tooClose = false;
            if (minSpacing > 0f)
            {
                foreach (var p in placedPositions)
                {
                    if (Vector2.Distance(p, candidateXZ) < minSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }
            }
            if (tooClose) continue;

            // instantiate prefab and place on surface
            Quaternion rot = Quaternion.Euler(0f, (float)prng.NextDouble() * 360f, 0f);
#if UNITY_EDITOR
            // In editor it's fine to use Instantiate; if you prefer prefab connection use PrefabUtility.InstantiatePrefab
            GameObject go = (GameObject)UnityEngine.Object.Instantiate(treePrefab, new Vector3(worldX, worldY, worldZ), rot, holder);
#else
            GameObject go = Instantiate(treePrefab, new Vector3(worldX, worldY, worldZ), rot, holder);
#endif
            go.transform.position = new Vector3(worldX, worldY, worldZ);

            placedPositions.Add(candidateXZ);
            placed++;
        }

        Debug.Log($"TreeGenerator: Spawned {placed} prefabs (requested {treeCount}).");
    }

    private Transform GetOrCreateHolder()
    {
        Transform existing = transform.Find(HolderName);
        if (existing != null) return existing;

        GameObject holder = new GameObject(HolderName);
        holder.transform.SetParent(transform, false);
        holder.transform.localPosition = Vector3.zero;
        return holder.transform;
    }
}