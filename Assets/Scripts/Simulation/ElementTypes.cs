using UnityEngine;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;

public static class ElementTypes
{
    public static Dictionary<Type, Element> element_types;
    public static Type[] types;


    static ElementTypes() 
    {
        DoOnce(); 
    }


    public static void DoOnce()
    {
        types = new Type[]
        {
            typeof(Sand),
            typeof(Stone),
            typeof(Water),
            typeof(Air)
        };

        element_types = new Dictionary<Type, Element>();

        for (int i = 0; i < types.Length; i++)
        {
            Element e = (Element)Activator.CreateInstance(types[i]);
            element_types.Add(types[i], e);
        }
    }

     
    public static Element GetElement(Type type)
    {
        if (type != typeof(Element))
        {
            Debug.Log("type is not an element");
        }
    
        return element_types[type];   
    
    }


    public static Type GetRandomElementType(System.Random prng)
    {
        int index = prng.Next(0, types.Length);
        return types[index];
    }

}


//Find a way to quick access properties. 