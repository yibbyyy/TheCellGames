using UnityEngine;

public class Sand : MovableSolid
{

    public Sand()
    {
        _name = "Sand";
        description = "Powder solid";

        color = new Color(.8f, .8f, .1f, 0.8f);


        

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
