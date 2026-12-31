using UnityEngine;

public abstract class Element
{
    //ID Variables
    //uint id
    public string _name;
    public Color color;
    public string description;






    //physics variables **** These are getting put in the particle wrapper ****
    public float mass;
    public float inertial_resistance;
    public float linear_velocity;

    public bool isFalling;
    public bool isFreeFalling;


    //Interaction Variables
    //bools
    public bool flammable;
    public bool explosive;
    public bool meltable;

    public int hardness;
    //Reflective/refractive stuff? for lighting?

    //Moore Neighborhood struct could hold neighbors 


    #region Methods


    public abstract void Step();



    //
    public virtual void Update()
    {
        //Neighbors GetNeighbors(); 
        //UpdateState();
    }

    



    #endregion



}


public struct Neighborhood 
{
    //array 
    Element[] neighbors;

    //public Neighborhood()
    //{

        
    //}

}







public abstract class Solid : Element
{

}

public abstract class ImmovableSolid : Solid
{

}

public abstract class MovableSolid : Solid
{

}


public abstract class Fluid : Element
{
    public float dispersion_rate;

}

public abstract class Liquid : Fluid
{

}

public abstract class Gas : Fluid
{

}

