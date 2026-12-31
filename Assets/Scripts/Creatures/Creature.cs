using System.Collections.Generic;
using UnityEngine;

public class Creature : MonoBehaviour
{
    //what is a creature in this sense
    //A creature is a collection of body parts and behavior modules.
    //Behavior modules update slightly while the creature is alive. This can be from nearby similar creatures leaving an impression,
    //or an event that permanently altered ones decision making.
    //body parts change less over time. Aside from growing from a spawn into a fully grown creature, creatures' body parts shouldn't radically change within a single generation
    //Evolution, mutation and generations.
    
    string species;
    List<DecisionModule> modules;
    Head head;
    Skeleton skeleton;
    Creature(string name)
    {
        species = name;
        head = new Head();
        skeleton = new Skeleton(head);
    }
    

    
    Creature SpawnCreature(Creature x, Creature y)
    {
        return x;
    }

    Creature ReproduceCreature(Creature c)
    {
        return c; 
    }

    void Mutate()
    {

    }

}

public class Skeleton : MonoBehaviour
{
    public Skeleton(Head head)
    {
        Spine spine = new Spine();
        
    }
}
