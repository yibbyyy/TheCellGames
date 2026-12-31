using System.Collections.Generic;
using UnityEngine;

public class GravMapGenerator3 : MapGenerator
{

    //Lets give This the sliding window experience


    private void Start()
    {
        GenerateMap();
        RandomGradientFill();
        FindCore();
        SaveMap();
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


    void ProcessGravity(int x, int y)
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
    protected override void ApplyGravity()
    {
        int x = core.x;
        int y = core.y;

        //somewhat naive sliding window 

        //int rX = x; rX < width; rX++                  int uY = y + 1; uY < height; uY++           // inside out
        //int rX = width; rX > x; rX--                  int uY = height; uY > y; uY--               // outside in
        //Top Right
        for (int rX = width - 1; rX >= x; rX--)
        {    
            for (int uY = height - 1 ; uY > y; uY--)
            {
                ProcessGravity(rX, uY);
            }
        }

        //int lX = x; lX >= 0; lX--                     int dY = y - 1; dY >= 0; dY--
        //int lX = 0; lX <= x; lX++                     int dY = 0; dY < y; dY++

        //Bottom Left
        for (int lX = 0; lX <= x; lX++)
        {
            for (int dY = 0; dY < y; dY++)
            {
                ProcessGravity(lX, dY);
            }
        }

        //int uY = y; uY < height; uY++                 int lX = x - 1; lX >= 0; lX--
        //int uY = height; uY >= y; uY--                int lX = 0; lX < x; lX++

        //Top Left
        for (int uY = height - 1; uY >= y; uY--)
        {
            for (int lX = 0; lX < x; lX++)
            {
                ProcessGravity(lX, uY);
            }
        }

        //int dY = y; dY >= 0; dY--                 int rX = x + 1; rX < width; rX++
        //int dY = 0; dY <= y; dY++                 int rX = width; rX > x; rX--

        //Bottom Right
        for (int dY = 0; dY <= y; dY++)
        {
            for (int rX = width - 1; rX > x; rX--)
            {
                ProcessGravity(rX, dY);
            }
        }

    }






}
