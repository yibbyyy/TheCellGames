using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Stone : MovableSolid
{

    public Stone()
    {
        _name = "Stone";
        description = "Solid";

        color = new Color(.9f, .9f, .9f, 0.8f);




        flammable = false;
        explosive = false;
        meltable = true;

        hardness = 2;
    }



    public override void Step()
    {
        throw new System.NotImplementedException();
    }
}
