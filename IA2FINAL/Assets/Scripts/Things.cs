using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Things : ObjectsBase
{
    private GameManager gameManager;
    private bool _insideInventory;
    public Vector3 ThingPos; //Guardo la pos de cada Obj

    void Start()
    {
        ThingPos = transform.position;
    }

    public override void OnInventoryAdd()
    {
        if (gameManager != null)
        {
            gameManager.InstancedObjects.Remove(this);
        }
    }

    public override void OnInventoryRemove()
    {
        
    }
}
