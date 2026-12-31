using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using Unity.VectorGraphics;
using UnityEngine;


//we should get some math going for chunk structure soon but for now lets keep it to
//1 Chunk = 512 * 512 Map 
public class Chunk
{
    /* Notice 
    
    switch to Particle[,]
    
    Bind Buffer to Particle array. Deploy renderer
    */

    //lil dependency here
    ChunkController ctrl;

    int width, height;
    public int x_index, y_index;
    //Soooo at some point we should find a different way to store this if we're going to 
    //be using particles to ref element data. 
    
    //
    
    
    public Element[,] map; //array to store elements
    public Particle[,] p_map;
    public ParticleData[,] p_data; 


    public ComputeBuffer p_buffer;
    public float4[,] render; //unused but optional color map
    Gravity gravity;


    public Chunk(ChunkController controller, int x, int y)
    {
        ctrl = controller;

        x_index = x;
        y_index = y;

        width = ctrl.chunkResolution;
        height = ctrl.chunkResolution;

        p_map = new Particle[width, height];
        p_map = ChunkGenerator.RandomFillParticleMap(p_map);

        p_data = new ParticleData[width, height];
        p_data = SyncData(p_map, p_data);
        //ConfigureParticleBuffer();
     }

    ParticleData[,] SyncData(Particle[,] p_map, ParticleData[,] p_data)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++) 
            {
                p_data[i, j] = p_map[i, j].data;
            }
        }
        return p_data;
    }

    public ParticleData[,] AutoSync()
    {
        return SyncData(p_map,p_data);
    }

    //Create a compute buffer size of chunk with data size of particle
    //void ConfigureParticleBuffer()
    //{
    //    p_buffer = new ComputeBuffer(width * height, Marshal.SizeOf<Particle>());
    //}
    
   
    //set buffer with particle map after updating pmap
    //void SetBuffer()
    //{
    //    p_buffer.SetData(p_map);
    //}


    #region Matrix Methods



    //calls step on each element to do their behavior on updated
    void StepAll() 
    { 
    
    }

    //get and all its overloads

    public Particle get(Vector3 pos) 
    {
        return get(pos.x, pos.y);
    }

    
    public Particle get(float x, float y)
    {
        return p_map[(int)x, (int)y];
    }

    public Particle get(int x, int y)
    {
        if (isInBounds(x,y))
            return p_map[x,y];

        else 
            return null;
    }

    public bool isInBounds(Vector2 vec)
    {
        return isInBounds((int)vec.x, (int)vec.y);
    }

    public bool isInBounds(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }




    public void SwapCells(int x, int y, int target_x, int target_y)
    {
        Particle cell = get(x, y);
        Particle target = get(target_x, target_y);

        p_map[x, y] = target;
        p_map[target_x, target_y] = cell;
    }





    //this should give more data about the results of the move, meaning we should have a struct to evaluate 
    //given results. this will just step through 
    public Vector2 PlanMove(int x, int y)
    {
        Vector2 destination;

        Particle particle = p_map[x, y];
        float x_vel = particle.velocity.x;
        float y_vel = particle.velocity.y;

        float next_x, next_y;




        //we take a full length vector and use traverse matrix algorithm to step through each possible cell
        while (true) { 
        
        
        




        }








        destination = new Vector2(x_vel, y_vel);
        return destination;
    }

    //public int CheckMove(int x, int y, int nx, int ny)
    //{
    //    int res;


    //    return res;


    //}


    #endregion

    #region Matrix Maths
    
    
    /// <summary>
    /// Accepts a particles float position for params x and y as well as the particles velocity.
    /// Returns .... a collision? idk
    /// 
    /// 
    /// 
    /// </summary>
    /// <param name="x">Particles x position</param>
    /// <param name="y">Particles y position</param>
    /// <param name="vel">Particles stored velocity</param>
    void TraverseGrid(float x, float y, Vector2 vel)
    {
        Vector2 target = new Vector2(x + vel.x, y + vel.y);


        //take two points, the start and 

        int x_pos = (int)(x + 0.5f);
        int y_pos = (int)(y + 0.5f); 
        int x_target = (int)(target.x + 0.5f);
        int y_target = (int)(target.y + 0.5f);

        //if same place do nothing
        if (x_target == x_pos && y_target == y_pos)
        {
            return;
        }


        int xDiff = x_pos - x_target; //using int values, should consider floats maybe
        int yDiff = y_pos - y_target; //
        bool isXDiffLarger = Math.Abs(xDiff) > Math.Abs(yDiff);

        int xStep = xDiff < 0 ? 1 : -1;
        int yStep = yDiff < 0 ? 1 : -1;

        //Get Slope
        int longerSideLength = Math.Max(Math.Abs(xDiff), Math.Abs(yDiff));
        int shorterSideLength = Math.Min(Math.Abs(xDiff), Math.Abs(yDiff));
        float slope = (shorterSideLength == 0 || longerSideLength == 0) ? 0 : ((float)(shorterSideLength) / (longerSideLength));

        int shorterSideIncrease;
        for (int i = 1; i <= longerSideLength; i++)
        {
            shorterSideIncrease = (int)Math.Round(i * slope);
            int yIncrease, xIncrease;
            if (isXDiffLarger)
            {
                xIncrease = i;
                yIncrease = shorterSideIncrease;
            }
            else
            {
                yIncrease = i;
                xIncrease = shorterSideIncrease;
            }
            //this is where we gotta start updating behavior
            
            int currentY = y_pos + (yIncrease * yStep);
            int currentX = x_pos + (xIncrease * xStep);

            if (isInBounds(currentX, currentY))
            {
                //collided with a solid
                if (p_map[currentX, currentY].e_type != typeof(Air))
                {

                }

            }
        }

    }

    enum MoveResult 
    {
        Bounce,
        Destroy,
        Continue,
        

    }



    MoveResult EvaluateMove(int x, int y, int next_x, int next_y)
    {

        MoveResult res;

        res = MoveResult.Bounce;


        return res;       
    }










    #endregion


}


public class ChunkStack
{

}
