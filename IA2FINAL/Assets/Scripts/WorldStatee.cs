using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldStatee 
{
    public float stamina = 100f;
    public int inventorySize = 0;
    public bool veoObjeto = false;
    public bool tengoMezcla = false;
    public bool tengoIngredientes = false;
    public bool tengoTortaSinVela = false;
    public bool tengoTortaConVela = false;
    public bool tengoVela = false;
    public bool tengohornocerca = false;
    public bool IsMoving = false;
    //public bool velaEncendida = false;

    public WorldStatee Clone()
    {
        return (WorldStatee)this.MemberwiseClone();
    }
}
