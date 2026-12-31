using System.Collections.Generic;
using UnityEngine;

public class BadGravMapGenerator : MapGenerator
{
    private void Start()
    {
        GenerateMap();
        RandomGradientFill();
        FindCore();
    }

    protected override void ApplyGravity()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                List<Vector2Int> downCells = GetDownCells(x, y);
                for (int i = 0; i < downCells.Count; i++)
                {
                    Vector2Int cell = downCells[i];
                    if (IsDenser(x, y, cell.x, cell.y))
                    {
                        //Debug.Log($"({x}, {y} has lesser cell at ({cell.x}, {cell.y})");
                        int curr = map[x, y];
                        map[x, y] = map[cell.x, cell.y];
                        map[cell.x, cell.y] = curr;
                        break;
                    }
                }

            }
        }
    }
    /// <summary>
    /// checks if given cell has a value cell at given pos
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>if given y is at bottom of map returns false. returns true if map[x,y] > than map[x,y-1], else returns false</returns>
    bool IsDenser(int x, int y, int x2, int y2)
    {
        //if (y == 0) return false;
        if (map[x, y] > map[x2, y2]) return true;
        else return false;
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




    //lets test this with target cells.
    // we could also try fixing the logic on this one
    List<Vector2Int> GetDownCells(int x, int y)
    {
        int dirX = core.x - x;
        int dirY = core.y - y;

        List<Vector2Int> subCells = new List<Vector2Int>();


        if (dirX == 0)
        {

            if (dirY > 0)
            {
                subCells.Add(new Vector2Int(x, y + 1));
                subCells.Add(new Vector2Int(x + 1, y + 1));
                subCells.Add(new Vector2Int(x - 1, y + 1));
            }
            else if (dirY < 0)
            {
                subCells.Add(new Vector2Int(x, y - 1));
                subCells.Add(new Vector2Int(x + 1, y - 1));
                subCells.Add(new Vector2Int(x - 1, y - 1));
            }
        }

        if (dirY == 0)
        {
            if (dirX > 0)
            {
                subCells.Add(new Vector2Int(x + 1, y));
                subCells.Add(new Vector2Int(x + 1, y + 1));
                subCells.Add(new Vector2Int(x + 1, y - 1));
            }
            else if (dirX < 0)
            {
                subCells.Add(new Vector2Int(x - 1, y));
                subCells.Add(new Vector2Int(x - 1, y + 1));
                subCells.Add(new Vector2Int(x - 1, y - 1));
            }
        }

        else if (Mathf.Abs(dirX) > Mathf.Abs(dirY))
        {
            if (dirX > 0) subCells.Add(new Vector2Int(x + 1, y));
            else if (dirX < 0) subCells.Add(new Vector2Int(x - 1, y));
            if (dirY > 0) subCells.Add(new Vector2Int(x, y + 1));
            else if (dirY < 0) subCells.Add(new Vector2Int(x, y - 1));
        }
        else if (Mathf.Abs(dirY) > Mathf.Abs(dirX))
        {
            if (dirY > 0) subCells.Add(new Vector2Int(x, y + 1));
            else if (dirY < 0) subCells.Add(new Vector2Int(x, y - 1));
            if (dirX > 0) subCells.Add(new Vector2Int(x + 1, y));
            else if (dirX < 0) subCells.Add(new Vector2Int(x - 1, y));
        }
        else if (Mathf.Abs(dirY) == Mathf.Abs(dirX))
        {
            if (dirX > 0) subCells.Add(new Vector2Int(x + 1, y));
            else if (dirX < 0) subCells.Add(new Vector2Int(x - 1, y));
            if (dirY > 0) subCells.Add(new Vector2Int(x, y + 1));
            else if (dirY < 0) subCells.Add(new Vector2Int(x, y - 1));

        }

        /*
        for(int i =  0; i < subCells.Count; i++)
        {
            Debug.Log($"cell ({x}, {y}) down cell i = {i} at ({subCells[i]}");
        }
        */

        return subCells;
    }

}
