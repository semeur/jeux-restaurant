using UnityEngine;

using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

public class real_manager_stack : MonoBehaviour
{
    /*1
    public Stack<int> score = new Stack<int>();
    */
    public Stack<GameObject> stack_assiete_1 = new Stack<GameObject>();
    public Stack<GameObject> stack_assiete_actuel = new Stack<GameObject>();
    public GameObject assiete_prefab ;

    [SerializeField] KeyCode add_one = KeyCode.Keypad6;
    [SerializeField] KeyCode supr_one = KeyCode.Keypad4;
    [SerializeField] KeyCode pile_gauche = KeyCode.LeftArrow;
    [SerializeField] KeyCode pile_droite = KeyCode.RightArrow;
    [SerializeField] KeyCode add_stack = KeyCode.Keypad3;
    [SerializeField] KeyCode supr_stack = KeyCode.Keypad1;

    public Material[] materials ;

    public List<Stack<GameObject>> ensemble_pile = new List<Stack<GameObject>>();
    public int index_pile_actuel = 0;


    void Start()
    {
        /*1
        score.Push(0);
        score.Push(10);
        score.Push(50);
        score.Push(100);
        score.Push(1000);

        for(int i = 0; i < score.Count; i++)
        {
            Debug.Log("score = " + score.Pop());
        }
        print("Peek = " + score.Peek());
        */

        /*
        for (int i = 0; i < 10; i++)
        {
            GameObject assiete_temp = Instantiate(assiete_prefab);
            assiete_temp.name = "assiete " + (i +1 );
            assiete_temp.GetComponent<MeshRenderer>().material = materials[UnityEngine.Random.Range(0, materials.Length)];
            stack_assiete_1.Push(assiete_temp);
        }


        afficher_enssemble_stack_();
        */
    }


    void afficher_stack(Vector3 position , Stack<GameObject> stack)
    {
        int nb_assiete = stack.Count;
        int compteur_dassiete = 0;
        float eppaiseur = 0.20f; // 

        foreach (GameObject assiete in stack)
        {
            Debug.Log(assiete.name);
            assiete.transform.position =  position + Vector3.up *eppaiseur* (nb_assiete - compteur_dassiete);
            compteur_dassiete++;

        }
    }

    void afficher_enssemble_stack_()
    {
        int compteur_pile = 0;
        foreach (Stack<GameObject> stack in ensemble_pile)
        {
            afficher_stack(new Vector3(0, 0, compteur_pile), stack );
            compteur_pile++;
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(add_one))
        {
            GameObject assiete_temp = Instantiate(assiete_prefab);
            assiete_temp.name = "assiete add " + (stack_assiete_1.Count - 1);
            assiete_temp.GetComponent<MeshRenderer>().material = materials[UnityEngine.Random.Range(0, materials.Length)];
            ensemble_pile[index_pile_actuel].Push(assiete_temp);

            afficher_enssemble_stack_();
            print("add_one = " + assiete_temp.name + " dans la pile " + index_pile_actuel);
        }
        if (Input.GetKeyDown(supr_one))
        {
            if (ensemble_pile[index_pile_actuel].Count > 0)
            {
                GameObject assiete_temp = ensemble_pile[index_pile_actuel].Pop();
                Destroy(assiete_temp);

                print("supr_one = " + assiete_temp.name + " dans la pile " + index_pile_actuel);
            }
        }




        if (Input.GetKeyDown(pile_gauche))
        {
            if (ensemble_pile.Count > 0)
            {
                if (index_pile_actuel > 0)
                {
                    index_pile_actuel--;
                    print("je me déplace a gauche et je suis sur la pile " + index_pile_actuel);
                }
                else
                {
                    index_pile_actuel = ensemble_pile.Count - 1;
                    print("je me déplace a gauche et je suis sur la pile " + index_pile_actuel);
                }

            }
        }
        if (Input.GetKeyDown(pile_droite))
        {
            if (ensemble_pile.Count > 0)
            {
                if (index_pile_actuel < ensemble_pile.Count - 1)
                {
                    index_pile_actuel++;
                    print("je me déplace a droite et je suis sur la pile " + index_pile_actuel);
                }
                else
                {
                    index_pile_actuel = 0;
                    print("je me déplace a droite et je suis sur la pile " + index_pile_actuel);
                }

            }
        }
        if (Input.GetKeyDown(add_stack))
        {
            Stack<GameObject> new_stack = new Stack<GameObject>();
            ensemble_pile.Add(new_stack);
            index_pile_actuel = ensemble_pile.Count - 1;

            print("j'ai cree un nouveau stack et je suis sur la pile " + index_pile_actuel);
        }
        
        if (Input.GetKeyDown(supr_stack))
        {
            if (ensemble_pile.Count > 0)
            {
                ensemble_pile.RemoveAt(index_pile_actuel);
                if (index_pile_actuel >= ensemble_pile.Count)
                {
                    index_pile_actuel = ensemble_pile.Count - 1;
                }
                print("j'ai supprimé un stack et je suis sur la pile " + index_pile_actuel);
            }
        }
    }
}
