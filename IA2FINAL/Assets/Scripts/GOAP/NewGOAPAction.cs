using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewGOAPAction : MonoBehaviour
{
    public static GameAction Iddle = new GameAction(
       "Iddle",
       m => m.stamina < 100,
       m => m.IsMoving = false 
   );

    public static GameAction CollectObjects = new GameAction(
        "CollectObjects",
        m => m.veoObjeto && m.stamina >= 100,
        m =>
        {
            m.inventorySize += 1;
            m.IsMoving = true; 
            m.stamina -= 10; 
        }
    );

    public static GameAction MixIngredients = new GameAction(
        "MixIngredients",
        m => m.tengoIngredientes = true,
        m => m.tengoMezcla = true
    );

    public static GameAction BakeCake = new GameAction(
        "BakeCake",
        m => m.tengoMezcla && m.tengohornocerca,
        m => m.tengoTortaSinVela = true
    );

    public static GameAction BlowTheCandle = new GameAction(
        "BlowTheCandle",
        m => m.tengoTortaSinVela && m.tengoVela,
        m => m.tengoTortaConVela = true
    );

    public static GameAction Rest = new GameAction(
        "Rest",
        m => m.IsMoving = false,
        m => m.stamina = 100
    );
}
