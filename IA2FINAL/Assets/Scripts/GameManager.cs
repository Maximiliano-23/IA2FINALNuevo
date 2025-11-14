using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Things[] objets;
    public List<Things> InstancedObjects = new List<Things>();
    public List<Node> _node;

    public float TimerDesaparicion;
    public float TimerReaparicion;
    // Start is called before the first frame update
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    void Start()
    {
        // Verificar que haya suficientes nodos para instanciar todos los objetos
        if (objets.Length > _node.Count)
        {
            Debug.LogError("No hay suficientes nodos para instanciar todos los objetos.");
            return;
        }

        
        foreach (var obj in objets)
        {
            Node randomNode = null;

            
            while (randomNode == null)
            {
                int randomIndex = Random.Range(0, _node.Count);
                if (!_node[randomIndex].isOccupied)
                {
                    randomNode = _node[randomIndex];
                }
            }

            
            Things instance = Instantiate(obj, randomNode.transform.position, Quaternion.identity);

            
                InstancedObjects.Add(instance); 
                //Debug.Log(thingComponent);
                randomNode.isOccupied = true; 

            if (instance.gameObject.layer == LayerMask.NameToLayer("Destructor"))
            {
                StartCoroutine(HandleVisibility(instance.gameObject));
            }
        }
    }

    private IEnumerator HandleVisibility(GameObject obj)
    {
        while (true) 
        {
            
            ActiveObject(obj);
            yield return new WaitForSeconds(TimerDesaparicion); 

            
            InactiveObject(obj);
            yield return new WaitForSeconds(TimerReaparicion); 

            
            RespawnInRandomNode(obj);
        }
    }
    public void ActiveObject(GameObject obj)
    {
        obj.SetActive(true);

    }

    public void InactiveObject(GameObject obj)
    {
        obj.SetActive(false);

    }
    private void RespawnInRandomNode(GameObject obj)
    {
        Node randomNode = null;

        // Buscar un nodo aleatorio que no esté ocupado
        while (randomNode == null)
        {
            int randomIndex = Random.Range(0, _node.Count);
            if (!_node[randomIndex].isOccupied)
            {
                randomNode = _node[randomIndex];
            }
        }

        
        obj.transform.position = randomNode.transform.position;
        randomNode.isOccupied = true; 
    }
}
