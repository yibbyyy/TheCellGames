using UnityEngine;

public abstract class Gravity
{
    public float gravity_coefficient;

    //idk what this is man 
    public struct GravityProperties
    {
        //i think i would like a configure gravity that sets up the local gravity "plan"
        //since for now these are chunk based, we could look into integrating these classes better.
        int[] map;
    }


    //idk about passing whole map, we could restructure somehow if need
    public abstract void DoGravity(int id, int[] map);
}

public class LinearGravity : Gravity
{

    Vector2Int dir;
    public override void DoGravity(int id, int[] map)
    {
        
    }
}

public class RadialGravity : Gravity 
{
    Vector2 core;

    public override void DoGravity(int id, int[] map)
    {
            
    }


}

public class NewtonianGravity : Gravity
{
// this is gonna take some ffting 
    public override void DoGravity(int id, int[] map)
    {
    }

}


//this is where this comes in handy, we can have a gravity map have a 
public class GravityMap 
{ 
    
}
