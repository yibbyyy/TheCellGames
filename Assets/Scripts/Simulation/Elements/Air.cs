using UnityEngine;

public class Air : Element
{
    public Air()
    {
        _name = "Air";
        description = "Empty State with Air Resistance";

        color = new Color(0f, 0f, 0f, 0f);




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
