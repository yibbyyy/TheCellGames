using System;
using Unity.VisualScripting;
using UnityEngine;

public static class ChunkGenerator
{
    public static string seed;
    public static string randomSeed = DateTime.Now.ToString();
    public static bool useRandomSeed = true;
    [Range(0, 100)]
    public static int randomFillPercent;

    public static System.Random prng = new System.Random(randomSeed.GetHashCode());

    public static Particle[,] RandomFillParticleMap(Particle[,] p_map)
    {


        //for rng fills //should be able to opt out        
        //Idk if im ordering this correctly
        for (int x = 0; x < p_map.GetLength(0); x++)
        {
            for (int y = 0; y < p_map.GetLength(1); y++)
            {

                //Do Generation behavior here
                //set it up to select which type of random to use
                
                Particle p = new Particle(x, y, ElementTypes.GetRandomElementType(prng));
                p_map[x, y] = p;
                //Debug.Log($"p.color = {p.color}, ptype = {p.e_type}");
            }
        }

        return p_map;
    }




}
