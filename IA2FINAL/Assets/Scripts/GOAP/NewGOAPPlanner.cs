using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NewGOAPPlanner : MonoBehaviour
{
    public IEnumerable<GameAction> Plan(WorldStatee state)
    {
        var actions = new List<GameAction> { NewGOAPAction.Iddle, NewGOAPAction.BakeCake, NewGOAPAction.CollectObjects, NewGOAPAction.MixIngredients, NewGOAPAction.Rest, NewGOAPAction.BlowTheCandle };

        return actions.Where(action => action.Precondition(state));
    }
}
