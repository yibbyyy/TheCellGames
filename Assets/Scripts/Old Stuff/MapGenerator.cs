using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    #region fields

    public int width, height;
    protected int[,] map;
    public Vector2Int core;

    public string seed;
    public bool useRandomSeed;

    [Range(0,100)]
    public int randomFillPercent;

    #endregion


    #region Create and Fill Map

    protected void GenerateMap()
    {
        map = new int[width, height];
    }
    protected void FindCore()
    {
        core = new Vector2Int(width / 2, height / 2);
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
                map[x, y] = (prng.Next(0, 100) < randomFillPercent) ? 1 : 0;

            }
        }

    }

    protected void RandomGradientFill()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                map[x, y] = prng.Next(0, 110) / 10;
                //Debug.Log((float)map[x, y] / 10);

            }
        }
    }

    int[,] backupMap;
    protected void SaveMap()
    {
        backupMap = (int[,])map.Clone();
    }


    [ContextMenu("Reload Map")]
    void ReloadMap()
    {
        map = backupMap;
        SaveMap();
    }



    #endregion



    #region Simulation Stuff

    //Simulate a set amount of steps at once
    public int steps = 100;
    [ContextMenu("Simulate n steps")]
    void SimulateStep()
    {
        for (int i = 0; i < steps; i++)
        {
            ApplyGravity();
        }
    }

    //Starts a coroutine which simulates a step every so many seconds 
    [ContextMenu("StartSteppin")]
    void StartSteppin()
    {
        StartCoroutine(SimulateSteps());
    }

    public float timeBetweenSteps = 0.1f;
    IEnumerator SimulateSteps()
    {
        while (steps > 0)
        {
            ApplyGravity();
            steps--;
            yield return new WaitForSeconds(timeBetweenSteps);
        }
    }

    #endregion



    #region Gravity Methods
    protected virtual void ApplyGravity() { }


    protected List<Vector2Int> GetCellsBelow(int x, int y)
    {
        List<Vector2Int> cellsBelow = new List<Vector2Int>();
        float distance = (core - new Vector2Int(x, y)).magnitude;
        for (int nextX = x - 1; nextX <= x + 1; nextX++)
        {
            for (int nextY = y - 1; nextY <= y + 1; nextY++)
            {
                //Exclude the core
                if (nextX != x || nextY != y)
                {
                    float nextDistance = (core - new Vector2Int(nextX, nextY)).magnitude;
                    if (Mathf.Abs(distance) > Mathf.Abs(nextDistance)) cellsBelow.Add(new Vector2Int(nextX, nextY));
                }
            }
        }
        
        return cellsBelow;
    }

    protected Vector2Int FindLeastDense(int x, int y, List<Vector2Int> targets)
    {
        Vector2Int leastDense = new Vector2Int(x, y);
        for (int i = 0; i < targets.Count; i++)
        {
            if (map[targets[i].x, targets[i].y] < map[leastDense.x, leastDense.y]) leastDense = targets[i];
            //
        }
        return leastDense;
    }


    //new plan --- monolith this bitch in DoCellPathfinding -- then delete 
    //pump and dump
    //Kum & Go
    protected Dictionary<Vector2Int, float> GetCellDict(int x, int y)
    {
        Dictionary<Vector2Int, float> cells = new Dictionary<Vector2Int, float>();
        float distance = (core - new Vector2Int(x, y)).magnitude;
        for (int nextX = x - 1; nextX <= x + 1; nextX++)
        {
            for (int nextY = y - 1; nextY <= y + 1; nextY++)
            {
                //Exclude the core
                if (nextX != x || nextY != y)
                {
                    float nextDistance = (core - new Vector2Int(nextX, nextY)).magnitude;
                    if (Mathf.Abs(distance) > Mathf.Abs(nextDistance))
                    {
                        cells.Add(new Vector2Int(nextX, nextY), nextDistance);
                        /*
                        Debug.Log($"Cell ({x}, {y}) has cell below at ({nextX}, {nextY}). " +
                            $"cellsBelow count = { cellsBelow.Count}");
                        */
                    }
                }
            }
        }

        return cells;

    }

    /*
     * 
    protected Vector2Int FallPathFinding(Dictionary<Vector2Int, float> targets)
    {
        Vector2Int target;
        //look for smallest distance
        foreach(KeyValuePair<Vector2Int, float> kvp in targets)
        {
            
        }


        return target;
    }
    
    protected Vector2Int DoCellPathfinding(int x, int y)
    {
        Vector2Int target;
        float distance = (core - new Vector2Int(x, y)).magnitude;

        //Lets walk through this.                                   000 
        //We want to first check the cell closest to the core       0O0
        //This will often be a diagonal                             X00
        //so we want to evaluate its neighbors around that cell 
        //One of these will usually be closer           000
        //to the core                                   IO0
        //                                              XI0
        //Two options --  In both of these, a diagonal move would ideally only occur if
        //there is a less solid block next to it. 
        //Single Displace       Double Displace    
        //  000                     000
        //  IX0                     XI0
        //  OI0                     OI0
        // Or Fuck it
        //Ignore Corners
        //  000
        //  OI0
        //  XI0
        //

        //also i think this isnt properly representing solids, as just because a solid is denser
        //it wouldnt suddenly fall through a less dense solid.
        //Its more like a liquid i think



        for (int nextX = x - 1; nextX <= x + 1; nextX++)
        {
            for (int nextY = y - 1; nextY <= y + 1; nextY++)
            {
                //Exclude the core
                if (nextX != x || nextY != y)
                {
                    float nextDistance = (core - new Vector2Int(nextX, nextY)).magnitude;
                    if (Mathf.Abs(distance) > Mathf.Abs(nextDistance))
                    {
                        // do something here lol;
                    }
                }
            }
        }
        return target;
    }

    */









    #endregion


}
