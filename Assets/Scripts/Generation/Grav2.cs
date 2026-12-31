using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Grav2 : MonoBehaviour
{
    [SerializeField] ComputeShader shader;
    int dispatchX, dispatchY;

    public int width, height;
    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");
    float4[,] map;

    public Vector2 c; //core vector 


    //Id like to get a state thing here that can swap from normal grav to core grav


    public MeshRenderer meshObject;

    bool useNextBuffer;
    [SerializeField] RenderTexture Result;
    ComputeBuffer buffer;



    //Seeding
    public string seed;
    public bool useRandomSeed;
    [Range(0, 100)]
    public int randomFillPercent;
    System.Random prng;


    // kernels

    int drawKernel;
    int countKernel;


    //Extra Controls
    //count
    public bool countCells;
    int count;
    static readonly int countID = Shader.PropertyToID("count");
    int b_count;
    


    #region Init and Config

    private void Start()
    {
        ConfigureShader();
        if (meshObject != null) meshObject.material.mainTexture = Result;
    }

    void ConfigureShader()
    {
        shader.SetInt(WidthID, width);
        shader.SetInt(HeightID, height);

        drawKernel = shader.FindKernel("Draw");
        countKernel = shader.FindKernel("Count");

        Result = ConfigureTexture(Result);
        //NextResult = ConfigureTexture(NextResult);

        shader.SetTexture(drawKernel, "Result", Result);

        ConfigureBuffer();

        dispatchX = Mathf.CeilToInt(width / 8f);
        dispatchY = Mathf.CeilToInt(height / 8f);

        shader.Dispatch(drawKernel, dispatchX, dispatchY, 1);
    }

    RenderTexture ConfigureTexture(RenderTexture tex)
    {
        tex = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        tex.enableRandomWrite = true;
        tex.filterMode = FilterMode.Point;
        //texture.wrapMode = TextureWrapMode.Clamp;
        tex.Create();

        return tex;
    }
    void ConfigureBuffer()
    {
        buffer = new ComputeBuffer(width * height, 4 * 4);
        //nextBuffer = buffer;
        GenerateMap();
        buffer.SetData(map);
        shader.SetBuffer(drawKernel, "buffer", buffer);

    }
    /*
    void SwapBuffers()
    {
        curr = useNextBuffer ? nextBuffer : buffer;
        next = useNextBuffer ? buffer : nextBuffer;
        useNextBuffer = !useNextBuffer;

    }
    */ 
    protected void GenerateMap()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        //Debug.Log($"Seed = {seed}");
        prng = new System.Random(seed.GetHashCode());

        map = new float4[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int color = (prng.Next(0, 100) < randomFillPercent) ? 1 : 0;
                map[x, y] = new float4(color, color, color, color);
            }
        }

    }

    #endregion

    private void OnDisable()
    {
        buffer.Release();
        //nextBuffer.Release();
        buffer = null;
        //nextBuffer = null;
    }


    void DoGravity()
    {
        
        //b_count = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                //if (map[x, y].x != 0) b_count++;
                Gravity(x, y);
            }

        }
    }

    //gotta seperate count to a before after deal
    //lets make it a shader

    private void Update()
    {
        //SwapBuffers();
        DoGravity();
        buffer.SetData(map);
        shader.SetBuffer(drawKernel, "buffer", buffer);
        shader.Dispatch(drawKernel, dispatchX, dispatchY, 1);

        Count();
        //Debug.Log($"a_count = {width * height - b_count}, b_count = {b_count}");
    }

    
    void Count()
    {
        count = 0;
        shader.SetInt(countID, count);
        shader.SetTexture(countKernel, "Result", Result);
        shader.Dispatch(countKernel, dispatchX, dispatchY, 1);

        //count = shader.

        Debug.Log($"count = {count}");
    }

    ComputeBuffer countBuffer;
    void CountBuffer()
    {
        countBuffer = new ComputeBuffer(1, 4);
    }


    void Gravity(int x, int y)
    {

        if (x >= width || y >= height)
            return;

        //dont act on empty cells
        if (map[x, y].x != 0)
            return;

        Dictionary<Vector2, float> dots = new Dictionary<Vector2, float>();
        float total = 0;
        for (int i = x - 1; i <= x + 1; i++)
        {

            if (i < 0 || i >= width)
                continue;
            else
            {
                //Check Moore Neighborhood
                for (int j = y - 1; j <= y + 1; j++)
                {

                    if (j < 0 || j >= height)
                        continue;

                    if (i == x && j == y)
                        continue;

                    else if (map[i, j].x != 0)  //check if its an air block 
                    {

                        float dot = AdjDot(x, y, i, j);
                        if (dot > 0)
                        {

                            //Debug.Log($"got to dot {dot} between ({x}, {y}) and ({i}, {j}) ");

                            dots.Add(new Vector2(i, j), dot);
                            total += dot;
                        }

                    }
                }

            }
        }
        SelectCell(x, y, dots, total);

    }


    //can this be done with one less loop
    //can this be done in a shader -> probably need to use a hashmap size = 8 
    //have to adjust Dot value      *********************
    void SelectCell(int x, int y, Dictionary<Vector2, float> dots, float total)
    {


        int rand = prng.Next(0, 100);
        float cumOdds = 0;
        foreach (KeyValuePair<Vector2, float> kvp in dots)
        {
            float odds = (kvp.Value / total) * 100;
            //Debug.Log($"{kvp.Key} odds = {odds}");
            //Inequality?
            if (cumOdds < rand && rand < odds + cumOdds)
            {
                //Debug.Log($"rand {rand} success ");
                SwapCell(x, y, (int)kvp.Key.x, (int)kvp.Key.y);
                return;
            }
            cumOdds += odds;


        }
    }

    float NDot(int x, int y, int i, int j)
    {
        //(x,y) is our neighbor n in N
        //v1 = (x,y) - (i,j)
        //v2 = (i,j) - (cx,cy)
        // h = (5,5)
        // g = (0,0)
        // n = 8 = (6,6)
        //v1 = (5 - 6), (5-6) = (-1,-1)
        //v2 = (0 - 6), (0-6) = (-6, -6)

        Vector2 v1 = new Vector2(i - x, j - y);
        Vector2 v2 = new Vector2(c.x - i, c.y - j);
        return Vector2.Dot(v1, v2);
    }

    float AdjDot(int x, int y, int i, int j)
    {
        //This needs to take a new dot from x,y to core and x,y to i,j 

        Vector2 v1 = new Vector2(i - x, j - y); //
        Vector2 v2 = new Vector2(c.x - x, c.y - y);
        v2 = v2.normalized;
        v2 = v2 * (1 / v1.magnitude);
        //Debug.Log($"(x,y): ({x},{y}) && (i,j): ({i},{j}).  v1 = {v1}, v2 = {v2}, dot = {Vector2.Dot(v1, v2)}");
        return Vector2.Dot(v1, v2);
    }



    #region board methods


    void SwapCell(int hX, int hY, int fX, int fY)
    {
        //Debug.Log($"Swapping ({hX},{hY}) and ({fX}, {fY})");

        float4 hVal = map[hX, hY];
        float4 fVal = map[fX, fY];

        map[fX, fY] = hVal;
        map[hX, hY] = fVal;

    }
    #endregion
}
