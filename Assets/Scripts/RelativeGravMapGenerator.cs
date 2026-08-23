using System.Collections.Generic;
using System;
using UnityEngine;
using System.Collections;

public class RelativeGravMapGenerator : MonoBehaviour
{
    public int width, height;
    int[,] map;

    public string seed;
    public bool useRandomSeed;

    public Vector2Int core;

    


    private void Start()
    {
        GenerateMap();
        RandomGradientFill();
        FindCore();
    }


    public int steps;
    [ContextMenu("Simulate n steps")]
    void SimulateStep()
    {
        for (int i = 0; i < steps; i++)
        {
            ApplyGravity();
        }
    }

    public float timeBetweenSteps;
    IEnumerator SimulateSteps()
    {
        while (steps > 0)
        {
            ApplyGravity();
            steps--;
            yield return new WaitForSeconds(timeBetweenSteps);
        }
    }

    [ContextMenu("StartSteppin")]
    void StartSteppin()
    {
        StartCoroutine(SimulateSteps());
    }



    void GenerateMap()
    {
        map = new int[width, height];
    }


    void RandomGradientFill()
    {
        if (useRandomSeed) seed = DateTime.Now.ToString();
        Debug.Log($"Seed = {seed}");
        System.Random prng = new System.Random(seed.GetHashCode());

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                map[x, y] = prng.Next(0, 110) / 10;
                Debug.Log((float)map[x, y] / 10);

            }
        }
    }

    void FindCore()
    {
        core = new Vector2Int(width/2, height/2);
    }


    void OnDrawGizmos()
    {
        if (map != null)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float density = (10 - (float)map[x, y]) / 10;
                    Gizmos.color = new Color(density, density, density);
                    if (x == core.x && y == core.y) Gizmos.color = Color.red;
                    Vector3 pos = new Vector3(-width / 2 + x + 0.5f, -height / 2 + y + 0.5f, 0);
                    Gizmos.DrawCube(pos, Vector3.one);
                }
            }
        }
    }
    void ApplyGravity()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {

                Vector2Int curr = new Vector2Int(x, y);
                List<Vector2Int> targets = GetCellsBelow(x, y);
                Vector2Int target = FindLeastDense(x, y, targets);
                if (target != curr)
                {
                    int density = map[x, y];
                    map[x, y] = map[target.x, target.y];
                    map[target.x, target.y] = density;
                }
                

            }
        }
    }


    //new new plan - we determine target by lowest density
    List<Vector2Int> GetCellsBelow(int x, int y) 
    {
        List<Vector2Int> cellsBelow = new List<Vector2Int>();
        float distance = (core - new Vector2Int(x, y)).magnitude;
        for (int nextX = x - 1; nextX <= x + 1; nextX++)
        {
            for (int nextY = y - 1; nextY <= y + 1; nextY++)
            {
                if(nextX != x || nextY != y)
                {
                    float nextDistance = (core - new Vector2Int(nextX, nextY)).magnitude;
                    if (Mathf.Abs(distance) > Mathf.Abs(nextDistance)) cellsBelow.Add(new Vector2Int(nextX,nextY));
                }
            }
        }
        return cellsBelow;
    }

    Vector2Int FindLeastDense(int x, int y, List<Vector2Int> targets)
    {
        Vector2Int leastDense = new Vector2Int(x, y);
        for (int i = 0; i < targets.Count; i++)
        {
            if (map[targets[i].x, targets[i].y] < map[leastDense.x, leastDense.y]) leastDense = targets[i];
            //
        }
        return leastDense;
    }



}
