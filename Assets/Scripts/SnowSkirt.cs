using UnityEngine;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SnowSkirt : MonoBehaviour
{
    public SnowLayerScript innerSnowLayer;
    public float skirtWidth = 50f;
    public int skirtRings = 25;
    public float outerFadeDistance = 12f;
    private Transform player;
    private Terrain targetTerrain;
    private TerrainData terrainData;
    private Vector3 terrainPos;
    private float[,,] cachedAlphamaps;
    private int alphamapWidth;
    private int alphamapHeight;
    private int[] matchingLayerIndices;
    private Mesh skirtMesh;
    private Vector3[] vertices;
    private float innerStep;
    private float innerHalfSize;
    private float totalHalfSize;
    private int innerResolution;
    private int totalSegments;
    private int vertsPerSide;
    private int lastCenterGridX = int.MinValue;
    private int lastCenterGridZ = int.MinValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (innerSnowLayer == null)
        {
            enabled = false;
            return;
        }

        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        player = innerSnowLayer.player;
        targetTerrain = innerSnowLayer.targetTerrain != null ? innerSnowLayer.targetTerrain: Terrain.activeTerrain;

        if (targetTerrain != null)
        {
            terrainData = targetTerrain.terrainData;
            terrainPos = targetTerrain.transform.position;
            alphamapWidth = terrainData.alphamapWidth;
            alphamapHeight = terrainData.alphamapHeight;
            cachedAlphamaps = terrainData.GetAlphamaps(0, 0, alphamapWidth, alphamapHeight);
            FindMatchingSnowLayers();
        }

        innerResolution = innerSnowLayer.resolution;
        innerStep = innerSnowLayer.size / innerResolution;
        innerHalfSize = innerSnowLayer.size * 0.5f;
        totalHalfSize = innerHalfSize + skirtWidth;

        totalSegments = innerResolution + (skirtRings * 2);
        vertsPerSide  = totalSegments + 1;

        BuildMeshTopology();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player == null || skirtMesh == null) return;

        int centerGridX = Mathf.RoundToInt(player.position.x / innerStep);
        int centerGridZ  =Mathf.RoundToInt(player.position.z / innerStep);

        if (centerGridX != lastCenterGridX || centerGridZ != lastCenterGridX)
        {
            lastCenterGridX = centerGridX;
            lastCenterGridZ = centerGridZ;
            UpdateMeshVertices(centerGridX, centerGridZ);
        }
    }

    void UpdateMeshVertices(int centerGridX, int centerGridZ)
    {
        float centerX = centerGridX * innerStep;
        float centerZ = centerGridZ * innerStep;
        float skirtStep = skirtWidth / skirtRings;
        int innerHalfRes = innerResolution / 2;

        for (int z = 0, i = 0; z < vertsPerSide; z++)
        {
            float worldZ = MapGridCoordToWorld(z, centerZ, skirtStep, innerHalfRes);

            for (int x = 0; x < vertsPerSide; x++, i++)
            {
                bool isInsideInner = x > skirtRings && x < skirtRings + innerResolution && z > skirtRings && z < skirtRings + innerResolution;
                if (isInsideInner) continue;

                float worldX = MapGridCoordToWorld(x, centerX, skirtStep, innerHalfRes);

                float terrainY = targetTerrain != null ? targetTerrain.SampleHeight(new Vector3(worldX, 0f, worldZ)) + terrainPos.y : 0f;

                float paintWeight = GetTerrainLayerWeight(worldX, worldZ);
                float noise = Mathf.PerlinNoise((worldX * innerSnowLayer.driftNoiseScale) + 500f, (worldZ * innerSnowLayer.driftNoiseScale) + 500f);
                float randomThickness = Mathf.Lerp(innerSnowLayer.minSnowHeight, innerSnowLayer.maxSnowHeight, noise);

                float distFromCenter = Mathf.Max(Mathf.Abs(worldX - centerX), Mathf.Abs(worldZ - centerZ));
                float outerDist = totalHalfSize - distFromCenter;
                float outerFade = Mathf.Clamp01(outerDist / outerFadeDistance);

                float thickness = randomThickness * paintWeight * outerFade;

                vertices[i].x = worldX;
                vertices[i].z = worldZ;
                vertices[i].y = thickness <= 0.005f ? terrainY + innerSnowLayer.hiddenOffset : terrainY + thickness;
            }
        }

        skirtMesh.vertices = vertices;
        skirtMesh.RecalculateNormals();
        skirtMesh.RecalculateBounds();
    }

    float MapGridCoordToWorld(int index, float centerCoord, float skirtStep, int innerHalfRes)
    {
        if (index < skirtRings)
        {
            int stepsOut = skirtRings - index;
            return centerCoord - innerHalfSize - (stepsOut * skirtStep);
        }
        else if (index <= skirtRings + innerResolution)
        {
            int innerIndex = index - skirtRings;
            return centerCoord + ((innerIndex - innerHalfRes) * innerStep);
        }
        else
        {
            int stepsOut = index - (skirtRings + innerResolution);
            return centerCoord + innerHalfSize + (stepsOut * skirtStep);
        }
    }

    void BuildMeshTopology()
    {
        skirtMesh = new Mesh();
        skirtMesh.name = "SnowSkirt_50m";
        skirtMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        int vertCount = vertsPerSide * vertsPerSide;
        vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[ vertCount];
        List<int> triangles = new List<int>(totalSegments * totalSegments * 6);

        for (int z = 0, i = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++, i++)
            {
                uvs[i] = new Vector2((float)x / totalSegments, (float)z / totalSegments);
            }
        }

        for (int z = 0; z < totalSegments; z++)
        {
            for (int x = 0; x < totalSegments; x++)
            {
                bool isInsideInnerQuad = x >= skirtRings && x < skirtRings + innerResolution && z >= skirtRings && z < skirtRings + innerResolution;
                if (isInsideInnerQuad) continue;

                int vi = z * vertsPerSide + x;
                triangles.Add(vi);
                triangles.Add(vi + vertsPerSide);
                triangles.Add(vi + 1);
                triangles.Add(vi + 1);
                triangles.Add(vi + vertsPerSide);
                triangles.Add(vi + vertsPerSide + 1);
            }
        }

        skirtMesh.vertices = vertices;
        skirtMesh.uv = uvs;
        skirtMesh.triangles = triangles.ToArray();
        GetComponent<MeshFilter>().mesh = skirtMesh;
    }

    void FindMatchingSnowLayers()
    {
        if (terrainData == null || terrainData.terrainLayers == null)
        {
            matchingLayerIndices = new int[0];
            return;
        }

        List<int> foundIndices = new List<int>();
        TerrainLayer[] layers = terrainData.terrainLayers;
        string[] targetNames = innerSnowLayer.snowLayerNames;

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;
            for (int j = 0; j < targetNames.Length; j++)
            {
                if (layers[i].name.Equals(targetNames[j], StringComparison.OrdinalIgnoreCase))
                {
                    foundIndices.Add(i);
                    break;
                }
            }
        }

        matchingLayerIndices = foundIndices.ToArray();
    }

    float GetTerrainLayerWeight(float worldX, float worldZ)
    {
        if (cachedAlphamaps == null || matchingLayerIndices == null || matchingLayerIndices.Length == 0) return 0f;

        float normX = (worldX - terrainPos.x) / terrainData.size.x;
        float normZ = (worldZ  - terrainPos.z) / terrainData.size.z;

        if (normX < 0f || normX > 1f || normZ < 0f || normZ > 1f) return 0f;

        int mapX = Mathf.Clamp(Mathf.RoundToInt(normX * (alphamapWidth - 1)), 0, alphamapWidth - 1);
        int mapZ = Mathf.Clamp(Mathf.RoundToInt(normZ * (alphamapHeight - 1)), 0, alphamapHeight - 1);

        float totalWeight = 0f;
        for (int i = 0; i < matchingLayerIndices.Length; i++)
        {
            totalWeight += cachedAlphamaps[mapZ, mapX, matchingLayerIndices[i]];
        }
        
        return Mathf.Clamp01(totalWeight);
    }
}
