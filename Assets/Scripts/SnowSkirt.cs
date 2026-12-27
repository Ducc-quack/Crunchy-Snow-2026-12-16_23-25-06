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
    private
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
