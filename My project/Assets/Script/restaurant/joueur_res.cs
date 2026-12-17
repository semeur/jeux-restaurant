using UnityEngine;

public class joueur_res : MonoBehaviour
{

    [Header("=== assignation ===")]
    public game_manager_res manager;
    public CharacterController caps;

    [Header("=== déplacement ===")]
    public float speed = 10f;
    public Vector3 mouvement =  Vector3.zero;
    public bool can_move = true;

    [SerializeField] KeyCode[] forward = { KeyCode.UpArrow,KeyCode.Z , KeyCode.W};
    [SerializeField] KeyCode[] back = { KeyCode.DownArrow,KeyCode.S ,};
    [SerializeField] KeyCode[] left = { KeyCode.LeftArrow,KeyCode.Q , KeyCode.A};
    [SerializeField] KeyCode[] right = { KeyCode.RightArrow,KeyCode.D };

    [Header("=== Camera ===")]
    public Camera cam_pov;
    private float rotationX = 0;
    private float rotationY = 0;
    public float sensibilite = 2f;
    public float distance = 4.5f;

    [Header("=== Interacton ===")]
    [SerializeField] KeyCode[] attraper = {KeyCode.Mouse0 , KeyCode.E};
    public bool dialogue = false;

    [Header("=== Porter ===")]
    public GameObject objet_porte;
    public float distance_porte = 1.5f;
    public Vector3 position_arme = new Vector3(0.35f, -0.35f, 0.6f); // droite, bas, devant (par rapport à la caméra)
    public int frame_prise = -1; // image où on a pris l'objet (évite de tirer en ramassant l'arme)

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // le joueur ne doit pas se viser lui-même (clic et balles)
        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        manager = GameObject.FindAnyObjectByType<game_manager_res>();

        manager.CrossHair.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        //réintialiser
        mouvement = Vector3.zero;
        float sourisX = Input.GetAxis("Mouse X");
        float sourisY = Input.GetAxis("Mouse Y");


        //UI ouverte 
        if (dialogue == true )
        {
            foreach(KeyCode sortir in attraper)
            {
                if( Input.GetKeyDown(sortir))
                {
                    manager.enlever_commande();
                }
            }
            return; 
        }

        /*touche */
        //déplacement
        if ( can_move == true )
        {
            foreach (KeyCode avancer in forward)
            {
                if (Input.GetKey(avancer))
                {
                    mouvement += transform.forward;
                }
            }
            foreach (KeyCode reculer in back)
            {
                if (Input.GetKey(reculer))
                {
                    mouvement += transform.TransformDirection(new Vector3(0, 0, -1));
                }
            }
            foreach (KeyCode gauche in left)
            {
                if (Input.GetKey(gauche))
                {
                    mouvement += transform.TransformDirection(Vector3.left);
                }
            }
            foreach (KeyCode droite in right)
            {
                if (Input.GetKey(droite))
                {
                    mouvement += transform.right;
                }
            }
        }

        //interaction
        foreach ( KeyCode touche in attraper)
        {
            if ( Input.GetKeyDown(touche))
            {
                
                if (touche == KeyCode.Mouse0 && objet_porte != null && objet_porte.GetComponent<arme>() != null)
                {
                    continue;
                }

                interagir();
                break;
                // avec l'arme en main le clic gauche tirer(arme)
            }
        }

        //click droit change la couleur de plaque de cuisson
        if (Input.GetKeyDown(KeyCode.Mouse1) && (objet_porte == null || objet_porte.GetComponent<arme>() == null))
        {
            changer_couleur_visee();
            //clic droit avec l'arme en main = on lance
        }

        // l'objet suit la caméra
        if (objet_porte != null)
        {
            //objet normal
            objet_porte.transform.position = cam_pov.transform.position + cam_pov.transform.forward * distance_porte;


            // l'arme : en bas à droite, la pointe vers le centre de l'écran
            if (objet_porte.GetComponent<arme>() != null)
            {
                Transform cam = cam_pov.transform;
                objet_porte.transform.position = cam.position + cam.right * position_arme.x + cam.up * position_arme.y + cam.forward * position_arme.z;

                // le point visé : ce que touche le centre de l'écran, sinon loin devant
                Vector3 point = cam.position + cam.forward * 50f;
                if (viser(out RaycastHit cible_visee)) point = cible_visee.point;

                // la baguette pointe vers le haut (axe Y) : on la couche de 90° pour qu'elle pointe vers le point
                objet_porte.transform.rotation = Quaternion.LookRotation(point - objet_porte.transform.position, cam.up) * Quaternion.Euler(90, 0, 0);
            }
        }

        /*camera*/
        if( can_move == true)
        {
            //definition des axe de rotation
            rotationY += sourisX * sensibilite;
            rotationX -= sourisY * sensibilite;

            // Limiter la rotation verticale
            rotationX = Mathf.Clamp(rotationX, -80f, 80f);

            // Rotation horizontale du joueur
            transform.localRotation = Quaternion.Euler(0, rotationY, 0);

            // Rotation verticale de la camera
            cam_pov.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        }


        //déplacement
        float deltaMove = speed * Time.deltaTime;
        caps.Move(deltaMove * mouvement);


        if (transform.position.y != 1)
        {
            transform.position = new Vector3(transform.position.x, 1, transform.position.z);
        }
    }

    // ce qu'on vise au centre de l'écran
    bool viser(out RaycastHit hit)
    {
        Ray ray = cam_pov.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        return Physics.Raycast(ray, out hit, distance);
    }

    public void changer_couleur_visee()
    {
        if (viser(out RaycastHit hit) && hit.collider.GetComponent<zone_cuisson>() != null)
        {
            hit.collider.GetComponent<zone_cuisson>().changer_couleur();
        }
    }

    // touche "attraper"
    public void interagir()
    {
        RaycastHit hit;
        bool touche_objet = viser(out hit);

        // si on porte un objet lache , sinon on porte
        if (objet_porte != null)
        {
            if (!touche_objet || !utiliser_sur(hit.collider.gameObject))
            {
                poser_objet();
            }
            return;
        }

        if (!touche_objet) return;
        GameObject cible = hit.collider.gameObject;
        // collider d'un enfant (ex : le cube de la baguette) : on prend l'objet qui a le Rigidbody
        if (cible.GetComponent<portable>() == null && hit.collider.attachedRigidbody != null) cible = hit.collider.attachedRigidbody.gameObject;

        if (cible.GetComponent<NPC_res>() != null && manager.NPC_commande.Count > 0 && manager.NPC_commande.Peek() == cible)
        {
            manager.afficher_commande(cible);
        }
        // objet portable : on le prend
        else if (cible.GetComponent<portable>() != null)
        {
            prendre(cible);
        }
        // zone de lavage : on lance le lavage des assiettes sales posées dedans
        else if (cible.GetComponent<zone_lavage>() != null)
        {
            cible.GetComponent<zone_lavage>().laver();
        }
    }

    // la zone de lavage sur laquelle est posée cette assiette (null sinon)
    //verrifier
    zone_lavage zone_de(GameObject objet)
    {
        foreach (zone_lavage zone in FindObjectsByType<zone_lavage>())
        {
            if (System.Array.IndexOf(zone.assiettes_sales_dessus(), objet) >= 0) return zone;
        }
        return null;
    }

    void prendre(GameObject cible)
    {
        // pile d'assiettes = prend celle du haut
        if (cible.GetComponent<assiette>() != null)
        {
            if (manager.pile_de(cible) != null)
            {
                cible = manager.pile_de(cible).Pop();
            }
            else if (zone_de(cible) != null)
            {
                cible = zone_de(cible).assiette_du_haut();
            }
        }

        objet_porte = cible;
        objet_porte.GetComponentInChildren<Collider>().enabled = false;
        frame_prise = Time.frameCount;
        //coupe la gravité
        if (objet_porte.GetComponent<Rigidbody>() != null)
        {
            objet_porte.GetComponent<Rigidbody>().isKinematic = true;
        }
    }

    // lâche objet
    public void lacher()
    {
        objet_porte.GetComponentInChildren<Collider>().enabled = true;
        if (objet_porte.GetComponent<Rigidbody>() != null)
        {
            objet_porte.GetComponent<Rigidbody>().isKinematic = false;
        }
        objet_porte = null;
    }

    // lâche l'objet ; une assiette se pose sur ce qu'il y a dessous (ou retourne sur sa pile)
    void poser_objet()
    {
        GameObject objet = objet_porte;
        assiette a = objet.GetComponent<assiette>();
        if (a != null)
        {
            if (Physics.Raycast(objet.transform.position, Vector3.down, out RaycastHit sol, 5f))
            {
                objet.transform.position = sol.point + Vector3.up * 0.11f;
            }
            objet.transform.rotation = Quaternion.identity;
        }
        lacher();
        if (a != null) manager.ranger_assiette(a);
    }

    // utilise l'objet porté sur la cible visée. Renvoie true si quelque chose s'est passé
    bool utiliser_sur(GameObject cible)
    {
        viande viande_portee = objet_porte.GetComponent<viande>();
        assiette assiette_portee = objet_porte.GetComponent<assiette>();

        // viande -> zone de cuisson : on la pose dessus (elle cuit en tombant dessus)
        if (viande_portee != null && cible.GetComponent<zone_cuisson>() != null)
        {
            GameObject objet = objet_porte;
            lacher();
            objet.transform.position = cible.GetComponent<zone_cuisson>().dessus();
            return true;
        }

        // on vise une pile d'assiettes : c'est celle du haut qui compte
        if (cible.GetComponent<assiette>() != null && manager.pile_de(cible) != null)
        {
            cible = manager.pile_de(cible).Peek();
        }

        // assiette sale -> zone de lavage (ou sur une assiette déjà posée dedans)
        if (assiette_portee != null && assiette_portee.sale)
        {
            zone_lavage zone = cible.GetComponent<zone_lavage>();
            if (zone == null && cible.GetComponent<assiette>() != null) zone = zone_de(cible);
            if (zone != null)
            {
                objet_porte.transform.position = zone.dessus();
                objet_porte.transform.rotation = Quaternion.identity;
                lacher();
                return true;
            }
        }

        // assiette vide -> sa pile : on la repose dessus
        if (assiette_portee != null && assiette_portee.viande_posee == null && cible.GetComponent<assiette>() != null && manager.pile_de(cible) != null && cible.GetComponent<assiette>().sale == assiette_portee.sale)
        {
            objet_porte.transform.position = (assiette_portee.sale ? manager.position_assiete_sale : manager.position_assiete_propre).transform.position;
            lacher();
            manager.ranger_assiette(assiette_portee);
            return true;
        }

        // viande -> assiette : on pose la viande sur l'assiette
        if (viande_portee != null && cible.GetComponent<assiette>() != null)
        {
            if (cible.GetComponent<assiette>().poser(viande_portee))
            {
                objet_porte = null;
            }
            return true;
        }

        // assiette -> client : on le sert
        if (assiette_portee != null && cible.GetComponent<NPC_res>() != null)
        {
            if (manager.servir(cible.GetComponent<NPC_res>(), assiette_portee))
            {
                objet_porte = null;
            }
            return true;
        }

        return false;
    }
}
