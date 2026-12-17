using System.Collections;
using System.Linq;
using UnityEngine;

// Zone de lavage : on pose des assiettes sales dessus, on interagit avec, et après un délai elles sont propres
// À mettre sur un GameObject avec un Collider (Box Collider conseillé)
public class zone_lavage : MonoBehaviour
{
    public float duree_lavage = 5f;
    public bool en_lavage = false;
    game_manager_res manager;

    void Start()
    {
        manager = FindAnyObjectByType<game_manager_res>();
    }

    // l'assiette du haut de la pile posée sur la zone (null si aucune)
    public GameObject assiette_du_haut()
    {
        return assiettes_sales_dessus().OrderByDescending(a => a.transform.position.y).FirstOrDefault();
    }

    // les assiettes sales posées sur la zone (on regarde aussi un peu au-dessus)
    public GameObject[] assiettes_sales_dessus()
    {
        Bounds zone = GetComponent<Collider>().bounds;
        zone.Expand(new Vector3(0f, 4f, 0f));
        return Physics.OverlapBox(zone.center, zone.extents)
            .Select(c => c.gameObject)
            .Where(objet => objet.GetComponent<assiette>() != null && objet.GetComponent<assiette>().sale)
            .Distinct()
            .ToArray();
    }

    // position pour poser une assiette de plus sur la pile de la zone
    public Vector3 dessus()
    {
        float haut = GetComponent<Collider>().bounds.max.y + 0.1f;
        return new Vector3(transform.position.x, haut + 0.2f * assiettes_sales_dessus().Length, transform.position.z);
    }

    // appelé par le joueur quand il fait "attraper" sur la zone (les mains vides)
    public void laver()
    {
        if (en_lavage == false)
        {
            StartCoroutine(lavage());
        }
        else
        {
            print("je lave déjà");
        }
    }

    IEnumerator lavage()
    {
        GameObject[] sales = assiettes_sales_dessus();
        if (sales.Length == 0)
        {
            print("pas d'assiette sale dans la zone");
            yield break;
        }

        en_lavage = true;
        print("lavage de " + sales.Length + " assiette(s)...");
        yield return new WaitForSeconds(duree_lavage);

        foreach (GameObject assiete in sales)
        {
            manager.laver_assiete(assiete);
        }
        print("assiettes propres !");
        en_lavage = false;
    }
}
