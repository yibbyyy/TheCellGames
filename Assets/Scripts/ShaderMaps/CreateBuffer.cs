using System;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using UnityEngine;

public class CreateBuffer : MonoBehaviour
{
    public int width, height;
    Cell[,] map;
    public string seed;
    public bool useRandomSeed;
    [Range(0, 100)]
    public int randomFillPercent;


    [SerializeField] ComputeShader gravityShader;
    ComputeBuffer cellBuffer;
    int gravKernel;

    public RenderTexture renderTexture;

    public struct Cell
    {
        public Vector4 rgb;
    }
    //static readonly int CellColorID = Shader.PropertyToID("color");
    static readonly int MapSizeID = Shader.PropertyToID("mapSize");
    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");

    void Start()
    {
        GenerateMap();

        gravKernel = gravityShader.FindKernel("GravityMap");
        gravityShader.SetInt(MapSizeID, width * height);
        gravityShader.SetInt(HeightID, height);
        gravityShader.SetInt(WidthID, width);   

        renderTexture = new RenderTexture(width, height, 0);
        renderTexture.enableRandomWrite = true;
        renderTexture.Create();

        gravityShader.SetTexture(gravKernel, "Result", renderTexture);

        gravityShader.SetBuffer(gravKernel, "cells", cellBuffer);
        gravityShader.Dispatch(gravKernel, renderTexture.width / 8, renderTexture.height / 8, 1);
    }
    protected void GenerateMap()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        //Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());

        map = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float greyscale = 1 - (prng.Next(0, 110) / 100);
                map[x, y].rgb = new Vector4(greyscale, greyscale, greyscale, 0);

            }
        }

        cellBuffer = new ComputeBuffer(width * height, Marshal.SizeOf<Cell>());
        cellBuffer.SetData(map);
    }

}
