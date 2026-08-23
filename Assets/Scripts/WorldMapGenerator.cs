using System;
using UnityEngine;

public class WorldMapGenerator : MonoBehaviour
{
    public int width, height;
    int[,] map;

    Vector2 core;
    
    
    public string seed;
    public bool useRandomSeed;

    [Range(0, 100)]
    public int randomFillPercent;




    //Id like to try the gradient now
    //should probably use a switch case i guess



    private void Start()
    {
        GenerateMap();
        RandomFill();
        core = FindCore();
    }


    void GenerateMap()
    {
        map = new int[width, height];
    }

    void RandomFill()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                map[x, y] = (prng.Next(0, 100) < randomFillPercent) ? 1 : 0;

            }
        }

    }

    void OnDrawGizmos()
    {
        if (map != null)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Gizmos.color = (map[x,y] == 1) ? Color.black : Color.white;

                    Vector3 pos = new Vector3(-width / 2 + x + 0.5f, -height / 2 + y + 0.5f, 0);
                    Gizmos.DrawCube(pos, Vector3.one);
                }
            }
        }
    }

    //baby goals brother ------------------------
    //small potatos make big soups

    //lets get gravity going. check below and if theres nothing, move down on a simulate step

    //could also move whole columns at a time by grouping them
    public int steps;
    [ContextMenu("Simulate n steps")]
    void SimulateStep()
    {
        for (int i = 0; i < steps; i++)
        {
            ApplyGravity();
        }        
    }

  //this has to use variables
    void ApplyGravity()
    {
        for (int x = 0; x < width; x++)
        {
            for(int y = 0; y < height; y++)
            {
                if(map[x, y] != 0 && !IsOnSolid(x, y))
                {
                    map[x, y] = 0;
                    map[x, y - 1] = 1;
                }
            }
        }  
    }
    
    void SwitchTiles()
    {

    }


    /// <summary>
    /// Check for solid tile within the map and beneath position (x,y) 
    /// Excludes Y level 0
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>Returns true if there is a solid at (x, y - 1) or y=0</returns>
    bool IsOnSolid(int x, int y)
    {
        //bottom edge
        if (y == 0) return true;
        if (map[x, y - 1] != 0) return true;
        else return false;
    }




    /// <summary>
    /// Takes a given coordinate and checks the map vertically for non-zero tiles
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>An int equal to the number of consecutive non-zero tiles</returns>
    int GetSolidColumn(int x, int y)
    {

        int height = 0;       
        while (y + height <= this.height && map[x, y + height] != 10)
            height++;
        //Debug.Log(height);
        return height;
    }



    //public Vector2Int CoordInput;             //used this for manual testing
    //int x = CoordInput.x;
    //int y = CoordInput.y
    //[ContextMenu("CheckColumn")]

    //we should make sure we check both directions for columns depending on how we call this.
    //Sliding window bitch 
    //include given coord, looks for matching tiles in the map above and below given coord



    /// <summary>
    /// Takes a given coordinate on the map and checks above and below it for similar tiles
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>The number of similar tiles above given tile + the number of similar tiles below + 1</returns>
    int GetSimilarColumn(int x, int y)
    {
        int height = 0;
        int depth = 0;
        //do a bounds check
        while (y + height + 1 <= this.height && map[x, y + height + 1] == map[x, y]) 
            height++;
        while (y - (depth + 1) > 0 && map[x, y - (depth + 1)] == map[x,y]) 
            depth++;
        //Debug.Log($"{height} + {depth}");
        return height + depth + 1;
    }
    //I actually kinda wanna break the above into two but oh well

    int GetDepth(int x, int y)
    {
        int depth = 0;


        return depth;
    }












  

    #region extra gravity bs

    // I dont want to do this. it  might be nice to have in the back pocket but it seems like a misguided adventure to believe a pixel sim with non-uniform gravity could reasonably run beyond small samples. 
    //this will have to check in the direction of the core
    void CheckBelow(Vector2 pos)
    {
        //First check "directly below
    }

    Vector2Int FindCore()
    {
        return new Vector2Int(width/2, height/2);
    }

    void GetRelativeDown()
    {

    }

    #endregion
}