using UnityEngine;

// Viande lâchée par un PNJ quand on lui tire dessus.
// Elle est "cuite" quand on la pose sur la zone de cuisson : elle prend la couleur de la zone.
[RequireComponent(typeof(portable), typeof(Rigidbody))]
public class viande : MonoBehaviour
{
    public int forme_index;      // index dans manager.forme (1 = Cube, 2 = Sphere, 3 = Cylinder)
    public Material couleur;     // null = pas encore cuite
}
