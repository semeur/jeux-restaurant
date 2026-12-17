using Unity.VisualScripting;
using UnityEngine;

public class table_res : MonoBehaviour
{
    public game_manager_res manager; 
    public bool is_free = true ;
    public Renderer mon_renderer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<game_manager_res>();
        mon_renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (is_free == false)
        {
            mon_renderer.material = manager.table_material[1];
        }
        else
        {
            mon_renderer.material = manager.table_material[0];
        }
    }
}
