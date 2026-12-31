using UnityEngine;

public class Water : Liquid
{


    //Constructor   
    public Water()
    {
        _name = "Water";
        description = "Liquid Water, freezes into Ice and ";

        color = new Color(.1f, .1f, .8f, 0.8f);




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
