using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SnowLayerScript : MonoBehaviour
{
    public Transform player;
    public Terrain targetTerrain;
    public string[] snowLayerNames = new string[] {"NewLayer5", "NewLayer6"};
    public float hiddenOffset = -0.05f;
    private TerrainData terrainData;
    private float[,,] cachedAlphamaps;
    private int alphamapWidth;
    private int alphamapHeight;
    private float[] nextDeformBuffer;
    private Vector3 terrainPos;
    private int[] matchingLayerIndices;
    public float size = 40f;
    public int resolution = 100;
    public float minSnowHeight = 0.5f;
    public float maxSnowHeight = 1f;
    public float driftNoiseScale = 0.12f;
    public float edgeFadeDistance = 4f;
    public float footRadius = 0.8f;
    public float flattenSpeed = 15f;
    public float riseSpeed = 0.35f;
    public float groundClearance = 0.02f;
    private Mesh snowMesh;
    private Vector3[] vertices;
    private float[] currentDeformation;
    private float[] originalThickness;
    private float[] groundHeights;
    private float step;
    private float halfSize;
    private int vertsPerSide;
    private int centerGridX;
    private int centerGridZ;
    private bool isDirty = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetTerrain == null) targetTerrain = Terrain.activeTerrain;
        if (targetTerrain != null)
        {
            terrainData = targetTerrain.terrainData;
            terrainPos = targetTerrain.transform.position;
            FindMatchingSnowLayers();

            alphamapWidth = terrainData.alphamapWidth;
            alphamapHeight = terrainData.alphamapHeight;
            cachedAlphamaps = terrainData.GetAlphamaps(0, 0, alphamapWidth, alphamapHeight);
        }
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        vertsPerSide = resolution + 1;
        step  = size / resolution;
        halfSize = size * 0.5f;
        GenerateSnowMesh();

        if (player != null)
        {
            centerGridX = Mathf.RoundToInt(player.position.x / step);
            centerGridZ = Mathf.RoundToInt(player.position.z / step);
            RebuildFullGrid();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null || vertices == null) return;

        int newGridX  = Mathf.RoundToInt(player.position.x / step);
        int newGridZ = Mathf.RoundToInt(player.position.z / step);

        if (newGridX != centerGridX || newGridZ != centerGridZ)
        {
            int deltaX = newGridX - centerGridX;
            int deltaZ = newGridZ - centerGridZ;
            centerGridX = newGridX;
            centerGridZ = newGridZ;
            ShiftGrid(deltaX, deltaZ, newGridX, newGridZ);
            isDirty = true;
        }

        float footRadiusSqr = footRadius * footRadius;
        Vector3 pPos = player.position;

        for (int i = 0; i < vertices.Length; i++)
        {
            float dx = vertices[i].x - pPos.x;
            float dz = vertices[i].z - pPos.z;
            float distSqr = dx * dx + dz * dz;

            if (distSqr < footRadiusSqr && originalThickness[i] > 0.005f)
            {
                float falloff = Mathf.Sqrt(distSqr) / footRadius;
                float smoothFalloff = Mathf.SmoothStep(0f, 1f, falloff);
                float maxDeform = originalThickness[i] - groundClearance;
                float targetDeform = Mathf.Lerp(maxDeform, 0f, smoothFalloff);
                
                if (targetDeform > currentDeformation[i])
                {
                    currentDeformation[i]  = Mathf.Lerp(currentDeformation[i], targetDeform, flattenSpeed * Time.deltaTime);
                    UpdateVertexHeight(i);
                    isDirty = true;
                    continue;
                }
            }
            

            if (currentDeformation[i] > 0.001f)
            {
                currentDeformation[i] = Mathf.MoveTowards(currentDeformation[i], 0f, riseSpeed * Time.deltaTime);
                UpdateVertexHeight(i);
                isDirty = true;
            }
        }

        if (isDirty)
        {
            snowMesh.vertices = vertices;
            snowMesh.RecalculateNormals();
            snowMesh.RecalculateBounds();
            isDirty = false;
        }
    }

    void FindMatchingSnowLayers()
    {
        if (terrainData == null || terrainData.terrainLayers == null)
        {
            matchingLayerIndices = new int[0];
            return;
        }

        System.Collections.Generic.List<int> foundIndices = new System.Collections.Generic.List<int>();
        TerrainLayer[] layers = terrainData.terrainLayers;

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;

            for (int j = 0; j < snowLayerNames.Length; j++)
            {
                if (layers[i].name.Equals(snowLayerNames[j], System.StringComparison.OrdinalIgnoreCase))
                {
                    foundIndices.Add(i);
                    break;
                }
            }
        }

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;
            Debug.Log($"Terrain Layer [{i}] exact name: '{layers[i].name}");
        }

        matchingLayerIndices = foundIndices.ToArray();
    }

    float GetTerrainLayerWeight(float worldX, float worldZ)
    {
        if (terrainData == null || matchingLayerIndices == null || matchingLayerIndices.Length == 0) return 0f;

        float normX = (worldX - terrainPos.x) / terrainData.size.x;
        float normZ = (worldZ - terrainPos.z) / terrainData.size.z;

        if (normX < 0f || normX > 1f || normZ < 0f || normZ > 1f) return 0f;

        int mapX = Mathf.Clamp(Mathf.RoundToInt(normX * (terrainData.alphamapWidth - 1)), 0, terrainData.alphamapWidth - 1);
        int mapZ = Mathf.Clamp(Mathf.RoundToInt(normZ * (terrainData.alphamapHeight - 1)), 0, terrainData.alphamapHeight - 1);

        float totalWeight = 0f;
        for (int i = 0; i < matchingLayerIndices.Length; i++)
        {
            totalWeight += cachedAlphamaps[mapZ, mapX, matchingLayerIndices[i]];
        }

        return Mathf.Clamp01(totalWeight);
    }
    void ShiftGrid(int deltaX, int deltaZ, int newCenterX, int newCenterZ)
    {
        if (Mathf.Abs(deltaX) >= resolution || Mathf.Abs(deltaZ) >= resolution)
        {
            centerGridX = newCenterX;
            centerGridZ = newCenterZ;
            RebuildFullGrid();
            return;
        }

        System.Array.Clear(nextDeformBuffer, 0, nextDeformBuffer.Length);

        for (int z = 0; z < vertsPerSide; z++)
        {
            int oldZ = z + deltaZ;
            if (oldZ < 0 || oldZ >= vertsPerSide) continue;

            for (int x = 0; x < vertsPerSide; x++)
            {
                int oldX = x + deltaX;
                if (oldX < 0 || oldX >= vertsPerSide) continue;

                nextDeformBuffer[z * vertsPerSide + x] = currentDeformation[oldZ * vertsPerSide + oldX];
            }
        }

        float[] temp = currentDeformation;
        currentDeformation = nextDeformBuffer;
        nextDeformBuffer = temp;

        for (int z = 0, i = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++, i++)
            {
                SampleVertexWorldData(i, newCenterX + x - (resolution / 2), newCenterZ + z - (resolution / 2));
                UpdateVertexHeight(i);
            }
        }
    }

    void RebuildFullGrid()
    {
        System.Array.Clear(currentDeformation, 0, currentDeformation.Length);

        for (int z = 0, i = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++, i++)
            {
                SampleVertexWorldData(i, centerGridX + x - (resolution / 2), centerGridZ + z - (resolution / 2));
                UpdateVertexHeight(i);
            }
        }

        snowMesh.vertices = vertices;
        snowMesh.RecalculateNormals();
        snowMesh.RecalculateBounds();
    }

    void SampleVertexWorldData(int index, int gridX, int gridZ)
    {
        float worldX = gridX * step;
        float worldZ = gridZ * step;

        float terrainY = targetTerrain != null ? targetTerrain.SampleHeight(new Vector3(worldX, 0f, worldZ)) + targetTerrain.transform.position.y : 0f ;

        float paintWeight = GetTerrainLayerWeight(worldX, worldZ);

        float noise = Mathf.PerlinNoise((worldX * driftNoiseScale) + 500f, (worldZ * driftNoiseScale) + 500f);
        float randomThickness = Mathf.Lerp(minSnowHeight, maxSnowHeight, noise);

        float distFromCenterX = Mathf.Abs(worldX - (centerGridX * step));
        float distFromCenterZ = Mathf.Abs(worldZ - (centerGridZ * step));
        float edgeDist = halfSize  -Mathf.Max(distFromCenterX, distFromCenterZ);
        float edgeFactor = Mathf.Clamp01(edgeDist / edgeFadeDistance);

        groundHeights[index] = terrainY;
        originalThickness[index] = randomThickness * edgeFactor * paintWeight;
        vertices[index].x = worldX;
        vertices[index].z = worldZ;
    }

    void UpdateVertexHeight(int index)
    {
        if (originalThickness[index] <= 0.005f)
        {
                vertices[index].y = groundHeights[index] + hiddenOffset;
                return;
        }            
            float finalThickness = originalThickness[index] - currentDeformation[index];
            vertices[index].y = groundHeights[index] + finalThickness;
    }

    void GenerateSnowMesh()
    {
        snowMesh = new Mesh();
        snowMesh.name = "SnowLayer_40x40";
        snowMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        
        int vertCount = vertsPerSide * vertsPerSide;
        vertices = new Vector3[vertCount];
        currentDeformation = new float[vertCount];
        originalThickness = new float[vertCount];
        groundHeights = new float[vertCount];
        nextDeformBuffer = new float[vertCount];

        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[resolution* resolution * 6];

        for (int z = 0, i = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++, i++)
            {
                uvs[i] = new Vector2((float)x / resolution, (float)z / resolution);
            }
        }

        for (int z = 0, ti = 0, vi = 0; z < resolution; z++, vi++)
        {
            for (int x = 0; x < resolution; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 1] = vi + vertsPerSide;
                triangles[ti + 2] = vi + 1;
                triangles[ti + 3] = vi + 1;
                triangles[ti + 4] = vi + vertsPerSide;
                triangles[ti + 5] = vi + vertsPerSide + 1;
            }
        }

        snowMesh.vertices = vertices;
        snowMesh.uv = uvs;
        snowMesh.triangles = triangles;
        GetComponent<MeshFilter>().mesh = snowMesh;
    }
}
