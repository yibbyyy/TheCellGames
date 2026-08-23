using System;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using UnityEngine;

public class CreateBuffer : MonoBehaviour
{
    public int width, height;
    int[,] map;
    public string seed;
    public bool useRandomSeed;
    [Range(0, 100)]
    public int randomFillPercent;


    [SerializeField] ComputeShader gravityShader;
    ComputeBuffer mapBuffer;
    int moveKernel;
    


    public struct cell
    {
        Color color;    
    }
    //static readonly int CellColorID = Shader.PropertyToID("color");
    static readonly int MapSizeID = Shader.PropertyToID("mapSize");
    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");

    void Start()
    {
        GenerateMap();

        moveKernel = gravityShader.FindKernel("GravityMap");
        gravityShader.SetInt(MapSizeID, width * height);
        gravityShader.SetInt(HeightID, height);
        gravityShader.SetInt(WidthID, width);   

    }
    protected void GenerateMap()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        //Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());


        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                map[x, y] = prng.Next(0, 110) / 10;

            }
        }

        mapBuffer = new ComputeBuffer(width * height, Marshal.SizeOf<cell>());
        mapBuffer.SetData(map);
    }

}
