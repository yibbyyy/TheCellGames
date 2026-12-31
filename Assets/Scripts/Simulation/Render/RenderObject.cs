using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEditor.Rendering;
using UnityEngine;

public class RenderObject : MonoBehaviour
{
    [SerializeField] ComputeShader DrawShader;
    int dispatchX, dispatchY;

    int mapRes;

    int width, height;
    static readonly int HeightID = Shader.PropertyToID("height");
    static readonly int WidthID = Shader.PropertyToID("width");

    int drawKernel;

    MeshRenderer mesh;
    float boundsWidth, boundsHeight;

    [SerializeField] RenderTexture Result;
    ComputeBuffer p_buffer;


    public void Init(int res, int chunkRes)
    {
        DrawShader = Instantiate(DrawShader);

        width = res;
        height = res;

        mapRes = chunkRes;

        dispatchX = Mathf.CeilToInt(width / 8f);
        dispatchY = Mathf.CeilToInt(height / 8f);

        InitShader();

        mesh = GetComponent<MeshRenderer>();
        boundsWidth = mesh.bounds.size.x;
        boundsHeight = mesh.bounds.size.y;


        Result = InitTexture(Result);
        mesh.material.mainTexture = Result;
        DrawShader.SetTexture(drawKernel, "Result", Result);
        InitParticleBuffer();
    }

    RenderTexture InitTexture(RenderTexture tex)
    {
        tex = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        tex.enableRandomWrite = true;
        tex.filterMode = FilterMode.Point;
        //texture.wrapMode = TextureWrapMode.Clamp;
        tex.Create();
        
        return tex;
    }

    void InitShader()
    {
        DrawShader.SetInt(WidthID, width);
        DrawShader.SetInt(HeightID, height);

        drawKernel = DrawShader.FindKernel("Draw");


    }


    void InitParticleBuffer()
    {
        p_buffer = new ComputeBuffer(width * height, Marshal.SizeOf<ParticleData>());
    }



    //move render object to chunks location via chunk index.
    //this is being almost completely tooled into Draw.
    void PlaceAt(float x, float y)
    {
        transform.position = new Vector3(x, y, transform.position.z);
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="chunk">A chunk within render distance of the player</param>
    /// <param name="x">Index of X array </param>
    /// <param name="y">Index of Y array</param>
    public void Draw(Chunk chunk)
    {
        float x = chunk.x_index * boundsWidth;
        float y = chunk.y_index * boundsHeight;

        x = x + boundsWidth / 2;
        y = y + boundsHeight / 2;

        x = x - boundsWidth * (mapRes / 2);
        y = y - boundsHeight * (mapRes / 2) ;

        //x = (x_index * W) + (W/2) - W(w/2)


        PlaceAt(x, y);
        
        chunk.AutoSync();
        p_buffer.SetData(chunk.p_data);
        DrawShader.SetBuffer(drawKernel, "buffer", p_buffer);
        DrawShader.Dispatch(drawKernel, dispatchX, dispatchY, 1);
    }


    public void GetBoundsHeight(out float width, out float height) 
    {
        width = boundsWidth;
        height = boundsHeight;
    }


    void ReleaseBuffer(ComputeBuffer b)
    {
        b.Release();
        b = null;
    }

    private void OnDisable()
    {
        ReleaseBuffer(p_buffer);
    }




}
