using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class gama_manager : MonoBehaviour
{
    public GameObject prefab_npc;
    public Material[] materials = new Material[3];
    public GameObject newClient;
    public GameObject cible;
    public MeshRenderer cible_renderer;
    public Queue<GameObject> client = new Queue<GameObject>();

  [SerializeField] KeyCode add_one = KeyCode.Keypad5;
  [SerializeField] KeyCode suivant = KeyCode.Keypad4;



    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            newClient = Instantiate(prefab_npc, new Vector3 (Random.Range(5,0),0, Random.Range(5, 0)), Quaternion.identity);
            client.Enqueue(newClient);
            newClient.name = "Client " + i;

        }
        cible = GameObject.FindGameObjectWithTag("cible");
        cible_renderer = cible.GetComponent<MeshRenderer>();
        cible_renderer.material = materials[0];
    }
    void Update()
    {
        if(Input.GetKeyDown(add_one))
        {
            newClient = Instantiate(prefab_npc, new Vector3(Random.Range(5, 0), 0, Random.Range(5, 0)), Quaternion.identity);
            client.Enqueue(newClient);
            newClient.name = "Client add " + (client.Count - 1);
        }
        if(Input.GetKeyDown(suivant))
        {
            if(client.Count > 0)
            {
                GameObject ancien_client = client.Dequeue();
                Destroy(ancien_client);
            }
        }
        client.Peek().GetComponent<NPC>().isfirst = true;
    }
}
