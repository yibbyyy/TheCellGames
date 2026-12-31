using System;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public class GradientShaderController : MonoBehaviour
{

    public int width, height;
    Cell[,] map;

    public string seed;
    public bool useRandomSeed;

    public MeshRenderer MeshObject;


    [SerializeField] ComputeShader GradientShader;
    ComputeBuffer cellBuffer;
    int kernel;


    [SerializeField] RenderTexture renderTexture;

    public struct Cell 
    {
        public Vector4 color;
    }

    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");

    //static readonly int CellBufferID = Shader.PropertyToID("cellBuffer");



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //find gradient kernel
        kernel = GradientShader.FindKernel("GenerateGradient");

        //bind values
        GradientShader.SetInt(WidthID, width);
        GradientShader.SetInt(HeightID, height);

        //Init Render Texture
        renderTexture = new RenderTexture(width, height, 0);
        renderTexture.enableRandomWrite = true;
        renderTexture.filterMode = FilterMode.Point;
        //renderTexture.useDynamicScale = true;
        renderTexture.Create();

        GradientShader.SetTexture(kernel, "Result", renderTexture);


        //Create Random Gradient in array and pass it to the buffer
        GenerateMap();
        GenerateBuffer(map);

        GradientShader.SetBuffer(kernel, "cellBuffer", cellBuffer);
        GradientShader.Dispatch(kernel, width/8, height/8, 1);

        if (MeshObject != null) MeshObject.material.mainTexture = renderTexture;



    }


    private void OnDisable()
    {
        cellBuffer.Release();
        cellBuffer = null;
    }

    protected void GenerateMap()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        System.Random prng = new System.Random(seed.GetHashCode());

        map = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {

                float greyscale = 1 - (prng.Next(0, 100) / 100f);
                Debug.Log($"({x},{y}) has greyscale = {greyscale}");
                map[x, y].color = new Vector4(greyscale, greyscale, greyscale, 0);
                
            }

        }

    }

    protected void GenerateBuffer(Cell[,] map)
    {
        cellBuffer = new ComputeBuffer(width * height, Marshal.SizeOf<Cell>());
        cellBuffer.SetData(map);
    }

}
