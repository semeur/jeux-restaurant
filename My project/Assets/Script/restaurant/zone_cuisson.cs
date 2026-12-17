using UnityEngine;

// Zone de cuisson :
// - clic droit dessus = elle change de couleur (blanc, rouge, vert, bleu)
// - une viande posée dessus prend la couleur de la zone (elle est cuite)
public class zone_cuisson : MonoBehaviour
{
    public int[] ordre_couleurs = { 0, 2, 1, 3 }; // index dans manager.materials_forme : blanc, rouge, vert, bleu
    public int couleur_actuelle = 0;
    game_manager_res manager;

    void Start()
    {
        manager = FindAnyObjectByType<game_manager_res>();
        GetComponent<MeshRenderer>().material = couleur();
    }

    Material couleur()
    {
        return manager.materials_forme[ordre_couleurs[couleur_actuelle]];
    }

    public void changer_couleur()
    {
        couleur_actuelle = (couleur_actuelle + 1) % ordre_couleurs.Length;
        GetComponent<MeshRenderer>().material = couleur();
    }

    // position juste au-dessus de la zone (pour y poser un objet)
    public Vector3 dessus()
    {
        return new Vector3(transform.position.x, GetComponent<Collider>().bounds.max.y + 0.3f, transform.position.z);
    }

    // une viande tombe sur la zone : elle cuit
    void OnCollisionEnter(Collision collision)
    {
        viande v = collision.gameObject.GetComponent<viande>();
        if (v != null)
        {
            v.couleur = couleur();
            v.GetComponent<MeshRenderer>().material = v.couleur;
            print(v.name + " cuite en " + v.couleur.name);
        }
    }
}
