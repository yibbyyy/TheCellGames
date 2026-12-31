using UnityEngine;

public class Void : Element
{

    public Void()
    {
        _name = "Void";
        description = "Empty With no resistance";

        color = new Color(1f, 1f, 1f, 1f);




        flammable = false;
        explosive = false;
        meltable = true;

        hardness = 1;
    }

    public override void Step()
    {
        throw new System.NotImplementedException();
    }
}
