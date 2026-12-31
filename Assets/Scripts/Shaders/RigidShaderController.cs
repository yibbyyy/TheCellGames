using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class RigidShaderController : MonoBehaviour
{
    public int width, height;

    public string seed;
    public bool useRandomSeed;
    [Range(0, 100)] public int randomFillPercent;


    [SerializeField] ComputeShader RBShader;
    ComputeBuffer cellBuffer;
    //kernels rigidbody
    int fillKernel; //i think so 
    int gravityKernel;
    int collisionKernel;
    int solverKernel;


    [SerializeField] RenderTexture renderTexture;
    public MeshRenderer rend;

    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");
    //for this first experiment lets leave it to black cells
    //and nothing in white space

    //This will hold all the data needed for cells with rigidbody
    public struct RigidCell
    {
        //Rigidbodies properties
        public float mass;
        public uint2 position; // for this we will just use the index or position from texture
        public float2 linear_velocity;
        float damping; 

        //bool useGravity;
        //bool isStable;

        //for drawing to texture
        //float4 color;
    }

    RigidCell[,] map;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateMap();
        GenerateBuffer(map);
        //InitTexture();
        InitShader();

        if (rend != null) rend.material.mainTexture = renderTexture;

    }

    private void OnDisable()
    {
        cellBuffer.Release();
        cellBuffer = null;
    }


    void GenerateMap()
    {
        map = new RigidCell[width, height];
        RandomFill();
    }
    protected void RandomFill()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        //Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {

                //map[x, y].mass = (prng.Next(0, 100) < randomFillPercent) ? 1 : 0;
                //Debug.Log($"map[x,y].mass = {map[x,y].mass}");
                if(prng.Next(0, 100) < randomFillPercent)
                {
                    map[x, y].mass = 1;
                }
            }
        }
    }
    protected void GenerateBuffer(RigidCell[,] map)
    {
        cellBuffer = new ComputeBuffer(width * height, Marshal.SizeOf<RigidCell>());
        cellBuffer.SetData(map);
    }

    void InitShader()
    {
        RBShader.SetInt(WidthID, width);
        RBShader.SetInt(HeightID, height);
        fillKernel = RBShader.FindKernel("FillMap");

        InitTexture();

        RBShader.SetTexture(fillKernel, "Result", renderTexture);
        RBShader.SetBuffer(fillKernel, "cellBuffer", cellBuffer);
        RBShader.Dispatch(fillKernel, width / 8, height / 8, 1);
    }

    void InitTexture()
    {
        renderTexture = new RenderTexture(width, height, 0);
        renderTexture.enableRandomWrite = true;
        renderTexture.filterMode = FilterMode.Point;
        renderTexture.Create();
    }
}
