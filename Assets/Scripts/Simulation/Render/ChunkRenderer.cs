using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;

//current render strategy is a compute shader
//what do we actually want this to do
// the component of a chunk that communicates with the shader
// and rendering method

// ComputeBuffers should store minimum information
// i.e. no fitting whole element in there
// pass color values for now and if we do decide to compute here make another buffer
// or sub data type - "particle"
// would need
// color, mass, velocity, any other sim stuff


//other Plan cause idk what im doing with this strat
//static chunk renderer 
//can give certain amount of chunks allocated to store (chunk stack?)
//has a function which can deploy a certain number of textures and configure them to render 
//buffers are stored by chunks.  
//could also have a RenderChunk function which actually places a texture at it's draw location.
//


public class ChunkRenderer
{
    //more dependency stuff
    ChunkController ctrl;

    List<RenderObject> renderObjects;
    public List<Chunk> drawChunks;
    GameObject RenderPrefab;

    //public ChunkRenderer(ChunkController controller)
    //{
    //    ctrl = controller;
    //    RenderPrefab = ctrl.RenderObjectPrefab;
    //    InitRenderPool();
    //    drawChunks = new List<Chunk>();
    //}

    //void InitRenderPool()
    //{
    //    renderObjects = new List<RenderObject>();
    //    for (int i = 0; i < ctrl.renderCount; i++)
    //    {
    //        RenderObject rndr = Instantiate(RenderPrefab, ctrl.transform.position, ctrl.transform.rotation);
    //        renderObjects.Add(rndr);
    //    } 
    //}


    public void ClearChunks()
    {
        drawChunks = new List<Chunk>();
    }

    public void DrawChunksToObjects()
    {
        for (int i = 0; i < drawChunks.Count; i++) 
        {
            renderObjects[i].Draw(drawChunks[i]);
        }
    }




    public void RenderChunk(Chunk chunk)
    {

    }

    //also need a color copy of element map to load into buffer.


}
