using System.Collections;
using UnityEngine;

// Arme : se porte comme un objet "portable".
// En main : clic gauche = tirer (7 balles), R = recharger, clic droit = la lancer.
[RequireComponent(typeof(portable), typeof(Rigidbody))]
public class arme : MonoBehaviour
{
    [Header("=== tire ===")]
    public int balles_max = 7;
    public int balles = 7;
    public float duree_recharge = 1.5f;
    public float portee = 50f;
    public bool en_recharge = false;

    [Header("=== rayon ===")]
    public Color couleur_rayon = new Color(1f, 0.3f, 0.8f); // rose
    public float largeur_rayon = 0.05f;
    public float duree_rayon = 0.2f;
    public float longueur_baguette = 0.65f; // le rayon part du bout de la baguette

    [Header("=== lancer ===")]
    public float force_lancer = 10f;

    [Header("=== touche ===")]
    [SerializeField] KeyCode recharger = KeyCode.R;

    joueur_res joueur;

    void Start()
    {
        joueur = FindAnyObjectByType<joueur_res>();
        balles = balles_max;
    }

    void Update()
    {
        // on ne fait rien si le joueur ne la tient pas (ou s'il vient juste de la prendre)
        if (joueur.objet_porte != gameObject || joueur.dialogue || Time.frameCount == joueur.frame_prise)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            tirer();
        }
        if (Input.GetKeyDown(recharger) && en_recharge == false && balles < balles_max)
        {
            StartCoroutine(recharge());
        }
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            lancer();
        }

        if( transform.position.y < 0 )
        {
            transform.position = new Vector3(transform.position.x , 0.5f , transform.position.z);
            GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        }
    }

    public void tirer()
    {
        if (en_recharge)
        {
            return;
        }
        if (balles == 0)
        {
            print("plus de balles ! appuie sur " + recharger + " pour recharger");
            return;
        }

        balles--;
        print("pan ! balles restantes : " + balles);

        // la balle centre caméra
        Ray ray = joueur.cam_pov.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool touche = Physics.Raycast(ray, out RaycastHit hit, portee);

        // rayon rose du bout de la baguette jusqu'à la cible (ou jusqu'à la portée max)
        Vector3 bout = transform.position + transform.up * longueur_baguette;
        afficher_rayon(bout, touche ? hit.point : ray.origin + ray.direction * portee);

        if (touche)
        {
            print("touché : " + hit.collider.name);
            // un PNJ touché meurt et lâche de la viande
            if (hit.collider.GetComponent<NPC_res>() != null)
            {
                joueur.manager.tuer_client(hit.collider.GetComponent<NPC_res>());
            }
            Debug.DrawLine(ray.origin, hit.point, Color.red, 1f); // visible dans la vue Scene
            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(ray.direction * 5f, ForceMode.Impulse);
            }
        }
    }

    // crée une ligne rose entre deux points, qui disparaît après duree_rayon secondes
    void afficher_rayon(Vector3 depart, Vector3 arrivee)
    {
        LineRenderer ligne = new GameObject("rayon").AddComponent<LineRenderer>();
        // shader simple sans lumière (URP), sinon celui des sprites
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        ligne.material = new Material(shader);
        ligne.material.color = couleur_rayon;
        ligne.startColor = couleur_rayon;
        ligne.endColor = couleur_rayon;
        ligne.startWidth = largeur_rayon;
        ligne.endWidth = largeur_rayon;
        ligne.SetPosition(0, depart);
        ligne.SetPosition(1, arrivee);
        Destroy(ligne.gameObject, duree_rayon);
    }

    IEnumerator recharge()
    {
        en_recharge = true;
        print("rechargement...");
        yield return new WaitForSeconds(duree_recharge);
        balles = balles_max;
        en_recharge = false;
        print("rechargé : " + balles + " balles");
    }

    public void lancer()
    {
        joueur.lacher();
        GetComponent<Rigidbody>().AddForce(joueur.cam_pov.transform.forward * force_lancer, ForceMode.Impulse);
    }
}
