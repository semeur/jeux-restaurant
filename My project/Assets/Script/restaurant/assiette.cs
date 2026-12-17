using UnityEngine;

// Assiette : on peut poser une viande dessus, puis porter l'assiette jusqu'au client
public class assiette : MonoBehaviour
{
    public viande viande_posee;
    public bool sale = false;

    public bool poser(viande v)
    {
        if (sale)
        {
            print("cette assiette est sale");
            return false;
        }
        if (viande_posee != null)
        {
            print("il y a déjà de la viande sur cette assiette");
            return false;
        }

        viande_posee = v;
        // la viande devient "collée" à l'assiette : elle la suit quand on la porte
        v.GetComponent<Rigidbody>().isKinematic = true;
        v.GetComponent<Collider>().enabled = false;
        v.transform.SetParent(transform);
        v.transform.position = transform.position + Vector3.up * 0.25f;
        v.transform.rotation = Quaternion.identity;
        return true;
    }
}
