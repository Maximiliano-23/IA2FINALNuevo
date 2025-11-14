using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CookAgent : MonoBehaviour
{
    public int Stamina = 100;
    public Image candleImage;
    public GameObject bakePosition;


    //public EventStateMachine _fsm;
    private NewGOAPPlanner goapPlanner;


    public float _viewRadiusAgent = 3;
    public float _viewAngle = 90;
    public List<Vector3> _pathToFollow = new List<Vector3>();
    public List<Node> _nodes = new List<Node>();
    public float moveSpeed;
    public PathFindingNew _pf;
    public List<GameObject> inventario = new List<GameObject>(); 
    public List<Things> _objects = new List<Things>();
    public float rangoDeteccion = 5f; 

    void Start()
    {
        
        _nodes = GameManager.instance._node;
        _pf = new PathFindingNew();
        _objects = GameManager.instance.InstancedObjects;
        
        goapPlanner = new NewGOAPPlanner();
        //Debug.Log(_objects);

        /*_fsm = new FiniteStateMachine();
        _fsm.AddState(CookAgentStates.CollectObjects, new CollectObjectsState(this, _nodes));
        _fsm.AddState(CookAgentStates.BlowTheCandle, new BlowCandleState(this, null));
        _fsm.AddState(CookAgentStates.Iddle, new IddleState(this,_nodes));
        _fsm.AddState(CookAgentStates.BakeCake, new BakeCakeState(this,null));
        _fsm.AddState(CookAgentStates.MixIngredients, new MixIngredientsState(this, null));

        _fsm.ChangeState(CookAgentStates.Iddle);*/




    }

    private void Update()
    {
        if (_pathToFollow.Count > 0)
        {
            TravelThroughPath();
        }
        else
        {
            DetectarObjetos();
        }

    }


    public void DetectarObjetos()
    {
        // Verificar si hay objetos instanciados
        if (_objects == null || _objects.Count == 0) return;

        GameObject objetoCercano = null;
        float distanciaCercana = float.MaxValue;

        
        foreach (Things objeto in _objects)
        {
            
            if (objeto.gameObject.activeSelf)
            {
                float distancia = Vector3.Distance(transform.position, objeto.ThingPos);
                // Encontrar el objeto más cercano
                if (distancia < distanciaCercana && distancia <= rangoDeteccion)
                {
                    distanciaCercana = distancia;
                    objetoCercano = objeto.gameObject;
                }
            }
        }

        
        if (objetoCercano != null && !inventario.Contains(objetoCercano))
        {
            Node targetNode = ObtenerNodoCercano(objetoCercano.transform.position);
            Node currentNode = ObtenerNodoActual();

            if (targetNode != null && currentNode != null)
            {
               
                List<Vector3> path = _pf.AStar(currentNode, targetNode);
                if (path != null && path.Count > 0)
                {
                    _pathToFollow = path;
                    
                }
            }
        }
    }
    


    public Node ObtenerNodoCercano(Vector3 position)
    {
        Node closestNode = null;
        float closestDistance = float.MaxValue;

        foreach (Node node in _nodes)
        {
            float distance = Vector3.Distance(position, node.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    public Node ObtenerNodoActual()
    {
        return ObtenerNodoCercano(transform.position);
    }
    /*void OnCollisionEnter(Collision col)
    {
        
        Things objetoCercano = col.gameObject.GetComponent<Things>();
        if (objetoCercano != null && inventario.Contains(objetoCercano.gameObject) == false)
        {
            
            AgregarAlInventario(objetoCercano.gameObject);
        }
    }*/
    public void AgregarAlInventario(GameObject objeto)
    {
        inventario.Add(objeto);
        // Eliminar el objeto de la lista de InstancedObjects en GameManager
        if (GameManager.instance.InstancedObjects.Contains(objeto.GetComponent<Things>()))
        {
            GameManager.instance.InstancedObjects.Remove(objeto.GetComponent<Things>());
        }

        Destroy(objeto);
        Debug.Log("Objeto agregado al inventario: " + objeto.name);
    }

    public void TravelThroughPath()
    {
        if (_pathToFollow == null || _pathToFollow.Count == 0) return;
        Vector3 posTarget = _pathToFollow[0];
        Vector3 dir = posTarget - transform.position;
        if (dir.magnitude < 0.05f)
        {
            //SetPosition(posTarget);
            _pathToFollow.RemoveAt(0);
        }

        Move(dir);
    }

    public void Move(Vector3 dir)
    {
        transform.LookAt(transform.position + dir, Vector3.back);
        transform.position += dir.normalized * moveSpeed * Time.deltaTime;
    }


    public bool InLineOfSight(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        return !Physics.Raycast(transform.position, dir, dir.magnitude);
    }

    public bool InFieldOfView(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        if (dir.sqrMagnitude > _viewRadiusAgent * _viewRadiusAgent) return false;
        if (!InLineOfSight(target)) return false;
        return Vector3.Angle(transform.forward, dir) <= _viewAngle / 2;
    }
}
public enum CookAgentStates
{
    Iddle,
    CollectObjects,
    MixIngredients,
    BakeCake,
    Rest,
    BlowTheCandle,
}