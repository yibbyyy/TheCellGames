using System.Collections.Generic;
using UnityEngine;

public class BodyPart : MonoBehaviour
{
    //public List<BodyPart> parts;
}

public class Head : BodyPart
{
    Spine spine;
}

//This 
public class Spine : BodyPart 
{
    Vertebrae[] verts;

    public Spine()
    {
        verts = new Vertebrae[2];  
    }
}

public class Vertebrae : MonoBehaviour
{
    BodyPart[] limbs = new BodyPart[2];    
}

public class Limb : BodyPart 
{ 
    
}

public class Bone : BodyPart
{

}





