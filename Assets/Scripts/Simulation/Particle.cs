using Unity.Mathematics;
using System;
using UnityEngine;


//for passing to buffer.
public struct ParticleData
{
    public Vector2 position;
    public Vector2 velocity;
    public float4 color;
}




public class Particle
{

    

    public Type e_type;

    public ParticleData data;
    
    public Vector2 position {  get { return data.position; } set { data.position = value;} }
    public Vector2 velocity { get { return data.velocity; } set { data.velocity = value;} }

    public float4 color { get { return data.color; } set { data.color = value; } }




    public float temp;





    //create a structure which stores an element of each type at load time to reference properties
    //we also have to think of how to reference the properties from the particle quick. pointers are cool ig.


    public Particle(int x, int y, Type element_type)
    {
        //Type e_type = typeof(Element);
        //do some actual config here if error
        //Debug.Log($"element_type = {element_type}, {typeof(Element)}");
        if (element_type.BaseType == typeof(Element))
            return;

        //Debug.Log("trued");
        e_type = element_type;
        
        position = new Vector2(x, y);
        color = new float4 (ElementTypes.element_types[e_type].color.r,
                            ElementTypes.element_types[e_type].color.g, 
                            ElementTypes.element_types[e_type].color.b, 
                            ElementTypes.element_types[e_type].color.a);

        //Debug.Log($"element = {element_type} color = {color} ");
    }







    //the toy uses a std::vector to reference elemental properties.
    //idk how we are going to cache element types and properties in c# yet but we'll tink of something
    public void GetElementProperties()
    {

    }




    // Update is called once per frame
    void Update()
    {
        
    }
}
