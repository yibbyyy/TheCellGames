using System.Collections.Generic;
using UnityEngine;

public class GravMapGenerator2 : MapGenerator
{
    //GOAL
    //Exclude moved blocks from being checked in the loop

    List<Vector2Int> moved;

    void Start()
    {
        GenerateMap();
        RandomGradientFill();
        SaveMap();
        FindCore();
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

    protected override void ApplyGravity()
    {
        moved = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {

                Vector2Int curr = new Vector2Int(x, y);
                List<Vector2Int> targets = GetCellsBelow(x, y);
                Vector2Int target = FindLeastDense(x, y, targets);
                if (target != curr && !moved.Contains(curr))
                {
                    moved.Add(curr);
                    moved.Add(target);


                    int density = map[x, y];
                    map[x, y] = map[target.x, target.y];
                    map[target.x, target.y] = density;
                }


            }
        }
    }
}
