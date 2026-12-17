using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms.Impl;

public class NPC_res : MonoBehaviour
{
    public NavMeshAgent agent;
    public game_manager_res manager;
    public table_res table_script;
    public MeshRenderer couleur_client;

    public string nom_commande;          // clé dans manager.commandes (ex : "Cube rouge")
    public int numero_forme_demander;
    public GameObject forme_demander ;
    public Material couleur_demander ;

    public int numero_couleur_demander;
    public GameObject commande_poste; 
    public GameObject table; 
    public GameObject plateau_poste; 
    public bool commande_list = true;
    public bool table_list = false;
    public bool plateau_list = false;
    public bool sortie_list = false;

    public int numero_table;

    public int sortie_choose = 0;
    public bool en_attente = false;

    [Header("=== patience ===")]
    public float patience = 30f;      // secondes max au poste de commande avant de partir
    public float temps_attente = 0f;

    [Header("=== file ===")]
    public float espace_file = 1.2f;
    public bool a_une_assiette = false;
    public bool mort = false;
    public bool dans_la_file = false;
    bool a_decide = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<game_manager_res>();
        commande_poste = GameObject.FindGameObjectWithTag("commande");
        table = GameObject.FindGameObjectWithTag("table");
        plateau_poste  = GameObject.FindGameObjectWithTag("plateau");

        name = "client "+ manager.nombre_client ;
        couleur_client = GetComponent<MeshRenderer>();
        
        // le client choisit sa commande dans le dictionnaire du manager
        nom_commande = manager.commande_au_hasard();
        Vector2Int commande = manager.commandes[nom_commande];
        numero_forme_demander = commande.x;
        forme_demander = manager.forme[numero_forme_demander];
        numero_couleur_demander = commande.y;
        couleur_demander = manager.materials_forme[numero_couleur_demander];
        sortie_choose = Random.Range(0,manager.sortie_porte.Length);
        numero_table = -1; // pas encore de chaise
    }

    // Update is called once per frame
    void Update()
    {
        //selection de la couleur pour le 1er de la file
        if (manager.NPC_commande.Count > 0)
        {
            if (manager.NPC_commande.Peek() == gameObject)
            {
                couleur_client.material = manager.materials[2];
            }
            else
            {
                couleur_client.material = manager.materials[0];
            }
        }
        else
        {
            couleur_client.material = manager.materials[0];
        }

        // en approchant du restaurant : on entre dans la file, ou demi-tour si elle est pleine
        if (commande_list == true && !a_decide)
        {
            Vector3 ecart = commande_poste.transform.position - transform.position;
            ecart.y = 0;
            if (ecart.magnitude > manager.distance_decision)
            {
                agent.SetDestination(commande_poste.transform.position);
                return;
            }
            rejoindre_la_file();
        }

        //1er étape : faire la queue devant le poste de commande
        if (commande_list == true)
        {
            int place = Mathf.Max(0, manager.place_dans_la_file(gameObject));
            Vector3 ma_place = commande_poste.transform.position + Vector3.right * espace_file * place;
            if (!arrive(ma_place))
            {
                agent.SetDestination(ma_place);
            }
            else if (place == 0)
            {
                // premier de la file au poste de commande : la patience diminue
                temps_attente += Time.deltaTime;
                if (temps_attente > patience)
                {
                    partir_fache();
                }
            }
        }

        //2e étape vers la table pour manger
        if (table_list == true)
        {
            // on cherche une chaise seulement si on n'en a pas encore (-1 = pas de chaise)
            if (numero_table == -1)
            {
                for (int i = 0; i < manager.table.Count; i++)
                {
                    table_res chaise = manager.table[i].GetComponent<table_res>();
                    if (chaise.is_free)
                    {
                        chaise.is_free = false; // on la reserve tout de suite
                        numero_table = i;
                        break; // on garde la 1ere chaise libre trouvee
                    }
                }
            }


            if (numero_table != -1)
            {
                if (!arrive(manager.table[numero_table].transform.position))
                {
                    couleur_client.material = manager.materials_forme[numero_couleur_demander];
                    va_a_table();
                }
                else
                {
                    if (!en_attente)
                    {
                        en_attente = true;
                        StartCoroutine(attendre());
                    }
                }
            }
        }

        //3e étape va ranger son plateau
        if (plateau_list == true)
        {
            // on libere SA chaise une seule fois
            liberer_chaise();
            if (!arrive(plateau_poste.transform.position))
            {
                va_au_plateau();
                couleur_client.material = manager.materials[0];
            }
            else
            {
                if (!en_attente)
                {
                    en_attente = true;
                    StartCoroutine(attendre());
                }
            }
        }

        //4e étape sort du restaurant
        if (sortie_list == true)
        {
            if (!arrive(manager.sortie_porte[sortie_choose].transform.position))
            {
                va_sortir();
                couleur_client.material = manager.materials[1];
            }
            else
            {
                manager.retirer_des_files(gameObject);
                Destroy(gameObject);
            }
        }
    }


    // décision unique du client : faire la queue ou repartir
    public void rejoindre_la_file()
    {
        a_decide = true;
        if (manager.NPC_commande.Count < manager.max_file)
        {
            manager.NPC_commande.Enqueue(gameObject);
            dans_la_file = true;
        }
        else
        {
            print(name + " : trop de monde, je fais demi-tour");
            manager.NPC_sort.Enqueue(gameObject);
            commande_list = false;
            sortie_list = true;
        }
    }

    // le client a trop attendu : il quitte la file et sort du restaurant
    void partir_fache()
    {
        print(name + " en a marre d'attendre et s'en va !");

        // si le joueur lisait sa commande, on ferme l'UI
        if (manager.player.dialogue)
        {
            manager.enlever_commande();
        }

        manager.retirer_des_files(gameObject);
        manager.NPC_sort.Enqueue(gameObject);
        commande_list = false;
        sortie_list = true;
    }

    // arrivé ? (on ignore la hauteur)
    bool arrive(Vector3 cible)
    {
        cible.y = transform.position.y;
        return Vector3.Distance(cible, transform.position) <= 0.6f;
    }

    public void liberer_chaise()
    {
        if (numero_table != -1)
        {
            manager.table[numero_table].GetComponent<table_res>().is_free = true;
            numero_table = -1;
        }
    }
    void va_a_table()
    {
        agent.SetDestination(manager.table[numero_table].transform.position);
    }
    void va_au_plateau()
    {
        agent.SetDestination(plateau_poste.transform.position);
    }
    void va_sortir()
    {
        agent.SetDestination(manager.sortie_porte[sortie_choose].transform.position);
    }




    IEnumerator attendre()
    {
        if (table_list == true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 10f));
            table_list = false;
            plateau_list = true;
        }
        else if (plateau_list == true) // "else" : on n'attend au plateau que si on y est vraiment arrive
        {
            yield return new WaitForSeconds(Random.Range(1f, 3f));
            plateau_list = false;
            manager.new_assiete_sale();
            a_une_assiette = false;
            sortie_list = true;
        }
        en_attente = false;
    }
}
