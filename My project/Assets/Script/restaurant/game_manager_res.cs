using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


public class game_manager_res : MonoBehaviour
{
    //modifier
    public Material[] materials = new Material[7];

    public joueur_res player;

    public bool cible_visible = false;
    //client
    [Header("==== client ====")]
    public GameObject[] spawn_point_NPC = new GameObject[5];
    private MeshRenderer spawn_point_NPC_renderer;
    public GameObject prefab_npc;
    public int nombre_client = 0;
    public bool spawn_NPC_ready = true;
    public int max_file = 10;               // au-delà, les nouveaux clients font demi-tour
    public float distance_decision = 15f;  // distance du poste de commande à laquelle le client décide


    public Queue<GameObject> NPC_commande = new Queue<GameObject>();
    public Queue<GameObject> NPC_mange = new Queue<GameObject>();
    public Queue<GameObject> NPC_range = new Queue<GameObject>();
    public Queue<GameObject> NPC_sort = new Queue<GameObject>();

    //plat
    [Header("==== plat ====")]
    public GameObject[] forme;           // 0 = vide, 1 = Cube, 2 = Sphere, 3 = Cylinder
    public Material[] materials_forme;   // blanc, vert, rouge, bleu

    // toutes les commandes possibles : nom ("Cube rouge") -> (forme, couleur)
    // x = index dans forme, y = index dans materials_forme
    public Dictionary<string, Vector2Int> commandes = new Dictionary<string, Vector2Int>();

    [Header("==== viande ====")]
    public float taille_viande = 0.3f;
    public int viande_depart = 10; // nombre de viandes de chaque forme au départ
    public GameObject position_stock_viande;
    public Color couleur_viande_crue = new Color(0.9f, 0.45f, 0.45f);


    //cible
    [Header("==== cible ====")]
    public List<GameObject> all_cible; 
    public Material[] cible_material = new Material[5];
    public GameObject commande_poste;
    private MeshRenderer commande_poste_renderer;

    public GameObject prefab_table;
    public List<GameObject> table;
    public Material[] table_material = new Material[2];


    public GameObject plateau_poste;
    private MeshRenderer plateau_poste_renderer;

    public GameObject[] sortie_porte = new GameObject[2];
    private MeshRenderer sortie_porte_renderer;

    //assiete
    [Header("==== assiete/plateau ====")]

    public int nombre_assiete = 10;
    public GameObject position_assiete_sale;
    public GameObject position_assiete_propre;
    public GameObject assiete_prefab;
    public Stack<GameObject> stack_assiete_sale = new Stack<GameObject>();
    public Stack<GameObject> stack_assiete_propre = new Stack<GameObject>();
    public Material[] materials_assiete;

    //debug
    [Header("==== touche debug ====")]
    [SerializeField] KeyCode spawn_NPC_now = KeyCode.Keypad8;


    //texte
    [Header("=== Texte ====")]
    public GameObject NPC_commande_text_GO;
    public TMP_Text NPC_commande_text;
    public GameObject NPC_commande_panel_GO;
    public GameObject CrossHair;


    // Awake passe avant le Start des clients : le dictionnaire est prêt quand ils commandent
    void Awake()
    {
        creer_commandes();
    }

    // remplit le dictionnaire avec toutes les combinaisons forme + couleur
    void creer_commandes()
    {
        commandes.Clear();
        for (int f = 1; f < forme.Length; f++) // 0 = "vide", on ne le commande pas
        {
            for (int c = 0; c < materials_forme.Length; c++)
            {
                string nom = forme[f].name + " " + materials_forme[c].name;
                commandes[nom] = new Vector2Int(f, c);
            }
        }
        print(commandes.Count + " commandes possibles : " + string.Join(", ", commandes.Keys));
    }

    // une commande au hasard dans le dictionnaire (renvoie son nom)
    public string commande_au_hasard()
    {
        List<string> noms = new List<string>(commandes.Keys);
        return noms[Random.Range(0, noms.Count)];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindAnyObjectByType<joueur_res>();

        trouver_les_entrée();
        trouver_les_sortie();

        couleur_cible();

        for (int i = 0; i < nombre_assiete; i++)
        {
            new_assiete_propre();
        }

        // stock de départ : une rangée par forme (Cube, Sphere, Cylinder)
        for (int f = 1; f < forme.Length; f++)
        {
            for (int i = 0; i < viande_depart; i++)
            {
                GameObject v = creer_viande(f, position_stock_viande.transform.position + new Vector3((f - 1) * 0.45f, 0, i * 0.4f));
                v.GetComponent<Rigidbody>().isKinematic = true;
            }
        }

        enlever_commande();

    }

    // Update is called once per frame
    void Update()
    {
        //reset
        if (cible_visible == false)
        {
            foreach ( GameObject cible_ in all_cible)
            {
                cible_.GetComponent<MeshRenderer>().enabled = false;
            }
        }
        else
            foreach (GameObject cible_ in table)
            {
                cible_.GetComponent<MeshRenderer>().enabled = true;
            }
        if (NPC_mange.Count > 0)
        {
            if (NPC_mange.Peek().GetComponent<NPC_res>().table_list == false || NPC_mange.Peek().GetComponent<NPC_res>().plateau_list == true)
            {
                GameObject npc_vers_plateau = NPC_mange.Dequeue();
                NPC_range.Enqueue(npc_vers_plateau);
            }
        }
        if (NPC_range.Count > 0)
        {
            if (NPC_range.Peek().GetComponent<NPC_res>().plateau_list == false || NPC_range.Peek().GetComponent<NPC_res>().sortie_list == true)
            {
                GameObject npc_vers_sortie = NPC_range.Dequeue();
                NPC_sort.Enqueue(npc_vers_sortie);
            }
        }

        if (spawn_NPC_ready == true)
        {
            StartCoroutine(spawn_NPC());
        }

        //debug
        if (Input.GetKeyDown(spawn_NPC_now))
        {
            Instantiate(prefab_npc, spawn_point_NPC[Random.Range(0, spawn_point_NPC.Length)].transform.position, Quaternion.identity);
            nombre_client++;
        }
    }

    // le joueur donne une assiette à un client : on vérifie la commande
    public bool servir(NPC_res client, assiette plat)
    {
        if (NPC_commande.Count == 0 || NPC_commande.Peek() != client.gameObject)
        {
            print("ce client n'est pas le premier de la file");
            return false;
        }

        viande v = plat.viande_posee;
        if (v == null)
        {
            print("l'assiette est vide");
            return false;
        }
        if (v.couleur == null)
        {
            print("la viande n'est pas cuite");
            return false;
        }
        if (v.forme_index != client.numero_forme_demander || v.couleur != client.couleur_demander)
        {
            print("ce n'est pas ce que j'ai commandé, je veux un(e) " + client.forme_demander.name + " " + client.couleur_demander.name);
            return false;
        }

        print("commande valide");
        NPC_commande.Dequeue();
        client.commande_list = false;
        client.table_list = true;
        client.a_une_assiette = true;
        NPC_mange.Enqueue(client.gameObject);

        // l'assiette part avec le client (elle reviendra sale)
        retirer_de_la_pile(plat.gameObject);
        Destroy(plat.gameObject); // détruit aussi la viande posée dessus
        return true;
    }

    // un PNJ touché par une balle lâche une viande de forme au hasard
    public void lacher_viande(Vector3 position)
    {
        creer_viande(Random.Range(1, forme.Length), position + Vector3.up * 0.5f); // on saute 0 = "vide"
    }

    // crée une viande crue de la forme f (index dans forme)
    GameObject creer_viande(int f, Vector3 position)
    {
        GameObject v = Instantiate(forme[f], position, Quaternion.identity);
        v.name = "viande " + forme[f].name;
        v.transform.localScale = Vector3.one * taille_viande;
        v.AddComponent<viande>().forme_index = f; // ajoute aussi portable + Rigidbody

        // couleur "crue" (URP utilise _BaseColor, le shader standard _Color)
        Material m = v.GetComponent<MeshRenderer>().material;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", couleur_viande_crue);
        else m.color = couleur_viande_crue;
        return v;
    }

    void couleur_cible()
    {
        commande_poste = GameObject.FindGameObjectWithTag("commande");
        plateau_poste = GameObject.FindGameObjectWithTag("plateau");
        all_cible.Add(commande_poste);
        all_cible.Add(plateau_poste);

        commande_poste_renderer = commande_poste.GetComponent<MeshRenderer>();
        plateau_poste_renderer = plateau_poste.GetComponent<MeshRenderer>();

        commande_poste_renderer.material = cible_material[1];
        plateau_poste_renderer.material = cible_material[3];

        foreach (GameObject table_point in table)
        {
            if (table_point.CompareTag("table"))
            {
                Renderer table_point_renderer = table_point.GetComponent<MeshRenderer>();
                table_point_renderer.material = table_material[0];
            }
            all_cible.Add(table_point);
        }
    }

    void trouver_les_entrée()
    {
        foreach (GameObject spawn_point in spawn_point_NPC)
        {
            if (spawn_point.CompareTag("spawn_npc"))
            {
                spawn_point_NPC_renderer = spawn_point.GetComponent<MeshRenderer>();
                spawn_point_NPC_renderer.material = cible_material[0];
            }
            all_cible.Add(spawn_point);
        }
    }
    void trouver_les_sortie()
    {
        foreach (GameObject sortie_point in sortie_porte)
        {
            if (sortie_point.CompareTag("sortie"))
            {
                sortie_porte_renderer = sortie_point.GetComponent<MeshRenderer>();
                sortie_porte_renderer.material = cible_material[4];
            }
            all_cible.Add(sortie_point);
        }
    }
    // --- piles d'assiettes : on ne prend que celle du haut ---
    public Stack<GameObject> pile_de(GameObject assiete)
    {
        if (stack_assiete_propre.Contains(assiete)) return stack_assiete_propre;
        if (stack_assiete_sale.Contains(assiete)) return stack_assiete_sale;
        return null;
    }

    public void retirer_de_la_pile(GameObject assiete)
    {
        if (stack_assiete_propre.Count > 0 && stack_assiete_propre.Peek() == assiete) stack_assiete_propre.Pop();
        else if (stack_assiete_sale.Count > 0 && stack_assiete_sale.Peek() == assiete) stack_assiete_sale.Pop();
    }

    // assiette reposée près de sa pile : elle revient sur le dessus
    public bool ranger_assiette(assiette a)
    {
        if (a.viande_posee != null) return false;
        Stack<GameObject> pile = a.sale ? stack_assiete_sale : stack_assiete_propre;
        Vector3 base_pile = (a.sale ? position_assiete_sale : position_assiete_propre).transform.position;
        Vector3 ecart = a.transform.position - base_pile;
        ecart.y = 0;
        if (ecart.magnitude > 1f) return false;

        a.transform.position = base_pile + Vector3.up * 0.2f * pile.Count;
        a.transform.rotation = Quaternion.identity;
        pile.Push(a.gameObject);
        return true;
    }

    // --- file des clients ---
    public int place_dans_la_file(GameObject client)
    {
        return System.Array.IndexOf(NPC_commande.ToArray(), client);
    }

    // enlève un client de toutes les files (sans changer l'ordre des autres)
    public void retirer_des_files(GameObject client)
    {
        NPC_commande = sans(NPC_commande, client);
        NPC_mange = sans(NPC_mange, client);
        NPC_range = sans(NPC_range, client);
        NPC_sort = sans(NPC_sort, client);
    }

    Queue<GameObject> sans(Queue<GameObject> file, GameObject client)
    {
        return new Queue<GameObject>(file.Where(c => c != client));
    }

    // un client touché par une balle meurt, qu'il soit premier de la file ou non
    public void tuer_client(NPC_res client)
    {
        if (client.mort) return;
        client.mort = true;

        lacher_viande(client.transform.position);
        if (player.dialogue) enlever_commande();
        client.liberer_chaise();
        // s'il avait déjà été servi, son assiette revient sale (sinon elle serait perdue)
        if (client.a_une_assiette) new_assiete_sale();

        retirer_des_files(client.gameObject);
        client.gameObject.SetActive(false);
        Destroy(client.gameObject);
    }

    public void new_assiete_sale()
    {

        int nb_assiete = stack_assiete_sale.Count;
        float eppaiseur = 0.20f; //

        GameObject assiete_temp = Instantiate(assiete_prefab);

        stack_assiete_sale.Push(assiete_temp);
        assiete_temp.GetComponent<MeshRenderer>().material = materials_assiete[UnityEngine.Random.Range(0, materials_assiete.Length)];

        // on peut porter les assiettes sales jusqu'à la zone de lavage
        if (assiete_temp.GetComponent<portable>() == null)
        {
            assiete_temp.AddComponent<portable>();
        }

        assiete_temp.AddComponent<assiette>().sale = true;

        // on place seulement la nouvelle assiette en haut de la pile
        // (sinon celles déjà posées dans la zone de lavage seraient ramenées ici)
        assiete_temp.transform.position = position_assiete_sale.transform.position + Vector3.up * eppaiseur * nb_assiete;
    }

    // appelé par la zone de lavage : l'assiette sale disparaît et une propre arrive sur la pile propre
    public void laver_assiete(GameObject assiete)
    {
        retirer_de_la_pile(assiete);
        Destroy(assiete);
        new_assiete_propre();
    }

    public void new_assiete_propre()
    {

        int nb_assiete = stack_assiete_propre.Count;
        float eppaiseur = 0.20f; //

        GameObject assiete_temp = Instantiate(assiete_prefab);

        stack_assiete_propre.Push(assiete_temp);
        assiete_temp.GetComponent<MeshRenderer>().material = materials[0];

        // une assiette propre se porte et reçoit la viande
        if (assiete_temp.GetComponent<portable>() == null)
        {
            assiete_temp.AddComponent<portable>();
        }
        assiete_temp.AddComponent<assiette>();

        // on place seulement la nouvelle assiette en haut de la pile
        assiete_temp.transform.position = position_assiete_propre.transform.position + Vector3.up * eppaiseur * nb_assiete;
    }



    public void afficher_commande(GameObject nom)
    {
        CrossHair.SetActive(false);
        NPC_commande_panel_GO.SetActive(true);
        NPC_commande_text_GO.SetActive(true);
        NPC_commande_text.text = "Bonjour je veux un(e) " + nom.GetComponent<NPC_res>().nom_commande;

        player.GetComponent<joueur_res>().can_move = false;
        player.GetComponent<joueur_res>().dialogue = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

    }

    public void enlever_commande()
    {
        CrossHair.SetActive(true);
        NPC_commande_panel_GO.SetActive(false);
        NPC_commande_text_GO.SetActive(false);

        NPC_commande_text.text = "";

        player.GetComponent<joueur_res>().can_move = true;
        player.GetComponent<joueur_res>().dialogue = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }



    IEnumerator spawn_NPC()
    {
        spawn_NPC_ready = false;
        yield return new WaitForSeconds(Random.Range(5, 30));
        nombre_client++;
        Instantiate(prefab_npc, spawn_point_NPC[Random.Range(0, spawn_point_NPC.Length)].transform.position, Quaternion.identity);
        spawn_NPC_ready = true;
    }
}
