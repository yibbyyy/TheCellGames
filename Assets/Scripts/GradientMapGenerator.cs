using System;
using UnityEngine;

public class GradientMapGenerator : MonoBehaviour
{
    public int width, height;
    int[,] map;

    public string seed;
    public bool useRandomSeed;


    private void Start()
    {
        GenerateMap();
        RandomGradientFill();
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
                if (map[x, y] != 0 && IsDenser(x, y))
                {
                    int curr = map[x, y];
                    map[x, y] = map[x, y - 1];
                    map[x, y - 1] = curr;
                }
            }
        }
    }

    public Vector2Int CoordInput;
    [ContextMenu("GetValue")]
    void GetValue()
    {
        int x = CoordInput.x;
        int y = CoordInput.y;

        Debug.Log($"Target Cell = {map[x,y]}");
    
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
    /// checks if given cell has a value greater than cell below
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>if given y is at bottom of map returns false. returns true if map[x,y] > than map[x,y-1], else returns false</returns>
    bool IsDenser(int x, int y)
    {
        if (y == 0) return false;
        if (map[x,y] > map[x, y - 1]) return true;
        else return false;
    }


}
