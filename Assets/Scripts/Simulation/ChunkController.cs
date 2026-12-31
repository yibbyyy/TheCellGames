using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ChunkController : MonoBehaviour
{
    public int chunkResolution;
    public int chunkMapResolution; //if we use squares

    //public int chunk_width, chunk_height; //size of individual chunks
    //public int c_map_width, c_map_height; //size of map storing chunks

    //make this a class?
    public Chunk[,] chunkMap;


    public RenderObject RenderObjectPrefab;
    Vector3 renderObjectRotation = new Vector3(90, -90, 90);
    List<RenderObject> RenderList;

    public int renderDistance;

    float boundsWidth, boundsHeight;


    #region chunk map stuff (dumb)
    //If we dont add more to this collapse it into a single function i cant for the life of me
    //remember why its three
    //oh thats right fill chunk map neds some generation control at some point.
    Chunk[,] CreateChunkMap()
    {
        return new Chunk[chunkMapResolution, chunkMapResolution];
    } 

    Chunk[,] FillChunkMap(Chunk[,] c) 
    {
        for (int i = 0; i < chunkMapResolution; i++)
        {
            for (int j = 0; j < chunkMapResolution; j++)
            {
                c[i, j] = new Chunk(this, i, j);
            }
        }   
        return c;
    }

    void InitChunkMap() 
    {
        chunkMap = FillChunkMap(CreateChunkMap());
    }
    #endregion


    #region Render Shit
    
    //Creates an array of render objects 
    //id kinda like to go back to just a list of render objects 
    void InitRenderPool()
    {


        RenderList = new List<RenderObject>();
        int size = (int)Mathf.Pow(renderDistance * 2, 2);
        Debug.Log(size);
        for (int i = 0; i < size; i++)
        {
            RenderObject rndr = Instantiate(RenderObjectPrefab, transform.position, Quaternion.Euler(renderObjectRotation));

            rndr.Init(chunkResolution, chunkMapResolution);
            RenderList.Add(rndr);
        }


        RenderList[0].GetBoundsHeight(out boundsWidth, out boundsHeight);





    }

    //public void ClearDrawChunks()
    //{
    //    drawChunks = new List<Chunk>();
    //}

    //public void SetDrawChunks()
    //{
    //    drawChunks = new List<Chunk>();
    //    for (int i = 0; i < chunkMap.Length; i++)
    //    {
    //        for (int j = 0;j < chunkMapResolution; j++)
    //        {
    //            drawChunks.Add(chunkMap[i, j]);
    //        }
    //    }
    //}


    //New Draw should take into account render distance and camera.position
    //public void DrawChunksToObjects()
    //{
    //    for (int i = 0; i < chunkMapResolution; i++)
    //    {
    //        for (int j = 0; j < chunkMapResolution; j++)
    //        {
    //            RenderObjects[i, j].Draw(chunkMap[i,j]);
    //        }
    //    }

    //}

    public void RenderFromPoint(Vector3 position)
    {
        //x = (x_index * W) + (W/2) - W(w/2)
        float x = position.x; // summ like 19, 3
        float y = position.y;

        //offset by real world half of map size
        x = x + boundsWidth * (chunkMapResolution / 2);
        y = y + boundsHeight * (chunkMapResolution / 2);

        //x = x - boundsWidth / 2;
        //y = y - boundsHeight / 2;

        x = x / boundsWidth;
        y = y / boundsHeight;

       //Debug.Log($"current position in chunkspace is {x}, {y}");

        int index = 0;

        for (int i = Mathf.RoundToInt(x - renderDistance); i < (x + renderDistance); i++)
        {
            for (int j =  Mathf.RoundToInt(y - renderDistance); j < (y + renderDistance); j++)
            {
                if (i < 0 || j < 0 || i >= chunkMapResolution || j >= chunkMapResolution ) continue;


                Debug.Log($"current position in chunkspace is {x}, {y}");

                if (index >= RenderList.Count) return;
                RenderList[index].Draw(chunkMap[i, j]);
                index++;
            }
        }

    }



    #endregion

    void Start()
    {
        InitChunkMap();
        InitRenderPool();
    }

    // Update is called once per frame
    void Update()
    {
        //DrawChunksToObjects();
        RenderFromPoint(Camera.main.transform.position);
    }
}
