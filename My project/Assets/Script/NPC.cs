using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    
    [SerializeField] GameObject cible;
    public MeshRenderer moi;
    public gama_manager manager;
    public bool isfirst = false;
    NavMeshAgent agent;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        cible = GameObject.FindGameObjectWithTag("cible");
        manager = FindAnyObjectByType<gama_manager>();
        moi = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        if (manager.client.Peek().name == name )
        {
            if(transform.position != cible.transform.position)
            {
                come_here();
            }
        }
        if (isfirst == true)
        {
            moi.material = manager.materials[1];

        }
        else
        {
            moi.material = manager.materials[0];

        }

    }
    void come_here()
    {
        agent.SetDestination(cible.transform.position);
    }
}
